using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Garden {
 public static class SaveChecks {
  [MenuItem("Garden/Verify save recovery")]
  public static void Run(){
   var campaign=GroveSession.LoadCampaign();
   var dir=Path.Combine(Application.temporaryCachePath,"SaveQA-"+Guid.NewGuid().ToString("N"));
   Directory.CreateDirectory(dir);
   string file=Path.Combine(dir,"slot.json");
   string Fixture(string name)=>File.ReadAllText(Path.Combine(Application.dataPath,"../../Tests/SaveFixtures",name+".json"));
   GroveSession Load()=>new GroveSession(campaign,new SaveStore(file));
   void Check(bool ok,string reason){if(!ok)throw new Exception("Save QA "+reason);}
   var old=Fixture("0f29c56-refill");
   var win=Fixture("0f29c56-win");
   var mixed=Fixture("218138b-mixed");
   var order=Fixture("6899798-order");
   File.WriteAllText(file,old);
   var g=Load();
   Check(g.State.stage==12&&g.State.board.collected=="2"&&g.State.board.i==1&&g.State.undo.Count==3,"legacy refill");
   Check(File.ReadAllText(file)==old,"non destructive read");
   Check(g.Use(Tool.Undo,g.State)&&g.State.board.i==0&&g.State.board.done==0,"legacy undo");
   g=Load();
   Check(!g.Recovered&&g.State.undo.Count==2&&g.State.inventory[0]==2,"persist migration");
   File.WriteAllText(file,win);
   g=Load();
   Check(g.State.settled&&g.State.reducedMotion&&g.State.tutorialFlags==7&&g.State.coins==275,"legacy win");
   Check(!g.Move(0,3)&&g.Continue(1)&&!g.Continue(1)&&Load().State.coins==275,"reward once");
   File.WriteAllText(file,mixed);
   g=Load();
   Check(g.State.board.b[3]=="2100"&&g.State.board.caps=="012.."&&g.State.reducedMotion,"mixed");
   File.WriteAllText(file,order);
   g=Load();
   Check(g.State.board.ColumnAt(4)==0&&g.State.board.i==1&&g.State.undo.Count==4,"column order");
   foreach(string json in new[]{old,mixed,order}){
    File.WriteAllText(file,json);g=Load();
    var path=HintSearch.Solve(g.Current,g.State.board);
    Check(path!=null,"legacy resume "+g.State.boardId);
    foreach(var m in path)Check(g.Move(m.from,m.to,m.take),"resume drag");
    g=Load();
    Check(!g.Recovered&&g.State.settled&&g.State.coins==275,"settled after restart");
   }
   Debug.Log("SAVE_LEGACY_OK fixtures=4 resumed=3");
   file=Path.Combine(dir,"interrupt.json");
   File.WriteAllText(file+".tmp",win);
   g=Load();
   Check(g.Recovered&&g.State.coins==275,"orphan temp");
   g.Settings(false);
   Check(!Load().Recovered,"promote temp");
   File.WriteAllText(file,order);
   File.WriteAllText(file+".bak",old);
   foreach(var temp in new[]{"{",mixed}){
    File.WriteAllText(file+".tmp",temp);
    g=Load();Check(!g.Recovered&&g.State.board.moves==6,"commit priority");
   }
   foreach(string broken in new[]{"{",order.Substring(0,order.Length/2),order.Replace(".1001","."),order.Replace(".1001","Z1001"),
    order.Replace("1,2,3,4,0","1,2,3,4,4"),order.Replace("011","111"),order.Replace("jade-26.1","unknown")}){
    File.WriteAllText(file,broken);g=Load();
    Check(g.Recovered&&g.State.board.moves==3,"backup priority");
   }
   g.Settings(true);
   Check(Load().State.reducedMotion&&File.ReadAllText(file+".bak")==old,"backup preserved");
   File.Delete(file);
   Check(Load().Recovered,"missing primary");
   File.WriteAllText(file,"{");File.WriteAllText(file+".bak","[");
   bool refused=false;
   try{Load();}catch(InvalidDataException){refused=true;}
   Check(refused&&File.ReadAllText(file)=="{"&&File.ReadAllText(file+".bak")=="[","keep corrupt files");
   file=Path.Combine(dir,"failed-write.json");
   g=Load();var prior=g.State;
   Directory.CreateDirectory(file+".tmp");
   try{g.Move(0,3,2);}catch(IOException){}catch(UnauthorizedAccessException){}
   Check(g.State==prior&&Load().State.board.moves==0,"failed write rollback");
   Debug.Log("SAVE_RECOVERY_OK tmp backup corruption interrupted-write reward-once");
   Directory.Delete(dir,true);
  }
 }
}
