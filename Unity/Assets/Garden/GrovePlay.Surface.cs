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
        void Paint(){
            renderBoard=flying?undoView:null;
            try{PaintFrame();}
            finally{renderBoard=null;}
        }
        void PaintFrame()
        {
            dirty=false;ui.Begin();buttons.Clear();
            var f=ui.Full;
            Box(f,Pine);
            if(sheet==Sheet.End)Finale();
            else if(HomeVisible||GardenBehindSettings){
                Gallery();
                if(SettingsOverlay){buttons.Clear();Modal();}
            }else{
                GardenBackground(f,PlayingGarden,false);
                if(session!=null){ui.PlayType=true;Header();DrawPrompt();DrawBoard();Toolbar();ui.PlayType=false;}
                if(flying){DrawFlight();if(Paying)DrawCoins();}
                else if(sheet!=Sheet.Play){buttons.Clear();Modal();}
            }
            if(transitioning)DrawTransition();
            if(entering&&ChallengeLevel)DrawChallenge();
            ui.End();
        }
        void Header()
        {
            var pause=R(15,9,50,50);
            float push=pressed!=null&&pressedRect==pause&&pause.Contains(pointer)?2:0;
            Art("PlayPause",R(pause.x+push,pause.y+push,50-2*push,50-2*push));
            buttons.Add((pause,PauseGame));
            DrawWallet();
            string level="Level "+S.stage;
            int size=S.stage>=1000?23:26;
            Text(level,R(115,10,160,49),size,Color.white);
            if(PlayingGarden%5==4||PlayingGarden/5==7){
                Art("PlayTray",R(121,11,148,47));
            }
            Text(level,R(115,8,160,49),size,GardenInk[PlayingGarden%5]);
            int shown=B.done-(DelayedCollection?1:0);
            string colors=B.Collection(L);
            float width=TrayColumns*(TraySide+5)+21;
            Art("PlayTray",R(195-width/2,TrayTop,width,TrayHeight));
            for(int j=0;j<TrayCount;j++){
                var pane=CollectionSlot(j);
                Art("PlaySlot",pane);
                if(j<shown&&j<colors.Length)Art(Tile(colors[j]),Center(pane.center,pane.width-2));
            }
        }
        const float TrayTop=72;
        Rect PromptCard=>R(16,TrayTop+TrayHeight+10,358,59);
        Rect SkipArea=>R(307,PromptCard.y+4,59,47);
        float DockTop=>H-109;
        int TrayCount=>L.k+L.q.Length;
        int TrayColumns=>TrayCount<=9?TrayCount:(TrayCount+1)/2;
        float TraySide=>Mathf.Min(TrayCount>9?29:44,342f/TrayColumns-5);
        float TrayHeight=>(TrayCount>9?2*TraySide+5:TraySide)+24;
        Rect CollectionSlot(int j){
            int row=j/TrayColumns;
            int count=Mathf.Min(TrayColumns,TrayCount-row*TrayColumns);
            float pitch=TraySide+5;
            return R(195+(j%TrayColumns-(count-1)*.5f)*pitch-TraySide/2,TrayTop+10+row*pitch,TraySide,TraySide);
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
        void DrawIce(int col,bool breaking,float growth){
            Rect slab=ColumnBounds(col);
            slab.height*=growth;
            float age=breaking?Age-CrackStart:-1;
            ui.Ice(slab,L.h,age);
            float opacity=(1-Mathf.SmoothStep(0,1,age/.09f))*Mathf.SmoothStep(0,1,(growth-.7f)/.3f);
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
            float bottom=DockTop-10;
            float baseTop=PromptCard.yMax+18;
            float top=baseTop+Mathf.Max(0,bottom-baseTop-82-L.h*Mathf.Min(72,360f/L.b.Length-6))*.35f;
            float room=bottom-top;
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
            Art("PlayRail",R(4,top+25,382,18));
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
                bool hover=dragging&&Column(pointer)==col&&drop;
                if(col==highlightedColumn)DrawSelection(x+columnWidth/2,top+37,y+height+10);
                var tint=RopeColor(brokenColumn?flightTiles[0]:target);
                float line=brokenColumn?1-Mathf.SmoothStep(0,1,(Age-.31f)/.24f):1;
                float time=entering?ColumnTime(col,visible):1;
                float growth=entering?EaseHint(time,.27f,.34f):1;
                line*=growth;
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
                if(!brokenColumn)DrawColumnHead(cap,target,hover,time);
                if(brokenColumn&&Age>.5f)continue;
                for(int row=0;row<L.h&&!brokenColumn;row++){
                    Rect slot=Slot(col,row);
                    if(revealing&&col==mistColumn&&row==mistRow)continue;
                    if(flying && col==flyTo && !Incoming(col) && !S.reducedMotion && (collecting || row>=targetHeight))continue;
                    if(row>=B.b[col].Length || (dragging&&active&&row>=B.b[col].Length-held)){
                        continue;
                    }
                    var c=B.b[col][row];
                    if(HintVisible&&active&&row>=B.b[col].Length-held)
                        Box(Center(slot.center,slot.width+4),Gold);
                    if(entering){
                        float alpha=Mathf.SmoothStep(0,1,(time-row*.024f)/.13f);
                        ui.ImageAt(Tile(c),ArrivingTile(slot,time,row),new Color(1,1,1,alpha));
                    }else Art(Tile(c),slot);
                }
                string tag=B.t[col];
                bool breaking=flying&&!S.reducedMotion&&thawing!=null&&thawing[col]=="I"&&Age<CrackEnd;
                if(growth<.002f)continue;
                if(tag=="I"||breaking)DrawIce(col,breaking,growth);
                else if(tag=="L"||opening){
                    var gate=ColumnBounds(col);gate.x+=gate.width*(1-growth)/2;gate.size*=growth;
                    ui.Gate(gate,opening?Age-UnlockStart:-1);
                }
                else if(tag=="O"||(flying&&releasingOut&&col==flyFrom))
                    DrawOutlet(col,growth,tag!="O");
            }
            if(maxShift>0){
                var left=R(10,top,44,44);var right=R(336,top,44,44);
                if(shift>0){Text("<",left,21,Pine);buttons.Add((left,()=>shift=Mathf.Max(0,shift-columnWidth)));}
                if(shift<maxShift){Text(">",right,21,Pine);buttons.Add((right,()=>shift=Mathf.Min(maxShift,shift+columnWidth)));}
            }
            if(dragging&&Source(selected))DrawHeld();
            else if(HintVisible)DrawHint();
        }
        void DrawPrompt()
        {
            var card=PromptCard;
            float y=card.y;
            if(ShowCombo){Art("PlayTray",card);ComboBanner(card);}
            else if(shortTool>=0)BalanceNotice(card);
            else{
                Art("PlayTray",card);
                string value=message??(guide>=0?Lessons[guide]:"Drag a piece to move it and all pieces below it.");
                Text(value,R(26,y,guide>=0?275:338,54),15,Pine);
                if(guide>=0){
                    var r=SkipArea;Art("PlaySkip",R(309,y+10,55,35));Text("Skip",r,14,Color.white);
                    buttons.Add((r,()=>{DismissGuide();message=null;}));
                }
            }
        }
        void Toolbar()
        {
            Art("PlayDock",R(3,DockTop,384,108));
            DrawToolKeys();
        }
        void Modal()
        {
            if(SettingsOverlay){DrawPreferences();return;}
            if(sheet==Sheet.Pause){PausePanel();return;}
            if(sheet==Sheet.Win){Victory();return;}
            if(sheet==Sheet.Dead){RetryPage();return;}
            Box(ui.Full,new Color(.02f,.14f,.14f,.68f));
            if(sheet==Sheet.Purchase){SpendPanel();return;}
            float y=H/2-195;
            Face(R(29,y,332,390),Cream);
            string title="",text="";
            float x=54;
            void Row(int row,string name,Action fn,bool pale=false)=>Button(R(x,y+155+row*55,282,45),name,fn,pale);
            switch(sheet){
                case Sheet.Restart:
                    title="Restart level?";
                    text="Your moves will be reset.\nUsed tools won't be returned.";
                    Row(1,previous==Sheet.Pause?"Back":"Keep playing",()=>{if(previous==Sheet.Pause)sheet=Sheet.Pause;else ResetView();});
                    Row(2,"Restart for free",()=>{session.Restart();EnterLevel();},true);break;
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
