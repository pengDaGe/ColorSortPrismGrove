using UnityEngine;

namespace Garden
{
    public sealed partial class GrovePlay
    {
        void DrawChallenge(){
            float t=Time.unscaledTime-entranceStart;
            if(t<0||t>=1.24f)return;
            float lift=EaseHint(t,.8f,.44f);
            float fade=1-lift;
            float pop=Pop(t,0);
            var center=new Vector2(195,H*.47f);
            var p=Vector2.Lerp(center,new Vector2(195,35),lift);
            Box(ui.Full,new Color(.04f,.025f,.14f,.68f*fade*EaseHint(t,0,.19f)));
            ui.ImageAt("ChapterGlow",Center(center,530*pop),new Color(1,.87f,.63f,.82f*fade));
            float size=Mathf.Lerp(244,44,lift)*pop;
            ui.ImageAt("Challenge",R(p.x-size*.5f,p.y-size*.28125f,size,size*.5625f),new Color(1,1,1,Mathf.Min(1,fade*4)));
            float title=Pop(t,.12f);
            if(title>.02f){
                float y=center.y+66-34*lift;
                ui.ImageAt("ChallengeTitle",R(195-185*title,y-33*title,370*title,66*title),new Color(1,1,1,fade));
                ui.PlayType=true;
                var label=new Color(1,1,1,fade*EaseHint(t,.18f,.16f));
                Text("Level "+S.stage+"   •   +"+session.Rules.peakExtra+" bonus coins",R(38,y+31,314,35),19,label);
                ui.PlayType=false;
            }
            for(int j=0;j<(conserve?10:22);j++){
                float u=Mathf.Clamp01((t-.13f-j%5*.05f)/.77f);
                if(u<=0||u>=1)continue;
                float a=j*2.4f+.3f*u;
                Vector2 star=center+new Vector2(Mathf.Cos(a),Mathf.Sin(a)*.78f)*(45+140*(1-(1-u)*(1-u)));
                ui.ImageAt("Spark",Center(star,Mathf.Sin(Mathf.PI*u)*(11+j%4*4)),j%2==0?Gold:Color.white);
            }
        }
    }
}
