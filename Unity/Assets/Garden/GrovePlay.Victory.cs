using UnityEngine;

namespace Garden
{
    public sealed partial class GrovePlay
    {
        float victoryStart;
        float VictoryAge=>S.reducedMotion?5:Time.unscaledTime-victoryStart;
        static readonly Color Sky=new Color32(34,165,241,255),DeepBlue=new Color32(13,99,191,255);
        static readonly Color[] Paper={Gold,Sky,new Color32(255,105,117,255),new Color32(108,246,182,255),new Color32(224,144,255,255)};
        static float Pop(float t,float delay){
            float u=Mathf.Clamp01((t-delay)/.34f)-1;
            return Mathf.Max(0,1+u*u*(2.35f*u+1.35f));
        }
        void ResultStat(float t,float y,int i,string name,string value,bool coin=false){
            float p=Pop(t,.28f+i*.06f);
            if(p<.02f)return;
            float x=34+111*i,top=y+22*(1-p);
            Color blue=Sky;blue.a=Mathf.Min(1,p);
            Color white=Color.white;white.a=blue.a;
            Color ink=Pine;ink.a=blue.a;
            Box(R(x,top+4,100,84),new Color(.02f,.32f,.63f,blue.a));
            Box(R(x,top,100,84),blue);
            Box(R(x+3,top+29,94,52),white);
            Text(name,R(x,top,100,30),16,white);
            Text(value,R(x+(coin?13:0),top+29,100,52),24,ink);
            if(coin)ui.ImageAt("coin",R(x+15,top+42,26,26),white);
        }
        void Victory(){
            float t=VictoryAge,y=(H-618)/2;
            Box(ui.Full,new Color(.016f,.066f,.089f,.85f*Mathf.SmoothStep(0,1,t/.22f)));
            if(!S.reducedMotion&&t<4){
                for(int i=0;i<(conserve?24:48);i++){
                    float v=t-.02f*(i%19);
                    float py=-14+v*(H+40)*(.3f+.026f*(i%9));
                    if(py<0||py>H)continue;
                    float x=(i*137)%390+19*Mathf.Sin(v*4+i);
                    float w=2+5*Mathf.Abs(Mathf.Cos(v*7+i));
                    var c=Paper[i%Paper.Length];c.a=1-Mathf.SmoothStep(0,1,t-3);
                    ui.ImageAt("Panel",R(x,py,w,10),c,t*140+i*47);
                }
            }
            float hero=Pop(t,.04f);
            if(hero>.01f){
                float bob=t<4?3*Mathf.Sin(t*4)*(1-Mathf.SmoothStep(0,1,t-3)):0;
                var frame=R(195-184*hero,y+118-111*hero+bob,368*hero,222*hero);
                Art("Victory",frame);
                GrowGarden(frame,(S.stage-1)/25,Lit((S.stage-1)/25),t,false);
                for(int i=0;i<10;i++){
                    float a=i*2.4f;
                    float d=hero*(10+7*Mathf.Sin(Mathf.Min(t,4)*5+i));
                    Art("Spark",Center(new Vector2(195+168*Mathf.Cos(a),y+125+106*Mathf.Sin(a)),d));
                }
            }
            float title=Pop(t,.17f);
            if(title>.01f)Art("ClearTitle",R(195-159*title,y+226-35*title,318*title,70*title));
            ResultStat(t,y+293,0,"Moves",B.moves.ToString());
            ResultStat(t,y+293,1,"Coins","+"+S.reward,true);
            ResultStat(t,y+293,2,"Streak",S.streak.ToString());
            int garden=(S.stage-1)/25,lit=Lit(garden);
            float reveal=EaseHint(t,.45f,.32f);
            if(reveal>0){
                Color white=new Color(1,1,1,reveal);
                Text(GardenName(garden),R(145,y+403,228,33),GardenName(garden).Length>20?16:19,white);
                float fill=EaseHint(t,.56f,.31f);
                Box(R(155,y+450,205,21),new Color(0,.04f,.08f,.65f*reveal));
                float length=195*(lit-1+fill)/25f;
                if(length>0)Box(R(160,y+455,length,11),new Color(1,.75f,.19f,reveal));
                if(!ChapterWon||t<ChapterStart)LightWindow(R(33,y+397,112,112),garden,lit,t,reveal);
                Text(lit==25?"Garden complete!":lit+" / 25 panes lit",R(143,y+480,230,25),15,white);
            }
            if(ChapterWon){
                if(t>=ChapterStart)ChapterCelebration(garden,y,t-ChapterStart);
                return;
            }
            float enter=Pop(t,.56f);
            if(enter<.03f)return;
            Rect button=R(195-142*enter,y+565-35*enter,284*enter,70*enter);
            Face(button,Color.white);
            var inner=R(button.x+4,button.y+4,button.width-8,button.height-8);
            Box(inner,DeepBlue);inner.height-=5;Box(inner,Sky);
            if(enter>.65f)Text(session.Last?"View collection":"Next level",inner,Mathf.RoundToInt(26*enter),Color.white);
            if(t>.8f){
                int stage=S.stage;
                buttons.Add((button,()=>NextStage(stage)));
            }
        }
    }
}
