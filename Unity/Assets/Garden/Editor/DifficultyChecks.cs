using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Garden {
 public static class DifficultyChecks {
  [MenuItem("Garden/Verify dynamic difficulty")]
  public static void Run(){
   var data=GroveSession.LoadCampaign();
   var paths=SessionChecks.Solutions();
   var dir=Path.Combine(Application.temporaryCachePath,"DdaQA-"+Guid.NewGuid().ToString("N"));
   var file=Path.Combine(dir,"slot.json");
   GroveSession Load()=>new GroveSession(data,new SaveStore(file));
   var game=Load();
   void Check(bool ok,string reason){
    if(!ok)throw new Exception($"Difficulty stage {game.State.stage} rank {game.State.rank}: {reason}");
   }
   void Expect(int stage,int rank,int actual,int wins,int fails){
    var s=game.State;
    Check(s.stage==stage&&s.rank==rank&&s.actual==actual&&s.streak==wins&&s.fails==fails&&
      s.boardId==data.stages[stage-1].variants[actual].id,"wrong state or board");
   }
   void Reload(){
    // Materialize lazily derived caps before comparing serialized snapshots.
    game.State.board.Cap(game.Current,0);
    foreach(var prior in game.State.undo)prior.Cap(game.Current,0);
    string before=JsonUtility.ToJson(game.State);
    game=Load();
    Check(!game.Recovered&&before==JsonUtility.ToJson(game.State),"reload");
   }
   void Win(){
    foreach(var m in paths[game.Current.id])Check(game.Move(m[0],m[1],m[2]),"path");
    Check(game.State.settled,"settlement");
   }
   void Trace(string action){
    var s=game.State;
    Debug.Log($"DDA_TRACE {action} stage={s.stage} rank={s.rank} actual={s.actual} streak={s.streak} fails={s.fails}");
   }
   Check(data.cfg.dda.promote==3&&data.cfg.dda.demote==2,"thresholds");
   Expect(1,1,1,0,0);
   for(int n=1;n<=3;n++){
    Win();Reload();Expect(n,n==3?2:1,1,n%3,0);
    Check(game.Continue(n),"advance");
    Expect(n+1,n==3?2:1,n==3?2:1,n%3,0);Trace("clean");
   }
   Check(game.Restart(),"relief");Reload();Expect(4,2,1,0,1);Trace("retry");
   game.Settings(true);Reload();Expect(4,2,1,0,1);
   Check(game.Restart(),"demote");Reload();Expect(4,1,1,0,0);Trace("retry");
   var hint=HintSearch.Find(game.Current,game.State.board);
   Check(game.Use(Tool.Hint,game.State,hint.from,hint.to,hint.take),"hint");
   Reload();Win();Reload();Expect(4,1,1,0,0);
   int coins=game.State.coins;
   Check(game.Continue(4)&&!game.Continue(4)&&game.State.coins==coins,"duplicate result");
   Expect(5,1,1,0,0);Trace("assisted");
   Win();Check(game.Continue(5),"advance");Expect(6,1,1,1,0);
   Check(game.Restart(),"break streak");Expect(6,1,0,0,1);
   Win();Reload();Expect(6,1,0,1,0);Check(game.Continue(6),"recover");
   Expect(7,1,1,1,0);Trace("recovered");
   Win();Check(game.Continue(7),"advance");Expect(8,1,1,2,0);
   var m0=paths[game.Current.id][0];
   Check(game.Move(m0[0],m0[1],m0[2])&&game.Use(Tool.Undo,game.State),"undo");
   Reload();Win();Expect(8,1,1,0,0);Trace("undo_win");
   Directory.Delete(dir,true);

   // Seed each threshold independently; use production moves, restart and level selection.
   int boards=0,retries=0;
   foreach(var stage in data.stages)for(int rank=0;rank<3;rank++){
    var l=stage.variants[rank];
    GroveSession Seed(){
     var g=new GroveSession(data);var s=g.State;
     s.stage=stage.n;s.rank=s.actual=rank;s.boardId=l.id;s.board=new Board(l);s.streak=2;
     return g;
    }
    game=Seed();Win();
    int promoted=Math.Min(2,rank+1);
    Expect(stage.n,promoted,rank,0,0);
    if(!game.Last){
     Check(game.Continue(stage.n),"next");
     Expect(stage.n+1,promoted,promoted,0,0);
    }
    game=Seed();
    for(int n=1;n<=4;n++){
     Check(game.Restart(),"restart");
     Expect(stage.n,Math.Max(0,rank-n/2),Math.Max(0,rank-(n+1)/2),0,n%2);
     retries++;
    }
    boards++;
   }
   Debug.Log($"DDA_OK boards={boards} thresholdWins={boards} restarts={retries} reloads and assisted wins OK");
  }
 }
}
