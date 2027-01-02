using UnityEngine;

namespace Garden
{
    public sealed partial class GrovePlay
    {
        bool revealing;
        int mistColumn,mistRow;
        AudioClip mistClip;

        void StartReveal(Board before){
            // Locate the committed change, including columns reordered by a refill.
            for(int col=0;col<B.b.Length;col++){
                if(before.b[col]==B.b[col])continue;
                mistColumn=col;
                mistRow=before.b[col].LastIndexOfAny("abcdefgh".ToCharArray());
                if(mistRow<0)return;
                if(soundOn&&source&&mistClip)source.PlayOneShot(mistClip,.78f);
                if(S.reducedMotion)return;
                releasingOut=collecting=refilling=extraFlight=false;
                thawing=unlocking=null;
                flyTo=-1;
                flightStart=Time.unscaledTime;travel=.78f;
                releaseTime=flightStart+travel;
                revealing=flying=true;
                return;
            }
        }

        void DrawReveal(){
            var slot=Slot(mistColumn,mistRow);
            float t=Age,d=slot.width;
            Vector2 p=slot.center;
            float color=EaseHint(t,.17f,.24f);
            float flash=Mathf.Sin(Mathf.PI*Mathf.Clamp01((t-.17f)/.39f));
            float scale=d*(1+.105f*flash);
            var tint=RopeColor(B.b[mistColumn][mistRow]);
            tint.a=.9f*flash;
            ui.ImageAt("Mist",Center(p,2.15f*d),tint);
            if(color<1)Art(Tile('a'),Center(p,scale));
            ui.ImageAt(Tile(B.b[mistColumn][mistRow]),Center(p,scale),new Color(1,1,1,color));
            for(int i=0;i<(conserve?8:14);i++){
                float phase=i*2.4f;
                float u=Mathf.Clamp01((t-.08f*(i%3))/.61f);
                float drift=1-(1-u)*(1-u);
                float alpha=Mathf.SmoothStep(0,1,u/.25f)*(1-Mathf.SmoothStep(0,1,(u-.27f)/.73f));
                float x=(i%2==0?1:-1)*(.08f+drift*drift*(.6f+.09f*(i%4)));
                float y=Mathf.Sin(phase+u)*(.22f+.18f*drift)-.43f*u*u;
                var pos=p+new Vector2(x,y)*d;
                ui.ImageAt("Mist",Center(pos,d*(.71f+.29f*u)),new Color(.84f+.16f*(i%2),.97f,1,.69f*alpha));
            }
            for(int i=0;i<(conserve?5:9);i++){
                float u=Mathf.Clamp01((t-.245f-.025f*(i%4))/.45f);
                float angle=i*2.4f;
                var pos=p+new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*d*(.25f+.64f*u);
                float pulse=Mathf.Sin(Mathf.PI*u);
                ui.ImageAt("Spark",Center(pos,d*.28f*pulse),i%2==0?Gold:Color.white);
            }
        }
    }
}
