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
            if(session!=null && (sheet==Sheet.Garden||sheet==Sheet.Album||sheet==Sheet.End)){
                Gallery();
            }else{
                if(session!=null){Header();DrawBoard();Toolbar();}
                if(flying){DrawFlight();if(Paying)DrawCoins();}
                else if(sheet!=Sheet.Play){buttons.Clear();Modal();}
            }
            ui.End();
        }
        void Header()
        {
            Icon(R(16,13,44,44),"pause",()=>sheet=Sheet.Pause);
            Face(R(278,16,98,36),Pine);
            DrawWallet();
            Text("P R I S M   G R O V E",R(85,6,190,20),12,Pine);
            Text("Level "+S.stage,R(77,21,206,40),31,Pine);
            var peak=S.stage%session.Rules.rhythm.period==0;
            Face(R(13,76,364,108),Cream);
            int shown=B.done-(DelayedCollection?1:0);
            Text(peak?"CHALLENGE":"COLLECT",R(22,82,140,24),13,peak?Wood:Muted);
            Text(shown+" / "+(L.k+L.q.Length)+" sets",R(210,82,155,24),18,Pine);
            int target=L.k+L.q.Length;
            string colors=B.Collection(L);
            for(int j=0;j<target;j++){
                var pane=CollectionSlot(j);
                Box(pane,new Color32(165,191,182,255));
                Box(R(pane.x+2,pane.y+2,pane.width-4,pane.height-4),new Color32(229,239,230,255));
                if(j<shown && j<colors.Length) ui.ImageAt(Tile(colors[j]),R(pane.x+2,pane.y+2,pane.width-4,pane.height-4),Color.white);
            }
            Text(B.moves+" MOVES",R(120,156,150,23),12,Muted);
        }
        Rect CollectionSlot(int j){
            int count=L.k+L.q.Length, perRow=Math.Min(9,count);
            float side=Mathf.Min(count>9?23:34,328f/perRow-3);
            return R(195-perRow*(side+4)/2+(j%perRow)*(side+4),109+(j/perRow)*(side+3),side,side);
        }
        void Mini(string row,float x,float y,float d){
            for(int k=0;k<row.Length;k++)
                Art("Tile"+(row[k]>='a'?8:row[k]-'0'),R(x+k*d,y,d,d));
        }
        float tileHeight,firstRow;
        // Keep board indices stable for saves, hints and undo. Only the layout closes gaps.
        bool ClosingGap=>flying&&collecting&&!S.reducedMotion;
        bool Incoming(int col)=>Adding&&col==flyTo&&(extraFlight||Age>=RefillStart||S.reducedMotion);
        int GapRank=>refilling?oldRank:VisibleBefore(flyTo);
        float GapProgress{
            get{
                if(!ClosingGap)return 1;
                float t=Mathf.Clamp01((Age-.51f)/.36f);
                return t*t*t*(10+t*(-15+6*t));
            }
        }
        int Rank(Board board,int col){
            int n=0;
            for(int j=0;j<board.b.Length;j++){
                int id=board.ColumnAt(j);
                if(id==col)break;
                if(board.Cap(L,id)!='-')n++;
            }
            return n;
        }
        int VisibleBefore(int col)=>Rank(B,col);
        float ColumnLeft(int col){
            float rank=VisibleBefore(col);
            if(ClosingGap){
                if(col==flyTo&&!Incoming(col))rank=GapRank;
                else if(col!=flyTo&&rank>=GapRank)rank+=1-GapProgress;
            }
            float x=viewport.x+rank*columnWidth-shift;
            return Incoming(col)?Mathf.Lerp(ui.Full.xMax+2,x,EntryProgress):x;
        }
        Rect Slot(int c,int j){
            float side=Mathf.Min(tileHeight-2,columnWidth-10);
            return R(ColumnLeft(c)+(columnWidth-side)/2,firstRow+j*tileHeight-side/2,side,side);
        }
        Rect ColumnBounds(int col){
            Rect slab=Slot(col,0);
            slab.yMax=Slot(col,L.h-1).yMax;
            return slab;
        }
        void DrawIce(int col,bool breaking){
            Rect slab=ColumnBounds(col);
            float age=breaking?Age-CrackStart:-1;
            ui.Ice(slab,L.h,age);
            float opacity=1-Mathf.SmoothStep(0,1,age/.09f);
            if(opacity<=0)return;
            float h=Mathf.Min(23,slab.width*.49f);
            Rect badge=R(slab.x+1,slab.center.y-h/2,slab.width-2,h);
            Box(badge,new Color(.045f,.28f,.5f,.91f*opacity));
            Text(breaking||B.moves==1?"ICE 1":"ICE 2",badge,Mathf.Min(13,Mathf.FloorToInt(badge.width*.27f)),new Color(1,1,1,opacity));
        }
        // Base glass inks in Tools/DrawGarden.cjs, indexed by the column cap.
        static readonly Color32[] RopeInks={
            new Color32(11,136,117,255),new Color32(223,98,60,255),
            new Color32(77,115,202,255),new Color32(223,150,32,255),
            new Color32(148,92,196,255),new Color32(198,80,136,255),
            new Color32(88,147,52,255),new Color32(68,81,99,255)
        };
        static Color RopeColor(char cap)=>cap>='0'&&cap<='7'?(Color)RopeInks[cap-'0']:Color.white;
        int highlightedColumn=-1;
        float highlightStart,highlightPeak;
        float HighlightStrength(){
            float elapsed=Time.unscaledTime-highlightStart;
            return dragging?Mathf.SmoothStep(0,1,elapsed/.105f):
                highlightPeak*(1-Mathf.SmoothStep(0,1,elapsed/.145f));
        }
        void DrawSelection(float center,float top,float bottom){
            float strength=S.reducedMotion?1:HighlightStrength();
            float width=(columnWidth-3)*Mathf.Lerp(.91f,1,strength);
            var r=R(center-width/2,top,width,bottom-top);
            Box(r,new Color(1,1,1,.24f*strength));
            r.xMin+=1.3f;r.xMax-=1.3f;r.yMin+=1.3f;r.yMax-=1.3f;
            Box(r,new Color(1,.99f,.88f,.26f*strength));
        }
        void DrawBoard()
        {
            int count=B.b.Length;
            float top=199,bottom=H-187,room=bottom-top;
            int visible=VisibleBefore(count);
            bool fit=L.q.Length>0||count>L.b.Length;
            // Keep slot spacing stable on ordinary collections. Extra fits the live columns.
            int slots=B.extraLayoutSlots>0?Mathf.Clamp(B.extraLayoutSlots,visible,count):count;
            columnWidth=Mathf.Clamp(360f/slots,fit?0:45,78);
            float width=Mathf.Min(360,slots*columnWidth);
            float layoutLeft=195-width/2;
            if(flying&&extraFlight){
                float u=EntryProgress;
                columnWidth=Mathf.Lerp(oldWidth,columnWidth,u);
                layoutLeft=Mathf.Lerp(oldLeft,layoutLeft,u);
                shift=Mathf.Lerp(previousShift,0,u);
            }
            viewport=R(layoutLeft,top,width,room);
            float endShift=Mathf.Max(0,visible*columnWidth-width);
            float startShift=Mathf.Max(0,(visible+1)*columnWidth-width);
            maxShift=fit?0:Mathf.Lerp(startShift,endShift,GapProgress);
            if(!flying||!extraFlight)shift=Mathf.Clamp(shift,0,maxShift);
            tileHeight=Mathf.Min(columnWidth-6,(room-82)/L.h);
            float height=tileHeight*L.h+11;
            float y=top+44;
            firstRow=y+tileHeight/2+6;
            Box(R(7,top+25,376,12),new Color32(81,132,118,255));
            Box(R(9,top+26,372,3),new Color32(194,227,210,255));
            for(int col=0;col<count;col++){
                float x=ColumnLeft(col);
                if(Adding){
                    if(x>=ui.Full.xMax||x+columnWidth<=ui.Full.xMin)continue;
                }else if(ClosingGap){
                    if(x+columnWidth<=viewport.x||x>=viewport.xMax)continue;
                }else if(x<viewport.x-1||x+columnWidth>viewport.xMax+1)continue;

                bool brokenColumn=ClosingGap&&col==flyTo&&!Incoming(col);
                char target=B.Cap(L,col);
                if(target=='-'&&!brokenColumn)continue;
                bool active=selected==col;
                bool drop=dragging?B.Amount(L,selected,col,dragCount)>0:hintTarget==col;
                bool teach=guide==0&&!HintVisible&&col==3;
                bool hover=dragging&&Column(pointer)==col&&drop;
                if(col==highlightedColumn)DrawSelection(x+columnWidth/2,top+37,y+height+10);
                var tint=RopeColor(brokenColumn?flightTiles[0]:target);
                float line=brokenColumn?1-Mathf.SmoothStep(0,1,(Age-.31f)/.24f):1;
                bool opening=OpeningGate(col);
                if(B.t[col]=="L")line=0;
                if(opening)line=Mathf.SmoothStep(0,1,(Age-UnlockStart-.205f)/.32f);
                if(HintVisible&&col==hintTarget)HintDestination(col);
                if(line>0){
                    var rope=R(x+columnWidth/2-3,top+30,6,(height+18)*line);
                    Box(R(rope.x-1,rope.y+1,8,rope.height),new Color(.04f,.23f,.19f,.14f));
                    Box(rope,tint);
                }
                var cap=R(x+5,top-2,columnWidth-10,28);
                int held=active?HeldCount():0;
                if(!brokenColumn) {
                    Box(cap,hover?Gold:Cream);
                    // The cap is the collection requirement for this column,
                    // not the current bottom glass or the initial board color.

                    if(target!='.'){
                        Art(Tile(target),R(cap.center.x-13,cap.y+1,26,26));
                    }else{
                        Box(R(cap.center.x-13,cap.y+1,26,26),new Color32(181,210,199,255));
                        Box(R(cap.center.x-10,cap.y+4,20,20),new Color32(232,244,235,255));
                    }
                }
                if(brokenColumn&&Age>.5f)continue;
                for(int row=0;row<L.h&&!brokenColumn;row++){
                    Rect slot=Slot(col,row);
                    if(flying && col==flyTo && !Incoming(col) && !S.reducedMotion && (collecting || row>=targetHeight))continue;
                    if(row>=B.b[col].Length || (dragging&&active&&row>=B.b[col].Length-held)){
                        continue;
                    }
                    var c=B.b[col][row];
                    if(HintVisible&&active&&row>=B.b[col].Length-held)
                        Box(Center(slot.center,slot.width+4),Gold);
                    Art(Tile(c),slot);
                }
                string tag=B.t[col];
                bool breaking=flying&&!S.reducedMotion&&thawing!=null&&thawing[col]=="I"&&Age<CrackEnd;
                if(tag=="I"||breaking)DrawIce(col,breaking);
                else if(tag=="L"||opening)ui.Gate(ColumnBounds(col),opening?Age-UnlockStart:-1);
                else if(tag!=""){
                    Box(R(x+2,y-25,columnWidth-4,21),Pine);
                    Text("OUT",R(x,y-25,columnWidth,21),11,Cream);
                }else if(teach&&!dragging)ui.ImageAt("down",R(x+columnWidth/2-10,y+height-4,20,20),Wood);
            }
            if(maxShift>0){
                var left=R(10,top,44,44);var right=R(336,top,44,44);
                if(shift>0){Text("<",left,21,Pine);buttons.Add((left,()=>shift=Mathf.Max(0,shift-columnWidth)));}
                if(shift<maxShift){Text(">",right,21,Pine);buttons.Add((right,()=>shift=Mathf.Min(maxShift,shift+columnWidth)));}
            }
            if(dragging&&Source(selected))DrawHeld();
            else if(HintVisible)DrawHint();
        }
        void Toolbar()
        {
            float y=H-177;
            var card=R(16,y,358,59);
            Face(card,Cream);
            string value=message??(guide>=0?Lessons[guide]:"Drag a piece to move it and all pieces below it.");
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
            if(sheet==Sheet.Win){Victory();return;}
            Box(ui.Full,new Color(.02f,.14f,.14f,.68f));
            float y=H/2-195;
            Face(R(29,y,332,390),Cream);
            string title="",text="";
            float x=54;
            void Row(int row,string name,Action fn,bool pale=false)=>Button(R(x,y+155+row*55,282,45),name,fn,pale);
            switch(sheet){
                case Sheet.Dead:
                    title="No moves left";
                    text="Try a tool or restart for free.\nUsed tools won't be returned.";
                    Row(0,"Restart for free",()=>sheet=Sheet.Restart);
                    foreach(var t in new[]{Tool.Undo,Tool.Extra}){
                        string why=session.Restriction(t);
                        if(why==null)Row(t==Tool.Undo?1:2,ToolNames[(int)t]+(S.inventory[(int)t]>0?"  x "+S.inventory[(int)t]:"  "+session.Price(t).price+" coins"),()=>AskTool(t),true);
                    }
                    Row(3,"Garden",OpenGarden,true);break;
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
                    Row(1,"Settings",OpenSettings,true);
                    Row(2,"Back to garden",OpenGarden,true);
                    Row(3,"Privacy",()=>{privacyBack=sheet;sheet=Sheet.Privacy;},true);break;
                case Sheet.Settings:SettingsPanel(y);return;
                case Sheet.Privacy:
                    PrivacyPanel(y);return;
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
    }
}
