using System;
using UnityEngine;

namespace Garden
{
    public sealed partial class GrovePlay
    {
        static readonly Color Pine=new Color32(18,70,63,255), Sea=new Color32(19,126,104,255),
            Cream=new Color32(255,249,226,255), Gold=new Color32(255,209,98,255),
            Muted=new Color32(70,104,95,255), Wood=new Color32(145,76,37,255);
        static Rect R(float x,float y,float w,float h)=>new Rect(x,y,w,h);
        void Box(Rect r,Color color)=>ui.ImageAt("Panel",r,color);
        void Text(string text,Rect r,int size,Color color,bool bold=true)=>ui.Label(text,r,size,color,bold);
        void Art(string id,Rect r)=>ui.ImageAt(id,r,Color.white);
        void Face(Rect r,Color color){
            Box(R(r.x,r.y+3,r.width,r.height),new Color(.04f,.19f,.14f,.36f));Box(r,color);
        }
        void Button(Rect r,string text,Action action,bool pale=false){
            Face(r,pale?new Color32(222,238,222,255):Sea);
            Text(text,r,16,pale?Pine:Color.white);buttons.Add((r,action));
        }
        void Icon(Rect r,string name,Action action){
            Face(r,Cream);ui.ImageAt(name,R(r.x+9,r.y+9,r.width-18,r.height-18),Pine);buttons.Add((r,action));
        }
        void Paint()
        {
            dirty=false;ui.Begin();buttons.Clear();
            var f=ui.Full;
            Box(f,Pine);
            float bgHeight=H+Mathf.Max(0,-f.y)+Mathf.Max(0,f.yMax-H);
            float w=Mathf.Max(435,bgHeight*420/900);
            Art("Garden",R(195-w/2,f.y,w,bgHeight));
            if(session!=null){
                Header();DrawBoard();Toolbar();
            }
            if(flying){
                float a=Mathf.Clamp01((Time.unscaledTime-flightStart)/travel);
                if(!S.reducedMotion){
                    var pos=Vector2.Lerp(flyingStart.center,flyingEnd.center,a);
                    pos.y-=Mathf.Sin(a*Mathf.PI)*32;
                    Art("Tile"+flyingColor,R(pos.x-17,pos.y-17,34,34));
                }
            }else if(sheet!=Sheet.Play){buttons.Clear();Modal();}
            ui.End();
        }
        void Header()
        {
            Icon(R(16,13,44,44),"pause",()=>sheet=Sheet.Pause);
            Face(R(278,16,98,36),Pine);
            ui.ImageAt("coin",R(283,21,26,26),Gold);
            Text(S.coins.ToString(),R(310,16,62,36),17,Cream);
            Text("P R I S M   G R O V E",R(85,6,190,20),12,Pine);
            Text("Level "+S.stage,R(77,21,206,40),31,Pine);
            var peak=S.stage%session.Rules.rhythm.period==0;
            Face(R(60,65,270,64),Cream);
            Text(peak?"CHALLENGE":"COLLECT",R(68,71,120,24),13,peak?Wood:Muted);
            Text(B.done+" / "+(L.k+L.q.Length)+" sets",R(181,69,140,26),18,Pine);
            int target=L.k+L.q.Length;
            float dx=242f/target;
            for(int j=0;j<target;j++){
                Rect pane=R(74+dx*j,101,dx-3,17);
                Box(pane,j<B.done?Sea:new Color32(211,222,203,255));
                if(j<B.done)Box(R(pane.x+4,104,pane.width-8,4),Gold);
            }
            if(B.i<L.q.Length){
                var r=R(65,139,260,42);
                Face(r,Pine);Text("NEXT",R(72,139,57,42),12,Gold);
                for(int j=B.i;j<Math.Min(B.i+2,L.q.Length);j++)
                    Mini(L.q[j],132+78*(j-B.i),154,12);
                Text("+"+(L.q.Length-B.i),R(287,139,33,42),13,Cream);
                buttons.Add((r,()=>sheet=Sheet.Supply));
            }else{
                Face(R(122,142,146,31),Pine);
                Text(B.moves+" MOVES",R(122,142,146,31),13,Cream);
            }
        }
        void Mini(string row,float x,float y,float d){
            for(int k=0;k<row.Length;k++)
                Art("Tile"+(row[k]>='a'?8:row[k]-'0'),R(x+k*d,y,d,d));
        }
        float tileHeight,firstRow;
        Rect Slot(int c,int j){
            float side=Mathf.Min(tileHeight-2,columnWidth-10);
            return R(viewport.x+(c+.5f)*columnWidth-shift-side/2,firstRow-j*tileHeight-side/2,side,side);
        }
        void DrawBoard()
        {
            int count=B.b.Length;
            float top=192,bottom=H-192,room=bottom-top;
            columnWidth=Mathf.Clamp(360f/count,45,61);
            float width=Mathf.Min(360,count*columnWidth);
            viewport=R(195-width/2,top,width,room);
            maxShift=Mathf.Max(0,count*columnWidth-width);
            shift=Mathf.Clamp(shift,0,maxShift);
            tileHeight=Mathf.Min(columnWidth-7,(room-65)/L.h);
            float height=tileHeight*L.h+11;
            float y=top+(room-height)/2;
            firstRow=y+height-6-tileHeight/2;
            Face(R(8,top-1,374,room+2),new Color32(255,249,227,242));
            for(int col=0;col<count;col++){
                float x=viewport.x+col*columnWidth-shift;
                if(x<viewport.x-1||x+columnWidth>viewport.xMax+1)continue;
                var r=R(x+2,y,columnWidth-4,height);
                bool active=selected==col;
                bool drop=selected>=0&&B.Amount(L,selected,col)>0;
                bool teach=guide==0&&((selected<0&&col==0)||(selected==0&&col==3));
                var tint=active?Pine:drop?Sea:teach?Gold:new Color32(173,197,181,255);
                Box(r,tint);
                Box(R(r.x+2,r.y+3,r.width-4,r.height-6),B.t[col]=="I"?new Color32(172,213,241,255):
                    active?new Color32(171,221,198,255):drop?new Color32(198,236,214,255):new Color32(222,230,209,255));
                for(int row=0;row<L.h;row++){
                    Rect slot=Slot(col,row);
                    if(row>=B.b[col].Length){
                        Box(R(slot.center.x-2,slot.center.y-2,4,4),new Color32(158,183,167,255));continue;
                    }
                    var c=B.b[col][row];
                    if(active && row==B.b[col].Length-1)slot.y-=5;
                    Art("Tile"+(c>='a'?8:c-'0'),slot);
                }
                string tag=B.t[col];
                if(tag!=""){
                    string label=tag=="I"?"ICE "+(2-B.moves):tag=="L"?"LOCK":"OUT";
                    Box(R(x+2,y-25,columnWidth-4,21),tag=="I"?new Color32(45,104,164,255):Pine);
                    Text(label,R(x,y-25,columnWidth,21),11,Cream);
                }else if(drop||teach)ui.ImageAt("down",R(x+columnWidth/2-11,y-26,22,22),hintTarget==col||teach?Wood:Sea);
                Text((col+1).ToString(),R(x,y+height+3,columnWidth,21),13,Muted);
            }
            if(maxShift>0){
                var left=R(10,top,44,44);var right=R(336,top,44,44);
                if(shift>0){Text("<",left,21,Pine);buttons.Add((left,()=>shift=Mathf.Max(0,shift-columnWidth)));}
                if(shift<maxShift){Text(">",right,21,Pine);buttons.Add((right,()=>shift=Mathf.Min(maxShift,shift+columnWidth)));}
            }
            if(dragging&&Source(selected)){
                var s=B.b[selected];int n=1;
                while(n<s.Length&&s[s.Length-1-n]==s[s.Length-1])n++;
                for(int j=0;j<n;j++)Art("Tile"+(s[s.Length-1]-'0'),R(pointer.x-19,pointer.y-52-16*j,38,38));
            }
        }
        void Toolbar()
        {
            float y=H-177;
            var card=R(16,y,358,59);
            Face(card,Cream);
            string value=message??(guide>=0?Lessons[guide]:"Stack matching colors. Fill a stack to collect it.");
            Text(value,R(26,y+2,guide>=0?294:338,54),15,Pine);
            if(guide>=0){
                var r=R(322,y+6,48,46);Text("Skip",r,13,Sea);
                buttons.Add((r,()=>{DismissGuide();message=null;}));
            }
            Box(R(7,H-104,376,100),new Color32(13,74,67,241));
            for(int k=0;k<4;k++){
                var tool=(Tool)k;
                string reason=session.Restriction(tool);
                var r=R(15+73*k,H-96,66,82);
                Face(r,reason==null?Cream:new Color32(187,209,192,255));
                ui.ImageAt(ToolIcons[k],R(r.x+17,r.y+4,32,32),reason==null?Sea:Muted);
                Text(ToolNames[k],R(r.x,r.y+35,66,20),14,Pine);
                string caption=reason??(S.inventory[k]>0?"x "+S.inventory[k]:session.Price(tool).price+" coins");
                Text(caption,R(r.x,r.y+54,66,24),reason==null?12:11,reason==null?Wood:Muted);
                buttons.Add((r,()=>AskTool(tool)));
            }
            var restart=R(309,H-96,66,82);
            Face(restart,Gold);ui.ImageAt("reset",R(326,H-84,32,32),Wood);
            Text("Restart",R(309,H-48,66,20),13,Wood);buttons.Add((restart,()=>sheet=Sheet.Restart));
        }
        void Modal()
        {
            Box(ui.Full,new Color(.02f,.14f,.14f,.68f));
            float y=H/2-195;
            Face(R(29,y,332,390),Cream);
            string title="",text="";
            float x=54;
            void Row(int row,string name,Action fn,bool pale=false)=>Button(R(x,y+155+row*55,282,45),name,fn,pale);
            switch(sheet){
                case Sheet.Win:
                    title=S.stage%25==0?"Window complete!":"Level clear!";
                    text=$"Level {S.stage}    /    {B.moves} moves\n+{session.Rules.win} coins"+(S.reward>session.Rules.win?"   +"+session.Rules.peakExtra+" challenge":"");
                    WindowGrid(y+144,S.stage);
                    int stage=S.stage;
                    Row(3,session.Last?"View collection":"Next level",()=>{
                        if(session.Last)sheet=Sheet.End;
                        else if(session.Continue(stage))ResetView();
                    });break;
                case Sheet.Dead:
                    title="No moves left";
                    text="Try a tool or restart for free.\nUsed tools won't be returned.";
                    Row(0,"Restart for free",()=>sheet=Sheet.Restart);
                    foreach(var t in new[]{Tool.Undo,Tool.Extra}){
                        string why=session.Restriction(t);
                        if(why==null)Row(t==Tool.Undo?1:2,ToolNames[(int)t]+(S.inventory[(int)t]>0?"  x "+S.inventory[(int)t]:"  "+session.Price(t).price+" coins"),()=>AskTool(t),true);
                    }
                    Row(3,"Garden",()=>sheet=Sheet.Garden,true);break;
                case Sheet.Restart:
                    title="Restart level?";
                    text="Your moves will be reset.\nUsed tools won't be returned.";
                    Row(1,"Keep playing",ResetView);
                    Row(2,"Restart for free",()=>{session.Restart();ResetView();},true);break;
                case Sheet.Purchase:
                    title="Use "+ToolNames[(int)purchase]+"?";
                    text="Spend "+session.Price(purchase).price+" coins?\nBalance: "+S.coins+" coins";
                    Row(1,"Spend coins",()=>{sheet=previous;ApplyTool(purchase);});
                    Row(2,"Cancel",()=>sheet=previous,true);break;
                case Sheet.Pause:
                    title="Paused";text="Progress is saved on this device.\nDeleting the app removes your save.";
                    Row(0,"Resume",ResetView);
                    Row(1,S.reducedMotion?"Motion: reduced":"Motion: full",()=>session.Settings(!S.reducedMotion),true);
                    Row(2,"Back to garden",()=>sheet=Sheet.Garden,true);
                    Row(3,"Privacy",()=>{previous=Sheet.Pause;sheet=Sheet.Privacy;},true);break;
                case Sheet.Garden:
                    title="Prism Grove";text="Chapter "+((S.stage-1)/25+1)+"    /    "+((S.stage-1)%25)+" of 25 panes\n"+S.coins+" coins";
                    WindowGrid(y+144,S.stage-1);
                    Row(3,"Continue level "+S.stage,ResetView);break;
                case Sheet.End:
                    title="Garden complete";text=session.Total+" levels cleared\n"+S.coins+" coins collected";
                    WindowGrid(y+144,S.stage);
                    Row(3,"View last result",()=>sheet=Sheet.Win);break;
                case Sheet.Privacy:
                    title="Privacy";text="Offline play. No login or advertising.\nSave data stays on this device.";
                    Row(2,"Back",()=>sheet=previous);break;
                case Sheet.Supply:
                    title="Refill queue";text="Each set brings in one stack.\nRead bottom to top from left to right.";
                    for(int j=B.i;j<L.q.Length;j++){
                        int pos=j-B.i;
                        Mini(L.q[j],70+130*(pos%2),y+151+36*(pos/2),19);
                    }
                    Row(3,"Back",()=>sheet=Sheet.Play);break;
                case Sheet.Storage:
                    title="Progress unavailable";text=problem;break;
            }
            Text(title,R(43,y+25,304,46),26,Pine);
            Text(text,R(46,y+70,298,73),16,Muted,false);
        }
        void WindowGrid(float y,int completed)
        {
            int lit=completed>0&&completed%25==0&&sheet!=Sheet.Garden?25:completed%25;
            for(int i=0;i<25;i++){
                var r=R(123+(i%5)*29,y+(i/5)*29,27,27);
                if(i<lit)Art("Tile"+((i+(S.stage-1)/25)%8),r);
                else Box(r,new Color32(211,224,196,255));
            }
        }
    }
}
