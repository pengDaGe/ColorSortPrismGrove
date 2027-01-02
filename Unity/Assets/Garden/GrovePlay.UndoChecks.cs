#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Garden
{
    public sealed partial class GrovePlay
    {
        public void CheckUndo(Dictionary<string,List<int[]>> paths){
            var dir=Path.Combine(Application.temporaryCachePath,"Undo-"+Guid.NewGuid().ToString("N"));
            Setup(Path.Combine(dir,"setup.json"),new Rect(0,0,390,844),390,844);
            var data=GroveSession.LoadCampaign();
            int boards=0,restored=0,locked=0,finished=0;
            var events=new Dictionary<string,int>();
            string context="";
            void Check(bool ok,string label){
                if(!ok)throw new Exception("Undo "+context+" "+label);
            }
            // Use a fresh attempt for each probe without changing stock or per-level limits.
            GroveSession Attempt(int stage,int variant,Board board,SaveStore store=null){
                var g=new GroveSession(data,store);
                var s=g.State;
                s.stage=stage;s.rank=s.actual=variant;s.boardId=g.Current.id;s.board=board.Copy();
                return g;
            }
            void Sample(string name,int stage,int variant,Board before,int[] step,string after){
                if(events.ContainsKey(name)){events[name]++;return;}
                events[name]=1;
                var store=new SaveStore(Path.Combine(dir,name+".json"));
                session=Attempt(stage,variant,before,store);
                flying=false;ResetView();Paint();
                var centers=new Vector2[B.b.Length];
                for(int j=0;j<centers.Length;j++)centers[j]=Slot(j,0).center;
                var from=Slot(step[0],B.b[step[0]].Length-step[2]).center;
                var to=centers[step[1]];
                var mid=Vector2.Lerp(from,to,.5f)-Vector2.up*19;
                Press(from);Drag(mid);Drag(to);Release(to);
                Check(flying&&JsonUtility.ToJson(B)==after,name+" drag");
                flying=false;
                session=new GroveSession(data,store);
                Check(!session.Recovered&&JsonUtility.ToJson(B)==after,name+" reload move");
                ResetView();Paint();
                Check(sheet==Sheet.Play,name+" playable");
                var undo=new Vector2(48,H-55);
                Press(undo);Release(undo);Paint();Canvas.ForceUpdateCanvases();
                Check(flying&&undoView!=null&&undoPath!=null,name+" reverse started");
                string originalSnapshot=JsonUtility.ToJson(before);
                for(int frame=0;frame<=60;frame++){
                    flightStart=Time.unscaledTime-travel*frame/60f;
                    Paint();
                    Check(JsonUtility.ToJson(B)==originalSnapshot,name+" immutable");
                }
                Check(Vector2.Distance(ReturnPoint(0),from)<.1f,name+" reverse landing");
                flightStart=Time.unscaledTime-rewindTime-.17f;
                Check(Vector2.Distance(ReturnPoint(0),mid)<.3f,name+" recorded bend");
                Interrupt();Paint();
                Check(!flying&&sheet==Sheet.Play&&JsonUtility.ToJson(B)==JsonUtility.ToJson(before),name+" undo button");
                for(int j=0;j<centers.Length;j++){
                    if(B.Cap(L,j)=='-')continue;
                    Check(Slot(j,0).center==centers[j]&&Column(centers[j])==j,name+" hit test");
                }
                session=new GroveSession(data,store);
                Check(!session.Recovered&&S.undo.Count==0&&S.used[0]==1&&
                    JsonUtility.ToJson(B)==JsonUtility.ToJson(before),name+" reload undo");
                Debug.Log($"UNDO_UI {name} {context}");
            }
            foreach(var stage in data.stages)for(int variant=0;variant<stage.variants.Length;variant++){
                var level=stage.variants[variant];
                var walk=Attempt(stage.n,variant,new Board(level));
                foreach(var m in paths[level.id]){
                    var before=walk.State.board;
                    before.Cap(level,0);
                    context=$"{stage.n}/{variant} move={before.moves+1}";
                    string original=JsonUtility.ToJson(before);
                    Check(walk.Move(m[0],m[1],m[2]),"path");
                    var next=walk.State.board;
                    if(walk.State.settled){
                        Check(!walk.Use(Tool.Undo,walk.State)&&walk.State.undo.Count==0,"win guard");
                        finished++;continue;
                    }
                    if(stage.n<data.cfg.props.undo.unlock){
                        Check(!walk.Use(Tool.Undo,walk.State),"level guard");locked++;continue;
                    }
                    var probe=Attempt(stage.n,variant,before);
                    Check(probe.Move(m[0],m[1],m[2]),"probe");
                    var expected=probe.State;
                    string after=JsonUtility.ToJson(next);
                    Check(probe.Use(Tool.Undo,expected),"undo");
                    Check(JsonUtility.ToJson(probe.State.board)==original,"full snapshot");
                    Check(probe.State.inventory[0]==expected.inventory[0]-1&&probe.State.coins==expected.coins&&
                        probe.State.used[0]==1&&!probe.Use(Tool.Undo,expected),"single charge");
                    Check(probe.Move(m[0],m[1],m[2])&&JsonUtility.ToJson(probe.State.board)==after,"repeat");
                    restored++;
                    void Event(string name)=>Sample(name,stage.n,variant,before,m,after);
                    if(before.t[m[0]]=="O"&&next.t[m[0]]=="")Event("out");
                    if(next.i>before.i)Event("refill");
                    if(next.done>before.done&&next.i==before.i)Event("retire");
                    if(next.done>before.done)Event("collect");
                    if(Array.IndexOf(before.t,"I")>=0&&Array.IndexOf(next.t,"I")<0)Event("ice");
                    if(Array.IndexOf(before.t,"L")>=0&&Array.IndexOf(next.t,"L")<0)Event("gate");
                    if(next.i>before.i&&Array.IndexOf(before.t,"L")>=0)Event("gateRefill");
                    if(next.i>1&&next.i>before.i)Event("repeatRefill");
                    if(next.done>before.done){
                        int Rank(Board b,int id){
                            int rank=0;
                            for(int j=0;j<b.b.Length;j++){
                                int k=b.ColumnAt(j);
                                if(k==id)return rank;
                                if(b.Cap(level,k)!='-')rank++;
                            }
                            return -1;
                        }
                        for(int j=0;j<next.b.Length;j++)
                            if(next.Cap(level,j)!='-'&&Rank(next,j)!=Rank(before,j)){
                                Event(next.i>before.i?"reorder":"leftShift");break;
                            }
                    }
                }
                Check(walk.State.settled,"not won");boards++;
            }
            foreach(string name in new[]{"out","refill","retire","collect","ice","gate","reorder","leftShift","gateRefill","repeatRefill"})
                Check(events.ContainsKey(name),name+" missing");
            // Walk the real history backwards through refills and unlocks, reloading at each step.
            int chains=0;
            foreach(int stageNo in new[]{10,12,20}){
                context="chain "+stageNo;
                var store=new SaveStore(Path.Combine(dir,"chain"+stageNo+".json"));
                var level=data.stages[stageNo-1].variants[0];
                var g=Attempt(stageNo,0,new Board(level),store);
                var history=new Stack<string>();
                int limit=data.cfg.props.undo.limit,stock=g.State.inventory[0],coins=g.State.coins;
                int steps=stageNo==12?5:4;
                for(int j=0;j<steps;j++){
                    var m=paths[level.id][j];
                    g.State.board.Cap(level,0);
                    history.Push(JsonUtility.ToJson(g.State.board));
                    Check(g.Move(m[0],m[1],m[2])&&!g.State.settled,"forward");
                }
                Check(g.State.undo.Count==limit,"history cap");
                for(int j=1;j<=limit;j++){
                    g=new GroveSession(data,store);
                    Check(!g.Recovered&&g.Use(Tool.Undo,g.State),"undo after reload");
                    Check(JsonUtility.ToJson(g.State.board)==history.Pop(),"reverse order");
                    Check(g.State.inventory[0]==Math.Max(0,stock-j)&&
                        g.State.coins==coins-Math.Max(0,j-stock)*data.cfg.props.undo.price,"bill");
                }
                g=new GroveSession(data,store);
                int balance=g.State.coins;
                Check(!g.Recovered&&g.State.undo.Count==0&&!g.Use(Tool.Undo,g.State)&&g.State.coins==balance,"extra charge");
                chains++;
            }
            Debug.Log($"UNDO_CHAINS_OK chains={chains} limit={data.cfg.props.undo.limit}");
            Debug.Log($"UNDO_OK boards={boards} restored={restored} locked={locked} finished={finished} "+string.Join(" ",events));
        }
    }
}
#endif
