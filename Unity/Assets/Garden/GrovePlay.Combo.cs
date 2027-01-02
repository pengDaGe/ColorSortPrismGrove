using UnityEngine;

namespace Garden
{
    public sealed partial class GrovePlay
    {
        readonly AudioClip[] chimes=new AudioClip[5];
        bool chimePlayed;
        const float ChimeTime=.35f;
        int ComboTier=>Mathf.Clamp(B.combo,1,chimes.Length);
        bool ShowCombo=>flying&&collecting&&undoView==null&&B.combo>=2&&Age<1.07f;

        void PlayChime(){
            if(!collecting||chimePlayed||Age<(S.reducedMotion?.05f:ChimeTime))return;
            chimePlayed=true;
            var clip=chimes[ComboTier-1];
            if(soundOn&&source&&clip)source.PlayOneShot(clip,.61f+.045f*ComboTier);
        }
        void ComboBanner(Rect card){
            float t=Age;
            int tier=ComboTier;
            float pulse=S.reducedMotion?1:Pop(t,.13f);
            float fade=S.reducedMotion?1:1-Mathf.SmoothStep(0,1,(t-.87f)/.2f);
            float size=(200+12*tier)*pulse;
            if(size<1)return;
            var p=card.center-Vector2.up*(1-fade)*9;
            ui.ImageAt("Combo"+Mathf.Min(16,B.combo),R(p.x-size/2,p.y-size*.112f,size,size*.224f),new Color(1,1,1,fade));
        }
        void ComboBurst(Vector2 cap,Vector2 goal){
            if(!ShowCombo||S.reducedMotion)return;
            int tier=ComboTier;
            float t=Age;
            float ring=Mathf.Clamp01((t-.3f)/.44f);
            if(ring>0&&ring<1){
                Color glow=Gold;glow.a=.86f*(1-ring);
                ui.ImageAt("ComboRing",Center(cap,(44+17*tier)*Mathf.Sqrt(ring)),glow);
            }
            int count=(conserve?2:4)*tier;
            for(int i=0;i<count;i++){
                float u=(t-.34f-.02f*(i%5))/.55f;
                if(u<=0||u>=1)continue;
                float angle=i*2.4f+u*.48f;
                var dir=new Vector2(Mathf.Cos(angle),Mathf.Sin(angle));
                float follow=Mathf.SmoothStep(0,1,(u-.22f)/.78f);
                var pos=Vector2.Lerp(cap,goal,follow)+dir*((26+9*tier)*Mathf.Sin(Mathf.PI*u));
                Color c=i%3==0?Color.white:tier>=4?Paper[i%Paper.Length]:Gold;
                c.a=Mathf.Sin(Mathf.PI*u);
                ui.ImageAt("Spark",Center(pos,(9+i%5*2)*c.a),c);
            }
        }
    }
}
