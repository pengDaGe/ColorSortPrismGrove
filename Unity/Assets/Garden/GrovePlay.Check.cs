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
            ShowHint(0,3);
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
            ShowHint(0,3);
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
            Require(S.stage==2&&S.coins==saved,"next level with exact reward");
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
            Vector2 Pick(int a,int b)=>Slot(a,B.b[a].Length-B.Amount(L,a,b)).center;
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
            Tap(new Vector2(190,H/2-18));Require(sheet==Sheet.Play,"resume");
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
                foreach(var action in paths[L.id]){
                    int beforeMoves=B.moves;
                    Press(Pick(action[0],action[1]));Drag(At(action[1]));Release(At(action[1]));flying=false;Paint();
                    Require(B.moves==beforeMoves+1,"UI route "+S.stage+" at "+total);
                    Require(B.Collection(L).Length==B.done,"collection color count");
                    total++;
                }
                Require(sheet==Sheet.Win,"win "+levelNo);
                victoryStart=Time.unscaledTime-1;Paint();Tap(new Vector2(195,H/2+256));
            }
            Require(S.coins==700 && (session.Total==12?sheet==Sheet.End:S.stage==13),"12-level acceptance");
            OpenGarden();Paint();
            Require(Lit(0)==12&&Lit(1)==0,"chapter progress");
            Require(buttons.Count==2,"home only settings and play");
            Tap(new Vector2(195,(H-646)/2+618));Require(sheet==Sheet.Garden&&chapter==CurrentGarden,"no collection entry");
            Tap(new Vector2(195,(H-646)/2+568));Require(sheet==Sheet.Play,"continue game");
            Debug.Log("INPUT_ROUTE_OK levels=12 actions="+total);
        }
        public void PreviewHome(){OpenGarden();Paint();}
    }
}
#endif
