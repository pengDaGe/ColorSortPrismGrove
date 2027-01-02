#if UNITY_EDITOR
using System;
using System.IO;
using UnityEngine;

namespace Garden
{
    public sealed partial class GrovePlay
    {
        public void CheckCarry(){
            string file=Path.Combine(Application.temporaryCachePath,Guid.NewGuid().ToString("N"),"drag.json");
            Setup(file,new Rect(0,0,390,844),390,844);
            void Require(bool ok,string reason){if(!ok)throw new Exception("Carry "+reason);}
            Vector2 At(int col)=>Slot(col,0).center;
            Require(Resources.Load<AudioClip>("IceCrack").length>.7f,"ice sound");
            B.t[2]="I";Paint();
            var slab=ColumnBounds(2);
            Require(slab.width==Slot(2,0).width&&slab.yMax==Slot(2,L.h-1).yMax,"ice dimensions");
            Press(At(0));Release(At(0));Press(At(3));Release(At(3));
            Require(selected==-1&&B.moves==0&&!flying,"taps ignored");
            ShowHint(0,3,4);
            int held=HeldCount();
            Require(held==4&&HintVisible,"hint count");
            Require(HintPoint(0,held,.5f)==At(0)&&HintPoint(0,held,2f)==At(3),"hint path");
            for(int frame=0;frame<180;frame++){
                hintStart=Time.unscaledTime-frame/60f;Paint();
                Require(B.moves==0&&B.b[0]=="2100"&&B.b[3]=="","hint preview only");
            }
            Press(At(3));Release(At(3));
            Require(B.moves==0&&!flying&&!HintVisible&&selected==-1,"tap dismisses hint");
            Press(At(0));Drag(At(0)+Vector2.right);Release(At(0));
            Require(!dragging&&B.moves==0&&!flying,"tap jitter");
            ShowHint(0,3,4);
            Press(At(0));Drag(At(1));Paint();
            Require(!HintVisible&&hintTarget==-1&&dragging,"direct drag interrupts hint");
            Require(highlightedColumn==0&&RopeColor(B.Cap(L,3))==Color.white,"source highlight and neutral rope");
            Require(RopeColor(B.Cap(L,0))==(Color)new Color32(11,136,117,255),"cap ink");
            highlightStart=Time.unscaledTime-.12f;Paint();
            Require(HighlightStrength()==1,"selection fade in");
            Require(dragCount==4&&chain[0]==At(1),"mixed stack grip");
            Release(At(0));Require(flying&&flightTiles=="2100"&&B.moves==0,"return intact");
            highlightStart=Time.unscaledTime-.16f;
            Require(HighlightStrength()==0,"selection fade out");
            flying=false;Paint();
            Press(Slot(0,2).center);Drag(At(1));
            Require(dragCount==2&&chain[0]==At(1),"middle grip");
            Require(Mathf.Abs(Vector2.Distance(chain[0],chain[1])-tileHeight)<.01f,"link length");
            CancelInput();selected=-1;Paint();
            var sample=new Level{h=4,b=new[]{"0122","","2"},t=new[]{"","",""},q=new string[0]};
            var probe=new Board(sample);
            Require(probe.Amount(sample,0,2,3)==0,"reject mixed merge");
            Require(probe.Move(sample,0,1,3)==3&&probe.b[1]=="122"&&probe.b[0]=="0","mixed suffix");
            Require(probe.Move(sample,1,2,1)==1&&probe.b[1]=="12","single suffix");
            Press(Slot(0,2).center);Drag(At(3));Paint();Release(At(3));Paint();
            Require(B.b[0]=="21"&&B.b[3]=="00"&&B.moves==1,"placed pair");
            Require(S.undo.Count==1&&S.undo[0].b[0]=="2100","undo snapshot");
            flying=false;Paint();
            Press(Slot(1,3).center);Drag(At(4));Release(At(4));Paint();
            Require(B.b[1]=="120"&&B.moves==2,"bottom grip");
            Require(B.t[2]==""&&thawing[2]=="I"&&travel>=CrackEnd,"ice break");
            foreach(float age in new[]{.02f,.14f,.26f,.43f,.62f,.79f}){
                flightStart=Time.unscaledTime-age;AdvanceEffects();Paint();Canvas.ForceUpdateCanvases();
            }
            Require(landed,"crack cue");
            var level=new Level{h=4,k=3,b=new[]{"001","","1","",""},t=new[]{"","","","",""},
                q=Array.Empty<string>(),targets=new[]{"2","0","1"}};
            var board=new Board(level);
            Require(board.Move(level,0,1,3)==3&&board.b[1]=="001"&&board.done==0,"green green red");
            board.b[0]="11";
            Require(board.Move(level,0,1,2)==0&&board.b[1]=="001","no overflow or splitting");
            Require(board.Move(level,0,1,1)==1&&board.done==0,"join exposed red");
            board.b[1]="";board.b[0]="110";
            Require(board.Amount(level,0,1,3)==0,"reject wrong leading glass");
            board.b[0]="0000";
            Require(board.Move(level,0,3,4)==4&&board.b[3]=="0000"&&board.done==0,"neutral full");
            board.b[1]="111";board.b[0]="1";
            Require(board.Move(level,0,1,1)==1&&board.done==0,"wrong full color");
            board.b[1]="";var snapshot=board.Copy();
            Require(board.Move(level,3,1,4)==4&&board.done==1&&board.Collection(level)=="0","column target");
            Require(board.Cap(level,1)=='-'&&snapshot.Cap(level,1)=='0'&&board.Amount(level,2,1,1)==0,"retire and undo");
            level.q=new[]{"0121"};level.targets=new[]{"2","0","1","","","1"};
            board=new Board(level);board.b[0]="0000";
            Require(board.Move(level,0,1,4)==4&&board.b[1]=="0121"&&board.Cap(level,1)=='1',"next target");
            flying=false;selected=-1;
            B.b[0]="000";B.b[1]="0";Paint();
            Press(At(1));Drag(At(0));Release(At(0));
            Require(collecting&&flyTargetIndex==0&&DelayedCollection,"collect flight");
            foreach(float age in new[]{.01f,.25f,.42f,.6f,.83f,.9f,1.08f}){
                flightStart=Time.unscaledTime-age;Paint();
                Require(DelayedCollection==(age<.84f),"header timing");
            }
            flying=false;Paint();
            Require(Column(At(1))==1&&Column(At(4))==4,"first gap hit testing");
            // Recreate a middle collection, then a second one on the compacted board.
            B.caps="01-..";B.b[2]="";flyTo=2;flying=true;
            flightStart=Time.unscaledTime;Paint();
            float left=At(1).x,right=At(3).x,previous=right;
            for(int frame=0;frame<=65;frame++){
                flightStart=Time.unscaledTime-(.45f+frame/120f);Paint();
                Require(Mathf.Approximately(At(1).x,left),"stationary left side");
                Require(At(3).x<=previous+.001f&&previous-At(3).x<columnWidth*.05f,"smooth slide");
                Require(Mathf.Approximately(At(4).x-At(3).x,columnWidth),"spacing");
                previous=At(3).x;
            }
            flying=false;Paint();
            Require(Mathf.Approximately(previous,right-columnWidth)&&Column(At(3))==3,"middle landing");
            B.caps="-1-..";Paint();
            Require(Column(At(1))==1&&Column(At(3))==3&&Column(At(4))==4,"multiple gaps");
            Require(Column(At(4)+Vector2.right*columnWidth)==-1,"no phantom column");
            Require(Resources.Load<AudioClip>("GlassPick").length>.15f,"glass pickup audio");
            Require(Resources.Load<AudioClip>("GlassPlace").length>.2f,"glass landing audio");
            Require(Resources.Load<AudioClip>("ColumnEntry").length>.4f,"entry audio");
            var campaign=GroveSession.LoadCampaign();
            session=new GroveSession(campaign);
            session.Rules.props.extra.unlock=1;
            L.q=new[]{"0121"};
            S.board=new Board(L){b=new[]{"0","000","2121","",""},caps="102.."};
            B.t[3]="L";
            ResetView();Paint();Canvas.ForceUpdateCanvases();
            Require(Resources.Load<AudioClip>("Unlock").length>.3f,"unlock clip");
            Require(!Source(3)&&B.Amount(L,0,3,1)==0,"closed gate");
            Require(ColumnBounds(3).width==Slot(3,0).width&&ColumnBounds(3).yMax==Slot(3,L.h-1).yMax,"gate bounds");
            float previousRight=At(2).x;
            Press(At(0));Drag(At(1));Release(At(1));
            Require(refilling&&B.b[1]=="0121"&&B.ColumnAt(4)==1&&S.undo[0].ColumnAt(1)==1,"queued last");
            Require(JsonUtility.FromJson<Board>(JsonUtility.ToJson(B)).ColumnAt(4)==1,"save order");
            flightStart=Time.unscaledTime-.01f;Paint();
            Require(Mathf.Approximately(At(2).x,previousRight),"refill start");
            void CheckArrival(int id){
                float last=float.MaxValue;
                for(int frame=0;frame<=60;frame++){
                    flightStart=Time.unscaledTime-(EntryStart+frame*.008f+.0001f);
                    AdvanceEffects();Paint();
                    float x=ColumnLeft(id);
                    Require(frame!=0||x>=ui.Full.xMax,"starts outside screen");
                    Require(x<=last+.01f,"entry direction");
                    last=x;
                }
                Require(entryPlayed,"entry sound triggered");
                flying=false;Paint();
                Require(Mathf.Abs(last-ColumnLeft(id))<.01f,"stable arrival");
                for(int i=0;i<B.b.Length;i++)if(B.Cap(L,i)!='-')
                    Require(Column(At(i))==i,"arrival hit test");
            }
            Require(OpeningGate(3)&&B.t[3]==""&&S.undo[0].t[3]=="L","unlock transition");
            for(int frame=0;frame<=80;frame++){
                float age=UnlockStart-.02f+frame/120f;
                flightStart=Time.unscaledTime-age;AdvanceEffects();Paint();Canvas.ForceUpdateCanvases();
                Require(unlockPlayed==(age>=UnlockStart),"unlock cue timing");
            }
            Require(!OpeningGate(3)&&travel>=UnlockStart+GardenGate.Duration,"gate cleared");
            CheckArrival(1);
            Require(Mathf.Approximately(At(2).x,previousRight-columnWidth),"refill slide");
            float originalWidth=columnWidth;
            ApplyTool(Tool.Extra);
            Require(extraFlight&&B.b.Length==6&&B.b[5]==""&&B.Cap(L,5)=='.'&&B.i==1,"empty extra");
            CheckArrival(5);
            Require(columnWidth<originalWidth&&At(5).x>At(1).x,"extra resize");
            session=new GroveSession(GroveSession.LoadCampaign());
            S.board=new Board(L){b=new[]{"000","","","0",""},caps="0--..",done=2,collected="12",moves=9};
            ResetView();Paint();
            int balance=S.coins;
            Press(Slot(3,0).center);Drag(Slot(0,3).center);Release(Slot(0,3).center);
            Require(Paying&&WalletValue==balance,"reward starts at previous balance");
            int saved=S.coins;
            for(int frame=0;frame<=145;frame++){
                flightStart=Time.unscaledTime-frame/60f;Paint();
                Require(WalletValue>=balance&&WalletValue<=saved&&S.coins==saved,"reward display only");
                balance=WalletValue;
            }
            Require(balance==saved&&S.reward==session.Rules.win,"reward deposited");
            Require(travel>=CoinEnd&&sheet==Sheet.Win,"coins before victory");
            flying=false;victoryStart=Time.unscaledTime;Paint();
            Require(buttons.Count==0,"no accidental skip during entrance");
            victoryStart=Time.unscaledTime-1.5f;Paint();
            Require(buttons.Count==1,"victory action");
            var nextButton=buttons[0].area.center;
            Press(nextButton);Release(nextButton);
            Require(transitioning&&S.stage==1,"departing stage");
            NextStage(1);Paint();Require(buttons.Count==0,"transition input blocked");
            transitionStart=Time.unscaledTime-.45f;UpdateTransition();Paint();
            Require(S.stage==2&&transitioning&&entering,"covered switch");
            NextStage(1);transitionStart=Time.unscaledTime-1;UpdateTransition();Paint();
            Require(!transitioning&&S.stage==2&&S.coins==saved,"next level with exact reward");
            S.settled=true;S.reducedMotion=true;sheet=Sheet.Win;
            NextStage(2);Require(S.stage==3&&!transitioning&&!entering,"reduced motion switch");
            S.stage=session.Total;S.settled=true;sheet=Sheet.Win;
            NextStage(S.stage);Require(sheet==Sheet.End&&!transitioning&&S.stage==session.Total,"last stage");
            // Recreate the original level 28 target order in an isolated test session.
            session=new GroveSession(GroveSession.LoadCampaign());
            S.stage=28;S.actual=0;S.board=new Board(L){caps="12002",moves=1};
            ResetView();Paint();
            Require(!session.Stuck,"legal moves remain");
            HintSearch.Search(L,B,out var limited,0);
            Require(limited==HintSearch.Outcome.Budget,"budget is inconclusive");
            CheckDeadEnd();
            Require(deadSearch!=null&&deadSearch.Wait(5000),"background result");
            Press(At(0));CheckDeadEnd();
            Require(sheet==Sheet.Play,"no interruption during input");
            CancelInput();CheckDeadEnd();Paint();
            Require(sheet==Sheet.Dead&&!session.Stuck,"exhausted despite moves");
            Require(buttons.Count==0,"retry entrance guard");
            victoryStart=Time.unscaledTime-1;Paint();
            var close=RetryClose.center;
            Press(close);Release(close);CheckDeadEnd();
            Require(sheet==Sheet.Play&&deadSearch==null,"dismiss once");
            var stale=S;
            session.Settings(false);
            ReportDeadEnd(stale);
            Require(sheet==Sheet.Play,"ignore stale result");
            S.board=new Board(L){moves=1};
            CheckDeadEnd();
            Require(deadSearch!=null&&deadSearch.Wait(5000),"solvable check");
            CheckDeadEnd();
            Require(sheet==Sheet.Play,"solvable not blocked");
            session=new GroveSession(GroveSession.LoadCampaign());
            S.stage=12;S.actual=1;S.boardId=L.id;
            void RetryFixture(){
                S.board=new Board(L){b=new[]{"001","112","220","",""},t=new[]{"","","","L","L"},moves=12};
                S.undo.Clear();S.undo.Add(new Board(L));flying=false;
                ResetView();victoryStart=Time.unscaledTime-1;Paint();
                Require(sheet==Sheet.Dead,"retry fixture");
            }
            void ClickRetry(float x,float offset){
                var p=new Vector2(x,(H-618)/2+offset);Press(p);Release(p);Paint();
            }
            RetryFixture();Require(buttons.Count==4,"two rescue choices");
            ClickRetry(110,432);Require(sheet==Sheet.Play&&S.used[0]==1,"retry undo");
            RetryFixture();ClickRetry(280,432);
            Require(sheet==Sheet.Play&&S.used[2]==1&&extraFlight,"retry extra");
            RetryFixture();S.undo.Clear();Paint();
            Require(buttons.Count==2,"no rescue available");
            ClickRetry(195,521);Require(sheet==Sheet.Restart,"confirm restart");
            RetryFixture();ClickRetry(195,592);Require(sheet==Sheet.Garden,"retry garden");
            session=new GroveSession(GroveSession.LoadCampaign());
            S.stage=7;S.actual=1;S.boardId=L.id;S.board=new Board(L);ResetView();Paint();
            Require(Resources.Load<AudioClip>("MistReveal").length>.8f,"mist audio");
            int stock=S.inventory[3],balanceBefore=S.coins;
            var button=ToolArea(3).center;
            Press(button);Drag(Vector2.zero);Release(Vector2.zero);
            Require(S.inventory[3]==stock&&!revealing,"tool slide cancel");
            Press(button);Release(button);
            Require(changedTool==3&&previousCount==stock,"reveal badge");
            Require(revealing&&flying&&mistColumn==3&&mistRow==1&&B.b[3]=="122","reveal cell");
            for(int frame=0;frame<47;frame++){
                flightStart=Time.unscaledTime-frame/60f;AdvanceEffects();Paint();
            }
            Interrupt();Paint();
            Require(!revealing&&!flying&&B.b[3]=="122"&&S.inventory[3]==stock-1&&S.coins==balanceBefore,"reveal interrupt");
            AskTool(Tool.Reveal);
            Require(!revealing&&S.inventory[3]==stock-1,"no mist no charge");
            S.board=new Board(L);S.reducedMotion=true;ApplyTool(Tool.Reveal);
            Require(!revealing&&!flying&&B.b[3]=="122","static reveal");
            session=new GroveSession(GroveSession.LoadCampaign());
            S.stage=15;S.actual=0;S.boardId=L.id;S.board=new Board(L);ResetView();Paint();
            Require(Resources.Load<AudioClip>("OutRelease").length>.4f,"out clip");
            Press(Slot(0,1).center);Drag(At(4));Release(At(4));
            Require(B.t[0]=="O"&&!releasingOut&&B.Amount(L,1,0,3)==0,"partial OUT");
            flying=false;Paint();
            Press(Slot(1,2).center);Drag(At(3));Release(At(3));flying=false;Paint();
            Press(At(0));Drag(At(1));Release(At(1));
            Require(releasingOut&&B.t[0]==""&&B.Amount(L,2,0,2)==2,"empty OUT");
            flightStart=Time.unscaledTime-.2f;AdvanceEffects();Paint();
            Require(outPlayed,"OUT release cue");
            Interrupt();ApplyTool(Tool.Undo);Paint();
            Require(releasingOut&&S.board.t[0]=="O"&&undoView!=null,"OUT restored");
            Interrupt();
            S.reducedMotion=false;S.inventory[2]=0;S.coins=session.Price(Tool.Extra).price;
            ResetView();Paint();
            var extraKey=ToolArea(2).center;
            Press(extraKey);Release(extraKey);Paint();
            Require(sheet==Sheet.Purchase&&S.coins==180&&S.used[2]==0,"no automatic charge");
            void ClickSpend(float dy){
                var p=new Vector2(195,H/2+dy);Press(p);Release(p);Paint();
            }
            ClickSpend(100);
            Require(sheet==Sheet.Play&&S.coins==180&&S.used[2]==0,"cancel payment");
            S.coins=179;Press(extraKey);Release(extraKey);Paint();
            Require(shortTool==2&&S.coins==179&&S.used[2]==0&&sheet==Sheet.Play,"insufficient");
            S.coins=180;Press(extraKey);Release(extraKey);Paint();
            Interrupt();Paint();
            Require(sheet==Sheet.Play&&S.coins==180,"interrupt payment");
            Press(extraKey);Release(extraKey);Paint();
            ClickSpend(28);ConfirmSpend();
            Require(changedTool==2&&previousCount==0&&S.coins==0&&S.used[2]==1,"paid extra feedback");
            Interrupt();Paint();
            Press(extraKey);Release(extraKey);
            Require(S.used[2]==1&&S.coins==0,"extra limit");
            var data=GroveSession.LoadCampaign();for(int variant=0;variant<3;variant++){
                session=new GroveSession(data);S.actual=variant;S.boardId=L.id;S.board=new Board(L);
                ResetView();Paint();
                int hintStock=S.inventory[1];
                foreach(var step in IntroRoutes[variant]){
                    lessonReady=0;TeachDrag();Paint();
                    Require(HintVisible&&lesson==step,"lesson grip");
                    Vector2 start=Slot(step.from,B.b[step.from].Length-step.take).center;
                    Press(start);Drag(At(step.to));Require(!HintVisible,"hand released");
                    Release(At(step.to));flying=false;Paint();
                }
                Require(B.done==1&&guide==-1&&(S.tutorialFlags&1)!=0&&!S.assisted&&S.inventory[1]==hintStock,"first collection");
                Require(HintSearch.Solve(L,B)!=null,"tutorial leaves a solution");
            }
            var lessonSave=new SaveStore(file+".lesson");
            session=new GroveSession(data,lessonSave);ResetView();Paint();
            lessonReady=0;TeachDrag();Paint();
            Press(At(0));Drag(At(1));Release(At(1));flying=false;
            lessonReady=0;TeachDrag();Paint();
            Require(B.moves==0&&HintVisible,"retry invalid drag");
            Press(At(0));Drag(At(3));Release(At(3));flying=false;
            session=new GroveSession(data,lessonSave);ResetView();
            lessonReady=0;TeachDrag();Require(alternate!=null&&alternate.Wait(5000),"alternate path");
            TeachDrag();Paint();Require(HintVisible&&B.moves==1,"alternate hint");
            var skip=SkipArea.center;Press(skip);Release(skip);session=new GroveSession(data,lessonSave);ResetView();TeachDrag();
            Require(guide==-1&&!HintVisible&&(S.tutorialFlags&1)!=0,"skip saved");
            session=new GroveSession(GroveSession.LoadCampaign());
            S.stage=12;S.actual=1;S.boardId=L.id;S.board=new Board(L);ResetView();Paint();
            int[][] moves={new[]{2,4,3},new[]{0,2,3},new[]{1,0,2},new[]{4,1,1},new[]{0,4,1},new[]{2,0,2},new[]{4,2,2},new[]{0,4,2},new[]{2,1,1},new[]{0,2,1}};
            for(int i=0;i<moves.Length;i++){
                var m=moves[i];
                Press(Slot(m[0],B.b[m[0]].Length-m[2]).center);Drag(At(m[1]));Release(At(m[1]));
                Require(flying,"combo route");
                if(i>=5&&i<=8){
                    Require(B.combo==i-4&&Resources.Load<AudioClip>("Combo"+B.combo),"combo tier");
                    flightStart=Time.unscaledTime-.36f;AdvanceEffects();Paint();
                    Require(chimePlayed,"combo audio trigger");
                    Require(!session.Move(0,0)&&B.combo==i-4,"reject keeps chain");
                }
                flying=false;Paint();
            }
            Require(B.combo==0,"ordinary move ends combo");
            ApplyTool(Tool.Undo);Require(B.combo==4&&!ShowCombo,"undo restores chain");
            Interrupt();ApplyTool(Tool.Undo);Require(B.combo==3&&!ShowCombo,"reverse collection silent");
            Interrupt();
            session=new GroveSession(data);
            foreach(var size in new[]{new Vector2(320,568),new Vector2(390,844),new Vector2(430,932)}){
                Resize(new Rect(0,32,size.x,size.y-80),(int)size.x,(int)size.y);
                foreach(int stage in new[]{1,12,15,20,995,1000}){
                    S.stage=stage;S.actual=2;S.boardId=L.id;S.board=new Board(L);
                    ResetView();Paint();
                    Require(PromptCard.yMax<viewport.y&&viewport.yMax<DockTop,"prompt and board spacing");
                    Require(PromptCard.Contains(SkipArea.center),"skip in prompt");
                    for(int j=0;j<TrayCount;j++){
                        var pane=CollectionSlot(j);
                        Require(pane.xMin>0&&pane.xMax<390&&pane.yMin>60&&pane.yMax<PromptCard.y,"tray bounds");
                        for(int i=0;i<j;i++)Require(!CollectionSlot(i).Overlaps(pane),"tray spacing");
                    }
                    for(int j=0;j<B.b.Length;j++){
                        var last=Slot(j,L.h-1);
                        Require(last.yMax+25<DockTop&&Column(last.center)==j,"play layout");
                    }
                }
            }
            var restartPoint=ToolArea(4).center;
            Press(restartPoint);Release(restartPoint);Paint();
            Require(sheet==Sheet.Play&&entering&&B.moves==0,"toolbar restart entrance");
            int checkedLevels=0;
            foreach(var stage in GroveSession.LoadCampaign().stages)
                foreach(var variant in stage.variants){
                    Require(new Board(variant).HasMove(variant),"blocked opening "+variant.id);
                    checkedLevels++;
                }
            Debug.Log("GARDEN_CARRY_OK openings="+checkedLevels);
        }
        public void CheckInput(System.Collections.Generic.Dictionary<string,System.Collections.Generic.List<int[]>> paths)
        {
            string file=Path.Combine(Application.temporaryCachePath,"GroveCheck-"+Guid.NewGuid().ToString("N"),"qa.json");
            Setup(file,new Rect(0,0,390,844),390,844);
            void Require(bool ok,string reason){if(!ok)throw new Exception("UI check "+reason);}
            Require(!LowCost(0)&&!LowCost(1)&&LowCost(2)&&LowCost(3)&&LowCost(10),"thermal policy");
            Vector2 At(int col)=>Slot(col,0).center;
            void Tap(Vector2 pos){Press(pos);Release(pos);flying=false;Paint();}
            Tap(At(0));Tap(At(3));Require(selected==-1&&B.moves==0,"no tap transfer");
            Press(Slot(0,2).center);Drag(At(3));Release(At(3));flying=false;Paint();
            Require(B.moves==1&&B.b[3]=="00","pair");
            var restored=new GroveSession(GroveSession.LoadCampaign(),new SaveStore(file));
            Require(restored.State.board.b[3]=="00","saved");
            Press(At(0));Drag(At(1));
            Require(dragging&&Mathf.Approximately(dragSide,Slot(0,0).width),"drag size");
            CancelInput();selected=-1;Paint();
            Tap(new Vector2(35,32));Require(sheet==Sheet.Pause,"pause");
            string snapshot=JsonUtility.ToJson(S);
            pauseStart=Time.unscaledTime-1;Paint();
            var resume=new Vector2(195,H/2+12);
            Press(resume);Drag(Vector2.zero);Release(Vector2.zero);Paint();
            Require(sheet==Sheet.Pause&&!resuming,"cancel press");
            Tap(new Vector2(195,H/2+208));Require(sheet==Sheet.Privacy,"pause privacy");
            Tap(new Vector2(195,H/2+155));Require(sheet==Sheet.Pause,"privacy return");
            Tap(resume);Require(resuming&&buttons.Count==0,"resume guard");
            pauseStart=Time.unscaledTime-1;UpdatePause();Paint();
            Require(sheet==Sheet.Play&&snapshot==JsonUtility.ToJson(S),"resume unchanged");
            PauseGame();pauseStart=Time.unscaledTime-1;Paint();
            Tap(new Vector2(242.5f,H/2+100));Require(sheet==Sheet.Garden,"pause garden");
            Tap(HomePlay.center);Require(sheet==Sheet.Play&&!entering,"garden resume");
            PauseGame();pauseStart=Time.unscaledTime-1;Paint();
            Tap(new Vector2(147.5f,H/2+100));Require(sheet==Sheet.Play&&B.moves==0&&entering,"pause restart entrance");
            var level=session.Current;
            var before=S.board;
            S.board=new Board(level){b=new[]{"0012","1120","2201","",""},t=new[]{"","","","L","L"}};
            ResetView();Paint();Require(sheet==Sheet.Dead,"rescue");
            S.board=before;
            foreach(var size in new[]{new Vector2(320,568),new Vector2(375,667),new Vector2(390,844),new Vector2(430,932)}){
                Resize(new Rect(Vector2.zero,size),(int)size.x,(int)size.y);
                ResetView();Paint();Require(viewport.height>170&&Column(At(0))==0,"layout");
            }
            var data=GroveSession.LoadCampaign();
            session=new GroveSession(data);
            Resize(new Rect(0,0,390,844),390,844);
            ResetView();Paint();
            int total=0;
            for(int levelNo=1;levelNo<=12;levelNo++){
                Require(S.stage==levelNo&&sheet==Sheet.Play,"advance");
                if(levelNo==5||levelNo==10){
                    Require(entering&&ChallengeDelay>0,"challenge arrival");
                    entranceStart=Time.unscaledTime-.52f;Paint();Canvas.ForceUpdateCanvases();
                    Require(ColumnTime(0,B.b.Length)<0&&B.moves==0,"emblem before pieces");
                }
                foreach(var action in paths[L.id]){
                    int beforeMoves=B.moves;
                    Press(Slot(action[0],B.b[action[0]].Length-action[2]).center);Drag(At(action[1]));Release(At(action[1]));flying=false;Paint();
                    Require(B.moves==beforeMoves+1,"UI route "+S.stage+" at "+total);
                    Require(B.Collection(L).Length==B.done,"collection color count");
                    total++;
                }
                Require(sheet==Sheet.Win,"win "+levelNo);
                victoryStart=Time.unscaledTime-1;Paint();Tap(new Vector2(195,H/2+256));
                if(transitioning){
                    if(levelNo==2)Interrupt();
                    else{transitionStart=Time.unscaledTime-1;UpdateTransition();}
                    Paint();
                }
            }
            Require(S.coins==700 && (session.Total==12?sheet==Sheet.End:S.stage==13),"12-level acceptance");
            OpenGarden();Paint();
            Require(Lit(0)==12&&Lit(1)==0,"chapter progress");
            Require(buttons.Count==2,"home only settings and play");
            foreach(var size in new[]{new Vector2(320,568),new Vector2(390,844),new Vector2(430,932)}){
                Resize(new Rect(0,30,size.x,size.y-88),(int)size.x,(int)size.y);Paint();
                Require(HomePlay.yMax<=H&&HomePlay.y>H*.605f+99,"home safe area");
            }
            Resize(new Rect(0,0,390,844),390,844);Paint();
            var music=Resources.Load<AudioClip>("GardenLight");
            Require(music&&music.channels==2&&music.loadType==AudioClipLoadType.Streaming&&Mathf.Abs(music.length-68.571f)<.05f,"music import");
            musicOn=true;Require(MusicWanted,"home music");
            focusLost=true;Require(!MusicWanted,"music focus loss");focusLost=false;
            backgrounded=true;Require(!MusicWanted,"music suspended");backgrounded=false;
            Tap(HomeSettings.center);Require(sheet==Sheet.Settings&&MusicWanted,"home settings music");
            Require(GardenBehindSettings,"home settings background");
            settingsStart=Time.unscaledTime-1;Paint();
            Tap(HomePlay.center);Require(sheet==Sheet.Settings,"no home click through");
            Tap(new Vector2(195,H/2+89));Require(sheet==Sheet.Privacy&&GardenBehindSettings,"privacy over home");
            Tap(new Vector2(195,H/2+163));Require(sheet==Sheet.Settings&&GardenBehindSettings,"back to settings");
            Tap(new Vector2(195,H/2+163));Require(sheet==Sheet.Garden,"return home");
            Tap(HomeSettings.center);settingsStart=Time.unscaledTime-1;Paint();
            Tap(new Vector2(341,H/2-179));Require(sheet==Sheet.Garden,"close settings");
            Tap(new Vector2(195,H*.605f+47));Require(sheet==Sheet.Garden&&chapter==CurrentGarden,"no collection entry");
            Tap(HomePlay.center);Require(sheet==Sheet.Play&&entering&&!MusicWanted,"continue game");
            Debug.Log("HOME_MUSIC_OK");
            Press(At(0));Require(!entering&&down==0,"interrupt entrance");CancelInput();
            S.reducedMotion=true;EnterLevel();Require(!entering,"reduced motion");
            S.reducedMotion=false;B.moves=1;EnterLevel();Require(!entering,"resume without replay");
            Debug.Log("INPUT_ROUTE_OK levels=12 actions="+total);
        }
        public void CheckGrowth(){
            Setup(Path.Combine(Application.temporaryCachePath,Guid.NewGuid().ToString("N"),"growth.json"),new Rect(0,0,390,844),390,844);
            void Require(bool ok,string reason){if(!ok)throw new Exception("Growth "+reason);}
            var data=GroveSession.LoadCampaign();
            session=new GroveSession(data);
            var cells=new System.Collections.Generic.HashSet<Vector2>();
            for(int i=0;i<25;i++){
                var p=GardenWindow.CenterOf(i);
                Require(cells.Add(p)&&new Rect(0,0,300,300).Contains(p),"unique pane");
            }
            for(int stageNo=1;stageNo<=session.Total;stageNo++){
                int garden=(stageNo-1)/25;
                S.stage=stageNo;S.settled=false;
                Require(ChallengeLevel==(stageNo%5==0),"challenge schedule");
                Require(CurrentGarden==garden&&Lit(garden)==(stageNo-1)%25,"growth before win");
                S.settled=true;
                Require(Lit(garden)==(stageNo-1)%25+1,"one blossom per win");
                Require(ChapterWon==(stageNo%25==0),"chapter boundary");
                Require(PlayingGarden==garden,"theme during settlement");
                if(stageNo%25==0&&stageNo<session.Total)
                    Require(CurrentGarden==garden+1&&Lit(CurrentGarden)==0,"new garden");
            }
            S.reducedMotion=true;OpenGarden();Paint();Canvas.ForceUpdateCanvases();
            Require(chapter==39&&Lit(chapter)==25&&buttons.Count==2,"full garden");
            var paths=System.IO.File.ReadAllLines(Path.Combine(Application.dataPath,"../../Tests/paths.tsv"));
            int celebrations=0;
            for(int stage=25;stage<=session.Total;stage+=25){
                session=new GroveSession(data);S.stage=stage;S.board=new Board(L);S.boardId=L.id;
                var row=paths[(stage-1)*3+S.actual].Split('\t');
                Require(row[0]==L.id,"chapter board");
                foreach(string triple in row[1].Split(' ')){
                    var m=Array.ConvertAll(triple.Split(','),int.Parse);
                    Require(session.Move(m[0],m[1],m[2]),"chapter move");
                }
                Require(ChapterWon&&S.reward==55,"chapter earned");
                int balance=S.coins;
                ResetView();Paint();
                Require(VictoryAge>=4&&buttons.Count==1,"restored chapter");
                if(session.Last){
                    var save=new SaveStore(Path.Combine(Application.temporaryCachePath,Guid.NewGuid().ToString("N"),"finale.json"));
                    save.Write(S);session=new GroveSession(data,save);ResetView();Paint();
                    Require(sheet==Sheet.End&&S.coins==balance&&S.settled,"restore finale");
                    sheet=Sheet.Win;victoryStart=Time.unscaledTime-2.2f;UpdateFinale();Paint();
                    Require(sheet==Sheet.Win&&buttons.Count==0,"finish last window first");
                    victoryStart=Time.unscaledTime-3;UpdateFinale();Paint();
                    Require(sheet==Sheet.End&&buttons.Count==0,"automatic finale");
                    finaleStart=Time.unscaledTime-3;Paint();
                    var back=buttons[0].area.center;Press(back);Release(back);Paint();
                    Require(sheet==Sheet.Garden&&buttons.Count==2,"completed home");
                    Press(HomePlay.center);Release(HomePlay.center);Paint();
                    Require(sheet==Sheet.End&&S.coins==balance&&!session.Continue(stage),"replay without rewards");
                    celebrations++;continue;
                }
                victoryStart=Time.unscaledTime-.9f;Paint();
                Require(buttons.Count==0,"wait for last pane");
                victoryStart=Time.unscaledTime-2.2f;Paint();
                Require(buttons.Count==1,"chapter action");
                var next=buttons[0].area.center;Press(next);Release(next);
                if(transitioning)FinishTransition();
                Require(S.coins==balance,"no extra payout");
                Require(stage==session.Total?sheet==Sheet.End:S.stage==stage+1&&sheet==Sheet.Play,"chapter exit");
                celebrations++;
            }
            Debug.Log("CHAPTER_OK count="+celebrations);
            Debug.Log("GARDEN_GROWTH_OK levels="+session.Total+" chapters="+Chapters);
        }
        public void PreviewHome(){OpenGarden();Paint();}
    }
}
#endif
