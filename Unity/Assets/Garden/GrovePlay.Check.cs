#if UNITY_EDITOR
using System;
using System.IO;
using UnityEngine;

namespace Garden
{
    public sealed partial class GrovePlay
    {
        public void CheckInput(System.Collections.Generic.Dictionary<string,System.Collections.Generic.List<int[]>> paths)
        {
            string file=Path.Combine(Application.temporaryCachePath,"GroveCheck-"+Guid.NewGuid().ToString("N"),"qa.json");
            Setup(file,new Rect(0,0,390,844),390,844);
            void Require(bool ok,string reason){if(!ok)throw new Exception("UI check "+reason);}
            Require(!LowCost(0)&&!LowCost(1)&&LowCost(2)&&LowCost(3)&&LowCost(10),"thermal policy");
            Vector2 At(int col)=>Slot(col,0).center;
            void Tap(Vector2 pos){Press(pos);Release(pos);flying=false;Paint();}
            Tap(At(0));Require(selected==0,"pick");
            Tap(At(1));Require(selected==0&&B.moves==0,"illegal");
            Tap(At(3));Require(B.moves==1&&B.b[3]=="00","pair");
            var restored=new GroveSession(GroveSession.LoadCampaign(),new SaveStore(file));
            Require(restored.State.board.b[3]=="00","saved");
            Press(At(1));Drag(At(0));Release(At(0));flying=false;Paint();
            Require(B.moves==2&&B.b[0]=="211","drag");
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
                    if(total%2==0){Tap(At(action[0]));Tap(At(action[1]));}
                    else {Press(At(action[0]));Drag(At(action[1]));Release(At(action[1]));flying=false;Paint();}
                    Require(B.moves==beforeMoves+1,"UI route "+S.stage+" at "+total);
                    Require(B.Collection(L).Length==B.done,"collection color count");
                    total++;
                }
                Require(sheet==Sheet.Win,"win "+levelNo);
                Tap(new Vector2(195,H/2+148));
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
