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
        AudioClip iceCrack,entryClip,unlockClip;
        string[] unlocking;
        bool unlockPlayed;
        const float UnlockStart=.88f;
        bool OpeningGate(int col)=>flying&&collecting&&!S.reducedMotion&&unlocking!=null&&
            unlocking[col]=="L"&&Age<UnlockStart+GardenGate.Duration;
        bool extraFlight,entryPlayed;
        int oldRank;
        float previousShift,oldWidth,oldLeft;
        const float RefillStart=.69f,EntryDuration=.43f;
        bool Adding=>flying&&(extraFlight||refilling);
        float EntryStart=>extraFlight?0:RefillStart;
        float EntryProgress=>S.reducedMotion?1:Mathf.SmoothStep(0,1,(Age-EntryStart)/EntryDuration);
        void StartExtra(float scroll){
            releasingOut=false;previousShift=scroll;oldWidth=columnWidth;oldLeft=viewport.x;
            collecting=refilling=entryPlayed=false;thawing=null;
            extraFlight=flying=landed=arrived=true;flyTo=B.b.Length-1;
            flightStart=Time.unscaledTime;travel=S.reducedMotion?.08f:EntryDuration;
            releaseTime=flightStart+travel;
        }
        string[] thawing;
        const float CrackStart=.12f,CrackEnd=.78f;
        bool soundOn,hapticOn;
        bool collecting,refilling,landed,arrived;
        int flyFrom,flyTo,flyCount,targetHeight;
        float Age=>undoView!=null&&flying?ReverseAge:Time.unscaledTime-flightStart;
        bool DelayedCollection=>flying&&collecting&&!S.reducedMotion&&Age<.84f;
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
            mistClip=Resources.Load<AudioClip>("MistReveal");
            unlockClip=Resources.Load<AudioClip>("Unlock");
            outClip=Resources.Load<AudioClip>("OutRelease");
            for(int j=0;j<chimes.Length;j++)chimes[j]=Resources.Load<AudioClip>("Combo"+(j+1));
            entryClip=Resources.Load<AudioClip>("ColumnEntry");
            iceCrack=Resources.Load<AudioClip>("IceCrack");
            soundOn=PlayerPrefs.GetInt("sound",1)!=0;
            hapticOn=PlayerPrefs.GetInt("touch",1)!=0;
            if(!GetComponent<AudioListener>())gameObject.AddComponent<AudioListener>();
            source=gameObject.AddComponent<AudioSource>();
            source.playOnAwake=false;source.spatialBlend=0;
            clips[(int)Cue.Pick]=Resources.Load<AudioClip>("GlassPick");
            clips[(int)Cue.Place]=Resources.Load<AudioClip>("GlassPlace");
            float[] frequency={735,495,155,1015,1340,535};
            float[] duration={.08f,.11f,.12f,.32f,.53f,.14f};
            for(int k=(int)Cue.Miss;k<clips.Length;k++){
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
        void DisposeFeedback(){
            // Resource assets are shared. Only release runtime-generated clips.
            for(int k=(int)Cue.Miss;k<clips.Length;k++)if(clips[k])Destroy(clips[k]);
        }
        void Sound(Cue cue){
            if(!source)return;
            if(soundOn)source.PlayOneShot(clips[(int)cue],cue==Cue.Pick?.78f:cue==Cue.Place?.84f:1f);
#if UNITY_IOS && !UNITY_EDITOR
            if(hapticOn)PGImpact((int)cue);
#endif
        }
        void SnapScroll(){shift=Mathf.Clamp(Mathf.Round(shift/columnWidth)*columnWidth,0,maxShift);}
        int HeldCount(){
            if(dragging)return dragCount;
            return hintTarget>=0?hintTake:0;
        }
        static Rect Center(Vector2 p,float d)=>R(p.x-d/2,p.y-d/2,d,d);
        float dragSide,dragSpacing;
        int dragCount;
        Vector2 dragOffset;
        Vector2[] chain=Array.Empty<Vector2>();
        float[] speed=Array.Empty<float>();
        void BeginCarry(int row){
            dragging=true;selected=down;hintTarget=-1;message=null;
            highlightedColumn=down;highlightStart=Time.unscaledTime;
            dragCount=B.b[down].Length-row;
            var slot=Slot(down,row);
            dragSide=slot.width;dragSpacing=tileHeight;dragOffset=slot.center-press;
            if(chain.Length<L.h){chain=new Vector2[L.h];speed=new float[L.h];}
            for(int j=0;j<dragCount;j++){chain[j]=Slot(down,row+j).center;speed[j]=0;}
            traceFrames=0;RecordDrag();
            Sound(Cue.Pick);
        }
        void Swing(){
            // Keep the grip exact. Integrate each trailing link in short steps.
            float dt=Mathf.Min(Time.unscaledDeltaTime,.05f);
            int steps=Mathf.Max(1,Mathf.CeilToInt(dt*120));
            float h=dt/steps;
            Vector2 start=chain[0];
            for(int k=1;k<=steps;k++){
                chain[0]=Vector2.Lerp(start,pointer+dragOffset,(float)k/steps);
                for(int j=1;j<dragCount;j++){
                    Vector2 parent=chain[j-1];
                    float dx=chain[j].x-parent.x;
                    speed[j]-=(1100*dx+39*speed[j])*h;
                    float limit=.44f*dragSpacing;
                    dx=S.reducedMotion?0:Mathf.Clamp(dx+speed[j]*h,-limit,limit);
                    if(Mathf.Abs(dx)>=limit)speed[j]=0;
                    chain[j]=parent+new Vector2(dx,Mathf.Sqrt(dragSpacing*dragSpacing-dx*dx));
                }
            }
        }
        void ReturnCarry(int src,bool miss){
            selected=hintTarget=-1;message=null;
            if(miss)Sound(Cue.Miss);
            if(S.reducedMotion)return;
            releasingOut=false;extraFlight=false;thawing=null;
            landed=arrived=flying=true;collecting=refilling=false;
            flyFrom=flyTo=src;flyCount=dragCount;targetHeight=B.b[src].Length-dragCount;
            flightTiles=B.b[src].Substring(targetHeight);
            flightStart=Time.unscaledTime;travel=.18f;releaseTime=flightStart+travel;
        }
        void DrawHeld(){
            var s=B.b[selected];
            for(int j=dragCount-1;j>=0;j--){
                string art=Tile(s[s.Length-dragCount+j]);
                Vector2 p=chain[j];
                ui.ImageAt(art,Center(p+Vector2.up*4,dragSide),new Color(.05f,.14f,.13f,.25f));
                Art(art,Center(p,dragSide));
            }
        }
        void LaunchEffect(Board before,int a,int b,int n){
            flyFrom=a;flyTo=b;flyCount=n;targetHeight=before.b[b].Length;
            flightTiles=before.b[a].Substring(before.b[a].Length-n);
            releasingOut=before.t[a]=="O"&&B.t[a]==""&&!S.reducedMotion;
            outPlayed=false;
            collecting=B.done>before.done;refilling=B.i>before.i;
            extraFlight=entryPlayed=false;
            oldRank=Rank(before,b);
            flyTargetIndex=before.done;
            thawing=before.moves==1&&Array.IndexOf(before.t,"I")>=0?before.t:null;
            unlocking=collecting&&Array.IndexOf(before.t,"L")>=0?before.t:null;
            unlockPlayed=false;
            chimePlayed=false;
            landed=arrived=false;flightStart=Time.unscaledTime;
            travel=S.reducedMotion?.08f:refilling?RefillStart+EntryDuration:collecting?1.09f:thawing!=null?CrackEnd:.18f;
            if(unlocking!=null&&!S.reducedMotion)travel=Mathf.Max(travel,UnlockStart+GardenGate.Duration);
            if(releasingOut)travel=Mathf.Max(travel,OutDuration);
            if(S.settled&&!S.reducedMotion)travel=CoinEnd;
            releaseTime=flightStart+travel;flying=true;
        }
        void AdvanceEffects(){
            if(revealing)return;
            if(undoView!=null){
                if(!landed&&Time.unscaledTime>=releaseTime-.04f){Sound(Cue.Place);landed=true;}
                return;
            }
            PlayChime();
            if(releasingOut&&!outPlayed&&Age>=OutStart){
                if(soundOn&&source&&outClip)source.PlayOneShot(outClip,.84f);
                outPlayed=true;
            }
            if(collecting&&unlocking!=null&&!unlockPlayed&&Age>=(S.reducedMotion?.04f:UnlockStart)){
                if(soundOn&&source&&unlockClip)source.PlayOneShot(unlockClip,.86f);
                unlockPlayed=true;
            }
            if(Adding&&!entryPlayed&&(S.reducedMotion||Age>=EntryStart)){
                if(soundOn&&source&&entryClip)source.PlayOneShot(entryClip,.78f);
                entryPlayed=true;
            }
            if(!landed&&Age>=(S.reducedMotion?.04f:CrackStart)){
                if(thawing!=null){
                    if(soundOn&&source&&iceCrack)source.PlayOneShot(iceCrack,.83f);
                }else Sound(collecting?Cue.Glass:Cue.Place);
                landed=true;
            }
            if(collecting&&!arrived&&Age>=(S.reducedMotion?.07f:.84f)){
                if(!refilling&&unlocking==null)Sound(S.settled?Cue.Bloom:Cue.Turn);
                arrived=true;
            }
        }
        void DrawFlight(){
            if(revealing){DrawReveal();return;}
            if(S.reducedMotion||extraFlight)return;
            float t=Age;
            var pane=CollectionSlot(Mathf.Max(0,flyTargetIndex));
            Vector2 goal=pane.center;
            Vector2 cap=new Vector2(refilling?viewport.x+(oldRank+.5f)*columnWidth-shift:Slot(flyTo,0).center.x,viewport.y+12);
            float gather=Mathf.SmoothStep(0,1,(t-.29f)/.26f);

            for(int i=0;i<(collecting?L.h:flyCount);i++){
                int row=collecting?i:targetHeight+i;
                int j=row-targetHeight;
                string tile=Tile(flightTiles[Mathf.Max(0,j)]);
                var slot=Slot(flyTo,row);
                var pos=slot.center;
                float side=slot.width;
                if(j>=0){
                    float delay=.028f*j/Mathf.Max(1,flyCount-1);
                    float a=Mathf.Clamp01((t-delay)/.124f);
                    Vector2 start=undoView==null?chain[j]:ReturnPoint(j);
                    pos=Vector2.Lerp(start,pos,1-(1-a)*(1-a)*(1-a));
                    float bounce=Mathf.Clamp01((t-delay-.082f)/.068f);
                    float pulse=Mathf.Sin(Mathf.PI*bounce);
                    pos.y+=pulse*side*.055f;
                    side*=1+.055f*pulse;
                }
                if(collecting){
                    float u=Mathf.SmoothStep(0,1,(t-.27f-.015f*row)/.21f);
                    if(u>=1)continue;
                    float bloom=Mathf.Sin(Mathf.PI*Mathf.Clamp01((t-.15f)/.26f));
                    pos=Vector2.Lerp(pos,cap,u);
                    side*=(1+.18f*bloom)*(1-.74f*u);
                }
                Art(tile,Center(pos,side));
            }
            if(!collecting)return;
            ComboBurst(cap,goal);
            if(DelayedCollection){
                float u=Mathf.SmoothStep(0,1,(t-.54f)/.30f);
                Vector2 p=Vector2.Lerp(cap,goal,u);
                p.y-=Mathf.Sin(Mathf.PI*u)*30;
                float size=Mathf.Lerp(26,Mathf.Min(76,Slot(flyTo,0).width*1.45f),gather);
                size=Mathf.Lerp(size,pane.width-4,u);
                if(t<.27f)Art("PlayCap",R(cap.x-columnWidth/2+4,cap.y-16,columnWidth-8,34));
                Art(Tile(flightTiles[0]),Center(p,size));
            }
            if(Age>.10f&&Age<.52f){
                for(int j=0;j<8;j++){
                    float a=(j/8f)*Mathf.PI*2;
                    var p=Slot(flyTo,Mathf.Min(L.h-1,j%L.h)).center+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*Mathf.Lerp(4,28,Mathf.Clamp01(Age/.52f));
                    var c=new Color(1,.9f,.65f,1-Mathf.Clamp01(Age/.52f));ui.ImageAt("Spark",Center(p,9),c);
                }
            }
            for(int j=0;j<(conserve?6:16);j++){
                float u=(t-.79f-(j%4)*.017f)/.24f;
                if(u<0||u>1)continue;
                float angle=j*2.39996f,rad=(27+j%5*8)*Mathf.Sqrt(u);
                var p=goal+new Vector2(Mathf.Cos(angle)*rad,Mathf.Sin(angle)*rad*.72f+24*u*u);
                var c=(j%2==0?Gold:Color.white);c.a=1-u;
                ui.ImageAt("Spark",Center(p,(1-u)*13+3),c);
            }
        }
    }
}
