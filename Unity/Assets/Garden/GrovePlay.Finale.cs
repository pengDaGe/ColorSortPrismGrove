using UnityEngine;

namespace Garden
{
    public sealed partial class GrovePlay
    {
        const float FinaleDelay=ChapterStart+1.78f;
        float finaleStart;
        bool finaleChime;
        float FinaleAge=>S.reducedMotion?6:Time.unscaledTime-finaleStart;

        void OpenFinale(bool animate){
            if(!S.settled||!session.Last)return;
            sheet=Sheet.End;
            CancelInput();buttons.Clear();
            finaleStart=Time.unscaledTime-(animate?0:6);
            finaleChime=!animate;
        }
        void UpdateFinale(){
            if(sheet==Sheet.Win&&!flying&&session.Last&&S.settled&&VictoryAge>=FinaleDelay)
                OpenFinale(true);
            if(sheet!=Sheet.End)return;
            if(!finaleChime&&FinaleAge>=.38f){
                finaleChime=true;Sound(Cue.Bloom);
            }
            if(FinaleAge<5.2f||pressed!=null)dirty=true;
        }
        void Finale(){
            float t=FinaleAge,y=(H-620)/2;
            var f=ui.Full;
            GardenBackground(f,Chapters-1,true);
            Box(f,new Color(.025f,.032f,.17f,.84f));
            ui.ImageAt("Sky6",f,new Color(1,1,1,.29f));
            float wave=S.reducedMotion?0:Mathf.Sin(t*4)*(1-EaseHint(t,4,1));
            Vector2 sun=new Vector2(195,y+178);
            ui.ImageAt("ChapterGlow",Center(sun,625+wave*42),new Color(1,.94f,.65f,.72f));
            for(int i=0;i<8;i++)
                ChapterBurst(new Vector2(i%2==0?64:326,y+64+i%3*99),t-.29f-.46f*i,i);
            float hero=Pop(t,.04f);
            if(hero>0)Art("CrownBird",R(195-183*hero,y+161-133*hero+3*wave,366*hero,266*hero));
            float title=Pop(t,.29f);
            if(title>0)Art("FinalTitle",R(195-188*title,y+291-34*title,376*title,68*title));
            ui.PlayType=true;
            float fade=EaseHint(t,.52f,.32f);
            Color ink=new Color(1,1,1,fade);
            Text($"{session.Total:N0} levels   •   {Chapters} gardens",R(14,y+331,362,41),23,ink);
            for(int j=0;j<5;j++){
                float p=Pop(t,.62f+.08f*j);
                if(p<=0)continue;
                var center=new Vector2(65+65*j,y+418+Mathf.Abs(j-2)*5);
                var frame=Center(center,(j==2?64:54)*p);
                LightWindow(frame,Chapters-5+j,25,2,1);
                Art(Blossoms[j],Center(new Vector2(center.x,frame.yMax),19*p));
            }
            Text("Every pane shines because of you.",R(12,y+467,366,38),17,ink);
            float enter=Pop(t,1.07f);
            if(enter>.05f){
                var hit=R(195-142*enter,y+563-40*enter,284*enter,80*enter);
                float push=pressed!=null&&pressedRect==hit&&hit.Contains(pointer)?3:0;
                Art("HomePlay",R(hit.x+push,hit.y+push,hit.width-2*push,hit.height-push));
                if(enter>.6f)Text("Back to garden",R(hit.x,hit.y-4+push,hit.width,hit.height),Mathf.RoundToInt(24*enter),Color.white);
                if(t>=1.42f)buttons.Add((hit,OpenGarden));
            }
            if(t<.32f)Box(f,new Color(1,.94f,.71f,1-EaseHint(t,0,.32f)));
            ui.PlayType=false;
        }
    }
}
