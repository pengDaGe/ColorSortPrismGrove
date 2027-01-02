using System;
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
namespace Garden {
public static class Verify {
 static string Tests=>Path.Combine(Application.dataPath,"../../Tests");
 static int Replay(Level l,string path){
  Board b=new Board(l);
  foreach(string triple in path.Split(' ')){
   var v=Array.ConvertAll(triple.Split(','),int.Parse);
   if(v.Length!=3||v[2]<=0||b.Move(l,v[0],v[1],v[2])!=v[2])
    throw new Exception($"Invalid drag {l.id} step {b.moves+1}: {triple}");
  }
  if(!b.Won(l))throw new Exception("Not won "+l.id);
  return b.moves;
 }
 // Exact reachability for reported failures. Display order does not affect moves.
 static int Exhaust(Level l){
  var seen=new HashSet<string>();
  var todo=new Stack<Board>();todo.Push(new Board(l));
  while(todo.Count>0){
   var b=todo.Pop();
   if(b.Won(l))throw new Exception("Solver missed a win "+l.id);
   b.Cap(l,0);
   if(!seen.Add($"{Math.Min(2,b.moves)}:{b.done}:{b.i}:{b.caps}:{string.Join("/",b.t)}:{string.Join("/",b.b)}"))continue;
   for(int a=0;a<b.b.Length;a++)for(int j=0;j<b.b.Length;j++)
    for(int n=1;n<=b.b[a].Length;n++){
     if(b.Amount(l,a,j,n)==0)continue;
     var next=b.Copy();next.Move(l,a,j,n);todo.Push(next);
    }
  }
  return seen.Count;
 }
 static int Check(bool proposals){
  var data=GroveSession.LoadCampaign();
  if(data.version!="cascade/2.0"||data.cfg.props.extra.price!=180)throw new Exception("Bad baseline config");
  var swaps=new Dictionary<string,string[]>();
  if(proposals)foreach(var line in File.ReadLines(Path.Combine(Tests,"proposed-swaps.tsv"))){
   var s=line.Split('\t');swaps.Add(s[0],s);
  }
  int count=0,steps=0,failed=0,verified=0;
  var report=new List<string>{"stage\tvariant\tid\tstatus\tmoves\tstates\tproposedSwap1Based"};
  foreach(var line in File.ReadLines(Path.Combine(Tests,"paths.tsv"))){
   int stage=count/3+1,variant=count%3;
   var fields=line.Split('\t');var l=data.stages[stage-1].variants[variant];
   if(fields[0]!=l.id)throw new Exception("ID mismatch "+l.id);
   string prefix=$"{stage}\t{variant}\t{l.id}\t";
   if(fields[1]=="EXHAUSTED"){
    int states=Exhaust(l);failed++;
    string proposal="";
    if(swaps.TryGetValue(l.id,out var s)){
     int i=int.Parse(s[1]),j=int.Parse(s[2]);
     var candidate=JsonUtility.FromJson<Level>(JsonUtility.ToJson(l));
     candidate.targets[i]=l.targets[j];candidate.targets[j]=l.targets[i];
     Replay(candidate,s[3]);verified++;proposal=$"{i+1}<->{j+1}";
    }
    report.Add(prefix+$"UNSOLVABLE\t0\t{states}\t{proposal}");
   }else{
    int n=Replay(l,fields[1]);steps+=n;report.Add(prefix+$"PASS\t{n}\t\t");
   }
   count++;
  }
  if(count!=data.stages.Length*3)throw new Exception("Coverage");
  if(proposals)File.WriteAllLines(Path.Combine(Tests,"drag-audit.tsv"),report);
  Debug.Log($"AUDIT_RESULT boards={count} passed={count-failed} moves={steps} unsolvable={failed} proposalsVerified={verified}");
  if(failed==0)Debug.Log("GARDEN_OK boards="+count+" moves="+steps);
  return failed;
 }
 public static void Solvers(){
  int count=0,moves=0,mixed=0,custom=0,mid=0,refills=0;
  foreach(var stage in GroveSession.LoadCampaign().stages)foreach(var l in stage.variants){
   var board=new Board(l);
   var path=HintSearch.Solve(l,board);
   if(path==null)throw new Exception("Solver failed "+l.id);
   bool checkedRefill=false;
   foreach(var m in path){
    if(board.moves==path.Count/2||(board.i>0&&!checkedRefill)){
     var snapshot=board.Copy();
     var remaining=HintSearch.Solve(l,snapshot);
     if(remaining==null)throw new Exception("Midgame solver budget "+l.id);
     foreach(var r in remaining)
      if(snapshot.Move(l,r.from,r.to,r.take)!=r.take)throw new Exception("Midgame grip "+l.id);
     if(!snapshot.Won(l))throw new Exception("Midgame not won "+l.id);
     if(board.i>0&&!checkedRefill){checkedRefill=true;refills++;}
     mid++;
    }
    var source=board.b[m.from];
    if(source.Substring(source.Length-m.take)!=new string(source[source.Length-1],m.take))mixed++;
    if(board.Amount(l,m.from,m.to)!=m.take)custom++;
    if(board.Move(l,m.from,m.to,m.take)!=m.take)throw new Exception("Invalid hint "+l.id);
    moves++;
   }
   if(!board.Won(l))throw new Exception("Unfinished "+l.id);
   count++;
  }
  Debug.Log($"SOLVER_OK boards={count} moves={moves} mixed={mixed} nondefault={custom} midgame={mid} postRefill={refills}");
  BuildGarden.Full();
  BuildGarden.CheckCarry();
 }
 public static void Audit(){Check(true);BuildGarden.Check();}
 [MenuItem("Garden/Verify campaign")]
 public static void Run(){
  int failed=Check(false);
  if(failed>0)throw new Exception($"Unsolvable boards: {failed}");
 }
}
}
