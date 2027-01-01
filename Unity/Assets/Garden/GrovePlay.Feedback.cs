using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Garden
{
    public sealed partial class GrovePlay
    {
        enum Cue { Pick, Place, Miss, Glass, Bloom, Turn }
        readonly AudioClip[] clips = new AudioClip[6];
        static readonly string[] Tiles={"Tile0","Tile1","Tile2","Tile3","Tile4","Tile5","Tile6","Tile7","Tile8"};
        AudioSource source;
        bool soundOn,hapticOn;
        bool collecting,refilling,landed,arrived,hand;
        float shakeUntil;
        int shakeCol,flyFrom,flyTo,flyCount,targetHeight;
        Vector2 origin;
        float Age=>Time.unscaledTime-flightStart;
        bool DelayedCollection=>flying&&collecting&&!S.reducedMotion&&Age<.46f;
        static string Tile(char c)=>Tiles[c>='a'?8:c-'0'];

#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void PGImpact(int type);
        [DllImport("__Internal")] static extern int PGPowerState();
#endif
        float powerSample;
        bool conserve;
        internal static bool LowCost(int state)=>state>=10 || state%10>=2;
        void UpdateCost(){
#if UNITY_IOS && !UNITY_EDITOR
            if(Time.realtimeSinceStartup<powerSample)return;
            powerSample=Time.realtimeSinceStartup+5;
            bool low=LowCost(PGPowerState());
            if(low==conserve)return;
            conserve=low;
            Application.targetFrameRate=low?30:60;
#endif
        }
        void InitFeedback()
        {
            soundOn=PlayerPrefs.GetInt("sound",1)!=0;
            hapticOn=PlayerPrefs.GetInt("touch",1)!=0;
            if(!GetComponent<AudioListener>())gameObject.AddComponent<AudioListener>();
            source=gameObject.AddComponent<AudioSource>();
            source.playOnAwake=false;source.spatialBlend=0;
            float[] frequency={735,495,155,1015,1340,535};
            float[] duration={.08f,.11f,.12f,.32f,.53f,.14f};
            for(int k=0;k<clips.Length;k++){
                const int hz=44100;
                var samples=new float[(int)(duration[k]*hz)];
                for(int i=0;i<samples.Length;i++){
                    double t=(double)i/hz, y=t/duration[k];
                    double f=frequency[k],phase=Math.PI*2*f*t*(1+(k==2?-.22:.021)*y);
                    double tone=Math.Sin(phase)+.34*Math.Sin(2.37*phase)*Math.Exp(-y*6)+.18*Math.Sin(3.14*phase);
                    if(k>=3)tone+=.24*Math.Sin(phase*1.008);
                    samples[i]=(float)(.24*tone*Math.Min(1,t*650)*Math.Exp(-5*y)*(1-y));
                }
                clips[k]=AudioClip.Create("Glass "+k,samples.Length,1,hz,false);
                clips[k].SetData(samples,0);
            }
        }
        void DisposeFeedback(){foreach(var clip in clips)if(clip)Destroy(clip);}
        void Sound(Cue cue){
            if(!source)return;
            if(soundOn)source.PlayOneShot(clips[(int)cue]);
#if UNITY_IOS && !UNITY_EDITOR
            if(hapticOn)PGImpact((int)cue);
#endif
        }
        void SnapScroll(){shift=Mathf.Clamp(Mathf.Round(shift/columnWidth)*columnWidth,0,maxShift);}
        int HeldCount(){
            if(!Source(selected))return 0;
            var s=B.b[selected];int n=1;
            while(n<s.Length&&s[s.Length-n-1]==s[s.Length-1])n++;
            return n;
        }
        void Reject(int a){
            shakeCol=a;if(!S.reducedMotion)shakeUntil=Time.unscaledTime+.13f;
            Sound(Cue.Miss);
        }
        static Rect Center(Vector2 p,float d)=>R(p.x-d/2,p.y-d/2,d,d);
        float dragSide,dragSpacing;
        Vector2 dragOffset;
        Vector2 Grip(int idx)=>pointer+dragOffset-Vector2.up*(idx*dragSpacing);
        void DrawHeld(){
            var s=B.b[selected];int n=HeldCount();int dst=Column(pointer);
            int carry=dst<0?0:B.Amount(L,selected,dst);
            if(carry>0)for(int k=0;k<carry;k++)ui.ImageAt(Tile(s[s.Length-1]),Slot(dst,B.b[dst].Length+k),new Color(1,1,1,.42f));
            for(int j=n-1;j>=0;j--){
                Vector2 p=Grip(j);
                Box(Center(p+Vector2.up*4,dragSide),new Color(.05f,.14f,.13f,.22f));
                Art(Tile(s[s.Length-1]),Center(p,dragSide));
            }
        }
        void LaunchEffect(Board before,int a,int b,int n,bool drag){
            flyFrom=a;flyTo=b;flyCount=n;targetHeight=before.b[b].Length;hand=drag;
            origin=drag?Grip(n-1):Slot(a,before.b[a].Length-n).center;
            collecting=B.done>before.done;refilling=B.i>before.i;
            flyTargetIndex=-1;
            if(collecting){
                string oldColors=before.Collection(L);
                char wanted=before.b[b].Length>0?before.b[b][before.b[b].Length-1]:'0';
                for(int j=before.done;j<L.k+L.q.Length;j++)if(TargetColor(j)==wanted){flyTargetIndex=j;break;}
                if(flyTargetIndex<0)flyTargetIndex=before.done;
            }
            landed=arrived=false;flightStart=Time.unscaledTime;
            travel=S.reducedMotion?.08f:collecting?.66f:.16f;
            releaseTime=flightStart+travel;flying=true;
        }
        void AdvanceEffects(){
            if(!landed&&Age>=(S.reducedMotion?.04f:.12f)){Sound(collecting?Cue.Glass:Cue.Place);landed=true;}
            if(collecting&&!arrived&&Age>=(S.reducedMotion?.07f:.45f)){
                Sound(S.settled?Cue.Bloom:Cue.Turn);arrived=true;
            }
        }
        void DrawFlight(){
            if(S.reducedMotion)return;
            float t=Age;
            Vector2 goal=CollectionSlot(Mathf.Max(0,flyTargetIndex)).center;
            string tile=Tiles[flyingColor];
            for(int i=0;i<(collecting?L.h:flyCount);i++){
                int row=collecting?i:targetHeight+i;
                int j=row-targetHeight;
                var slot=Slot(flyTo,row);
                var pos=slot.center;
                float side=slot.width;
                if(j>=0 && t<.16f){
                    float a=Mathf.Clamp01((t-j*.006f)/.13f);
                    a=1-(1-a)*(1-a);
                    pos=Vector2.Lerp(origin+Vector2.up*j*(hand?dragSpacing:tileHeight),pos,a);
                    pos.y-=Mathf.Sin(a*Mathf.PI)*18;
                    if(hand)side=dragSide;
                }
                if(collecting){
                    float u=Mathf.Clamp01((t-.16f-.016f*(L.h-1-row))/.27f);
                    if(u>=1)continue;
                    pos=Vector2.Lerp(pos,goal,u*u*(3-2*u));
                    pos.x+=Mathf.Sin(u*Mathf.PI)*(pos.x>195?28:-28);
                    pos.y-=Mathf.Sin(u*Mathf.PI)*50;
                    side*=1-.8f*u;
                }
                Art(tile,Center(pos,side));
            }
            if(!collecting)return;
            if(Age>.10f&&Age<.52f){
                for(int j=0;j<8;j++){
                    float a=(j/8f)*Mathf.PI*2;
                    var p=Slot(flyTo,Mathf.Min(L.h-1,j%L.h)).center+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*Mathf.Lerp(4,28,Mathf.Clamp01(Age/.52f));
                    var c=new Color(1,.9f,.65f,1-Mathf.Clamp01(Age/.52f));ui.ImageAt("Spark",Center(p,9),c);
                }
            }
            if(refilling&&t>.46f){
                for(int j=0;j<B.b[flyTo].Length;j++){
                    Rect r=Slot(flyTo,j);
                    float a=Mathf.Clamp01((t-.46f-j*.009f)/.15f);
                    r.x=Mathf.Lerp(ui.Full.xMax+r.width+10,r.x,1-(1-a)*(1-a));
                    ui.ImageAt(Tile(B.b[flyTo][j]),r,new Color(1,1,1,a));
                }
            }
            for(int j=0;j<(conserve?6:16);j++){
                float u=(t-.37f-(j%4)*.017f)/.24f;
                if(u<0||u>1)continue;
                float angle=j*2.39996f,rad=(27+j%5*8)*Mathf.Sqrt(u);
                var p=goal+new Vector2(Mathf.Cos(angle)*rad,Mathf.Sin(angle)*rad*.72f+24*u*u);
                var c=(j%2==0?Gold:Color.white);c.a=1-u;
                ui.ImageAt("Spark",Center(p,(1-u)*13+3),c);
            }
        }
    }
}
