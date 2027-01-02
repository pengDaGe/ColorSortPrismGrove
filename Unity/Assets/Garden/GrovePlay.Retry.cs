using UnityEngine;

namespace Garden
{
    public sealed partial class GrovePlay
    {
        Rect RetryClose=>R(331,12,46,46);
        void RetryPage(){
            float t=VictoryAge,y=(H-618)/2;
            bool movable=!session.Stuck;
            Box(ui.Full,new Color(.036f,.046f,.13f,.87f*Mathf.SmoothStep(0,1,t/.22f)));
            if(!S.reducedMotion&&t<4){
                for(int i=0;i<(conserve?14:28);i++){
                    float v=Mathf.Repeat(i*.367f+t*(.42f+.04f*(i%5)),1);
                    float x=(i*137)%410-27*v;
                    float fade=Mathf.Sin(v*Mathf.PI)*(1-Mathf.SmoothStep(0,1,t-3));
                    ui.ImageAt("Panel",R(x,H*v,2,9+i%7),new Color(.67f,.82f,1,.43f*fade),8);
                }
            }
            float hero=Pop(t,.04f);
            if(hero>.01f){
                Art("Retry",R(195-184*hero,y+112-111*hero,368*hero,222*hero));
                for(int i=0;i<7;i++){
                    float a=i*2.4f;
                    float d=hero*(9+6*Mathf.Sin(Mathf.Min(t,4)*4+i));
                    Art("Spark",Center(new Vector2(195+166*Mathf.Cos(a),y+118+96*Mathf.Sin(a)),d));
                }
            }
            float title=Pop(t,.17f);
            if(title>.01f)Art("RetryTitle",R(195-title*160,y+217-35*title,320*title,70*title));
            ResultStat(t,y+268,0,"Level",S.stage.ToString());
            ResultStat(t,y+268,1,"Moves",B.moves.ToString());
            ResultStat(t,y+268,2,"Sets",B.done+" / "+(L.k+L.q.Length));
            bool undo=session.Restriction(Tool.Undo)==null,extra=session.Restriction(Tool.Extra)==null;
            float show=EaseHint(t,.37f,.27f);
            if(show<=0)return;
            var ink=new Color(1,1,1,show);
            Text(movable?"No winning path without a tool.":"No moves left.",R(16,y+365,358,33),18,ink);
            bool ready=t>.75f;
            void Rescue(Tool tool,float x){
                int k=(int)tool;
                var rect=R(x,y+407+12*(1-show),150,57);
                Box(rect,new Color(1,.98f,.9f,show));
                ui.ImageAt(ToolIcons[k],R(x+7,rect.y+9,39,39),new Color(1,1,1,show));
                Text(ToolNames[k],R(x+43,rect.y+4,98,26),17,new Color(.07f,.27f,.25f,show));
                int stock=S.inventory[k];
                Text(stock>0?stock+" left":session.Price(tool).price+" coins",R(x+43,rect.y+28,98,23),14,new Color(.53f,.32f,.13f,show));
                if(ready)buttons.Add((rect,()=>AskTool(tool)));
            }
            if(undo)Rescue(Tool.Undo,extra?39:120);
            if(extra)Rescue(Tool.Extra,undo?201:120);
            if(!undo&&!extra)Text("Your garden progress is safe.",R(18,y+412,354,44),16,ink);
            float p=Pop(t,.51f);
            if(p>.08f){
                var button=R(195-142*p,y+521-35*p,284*p,70*p);
                Art("HomePlay",button);
                if(p>.6f)Text("Restart for free",R(button.x,button.y-2,button.width,button.height),Mathf.RoundToInt(24*p),Color.white);
                if(ready)buttons.Add((button,()=>{previous=sheet;sheet=Sheet.Restart;}));
            }
            var garden=R(100,y+570,190,46);
            Text("Back to garden",garden,17,ink);
            if(ready)buttons.Add((garden,OpenGarden));
            if(movable&&ready)Button(RetryClose,"X",()=>{sheet=Sheet.Play;message=null;},true);
        }
    }
}
