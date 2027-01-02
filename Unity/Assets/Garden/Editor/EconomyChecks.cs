using System;
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Garden {
 public static class EconomyChecks {
  static void Check(bool ok,string note){
   if(!ok)throw new Exception("Economy: "+note);
  }
  [MenuItem("Garden/Verify economy")]
  public static void Run(){
   var data=GroveSession.LoadCampaign();
   var g=new GroveSession(data);
   int[] prices={45,60,180,40},stock={3,2,1,2},unlock={2,3,5,7},limits={4,3,1,3};
   Check(g.State.coins==240&&g.Total==1000,"baseline");
   for(int k=0;k<4;k++){
    var tool=(Tool)k;var p=g.Price(tool);
    Check(p.price==prices[k]&&p.stock==stock[k]&&p.limit==limits[k]&&p.unlock==unlock[k],"config");
    bool Use(RunState s)=>g.Use(tool,s,0,3,2);
    void Reject(string why){
     var s=g.State;string json=JsonUtility.ToJson(s);
     Check(!Use(s)&&s==g.State&&json==JsonUtility.ToJson(g.State),tool+" "+why);
    }
    g=new GroveSession(data);Reject("locked");
    // Isolate balance boundaries with real tool actions on eligible boards.
    void Prepare(int count,int coins){
     g=new GroveSession(data);
     int stage=unlock[k];
     while(k==3&&!Array.Exists(data.stages[stage-1].variants[1].b,s=>s.IndexOfAny("abcdefgh".ToCharArray())>=0))stage++;
     var s=g.State;s.stage=stage;s.boardId=g.Current.id;s.board=new Board(g.Current);
     s.inventory[k]=count;s.coins=coins;
     if(k==0){
      var m=HintSearch.Find(g.Current,s.board);
      Check(g.Move(m.from,m.to,m.take),"prepare undo");
     }
    }
    Prepare(1,0);var prev=g.State;
    Check(Use(prev)&&g.State.inventory[k]==0&&g.State.coins==0&&g.State.assisted,"stock "+tool);
    Check(!Use(prev),"stale");
    Check(g.Restart()&&g.State.inventory[k]==0&&g.State.used[k]==0,"no refill");
    Prepare(0,p.price-1);Check(g.Restriction(tool)=="Need "+p.price,"short");Reject("short");
    Prepare(0,p.price);Check(Use(g.State)&&g.State.coins==0&&g.State.used[k]==1,"exact price "+tool);
    Check(g.Restart()&&g.State.coins==0,"no refund");
    Prepare(0,500);g.State.used[k]=limits[k];Reject("limit");
   }
   g=new GroveSession(data);g.State.stage=7;g.State.inventory=new int[4];
   var invalid=g.State;
   Check(!g.Use(Tool.Hint,invalid,0,0,1)&&!g.Use(Tool.Undo,invalid)&&g.State==invalid&&g.State.coins==240,"invalid free");
   Debug.Log("ECON_TOOLS_OK stock exact short stale limits restart");
   var rows=new List<string>{"model,scenario,stage,opening,free,paid,unavailable,insufficient,spent,reward,closing"};
   int[][] schedules={new[]{0,0,0,0},new[]{8,6,15,10},new[]{3,2,4,5}};
   foreach(bool real in new[]{false,true})for(int mode=0;mode<(real?5:3);mode++){
    var random=new System.Random(2701);
    g=new GroveSession(data);
    int cash=240,spent=0,miss=0,first=0,skip=0,awards=0;
    var remaining=(int[])stock.Clone();
    for(int n=1;n<=1000;n++){
     int opening=cash;
     string free="",paid="",lack="",na="";
     for(int k=0;k<4;k++){
      int interval=schedules[mode>=3?mode-2:mode][k];
      if(interval==0||n<unlock[k]||(mode>=3?random.Next(interval)!=0:(n-unlock[k])%interval!=0))continue;
      var tool=(Tool)k;
      if(real&&k==0){
       var m=HintSearch.Find(g.Current,g.State.board);
       Check(g.Move(m.from,m.to,m.take),"undo setup");
      }
      if(real&&g.Restriction(tool)=="No mist"){na+=tool+" ";skip++;continue;}
      if(remaining[k]==0&&cash<prices[k]){
       if(real)Check(g.Restriction(tool)=="Need "+prices[k]&&!g.Use(tool,g.State),"insufficient");
       if(first==0)first=n;
       lack+=tool+" ";miss++;continue;
      }
      if(real){
       var m=k==1?HintSearch.Find(g.Current,g.State.board):(-1,-1,0);
       Check(g.Use(tool,g.State,m.Item1,m.Item2,m.Item3),"use "+tool+" "+n);
      }
      if(remaining[k]>0){remaining[k]--;free+=tool+" ";}
      else{cash-=prices[k];spent+=prices[k];paid+=tool+" ";}
      if(real)Check(g.State.coins==cash&&g.State.inventory[k]==remaining[k],"debit");
     }
     int reward=n%5==0?55:35;
     if(real){
      var path=HintSearch.Solve(g.Current,g.State.board);
      Check(path!=null,"route "+n);
      foreach(var m in path){
       Check(g.State.coins==cash&&g.Move(m.from,m.to,m.take),"move "+n);
      }
      Check(g.State.settled&&g.State.reward==reward&&g.State.coins==cash+reward,"reward "+n);
      var last=path[path.Count-1];
      Check(!g.Move(last.from,last.to,last.take)&&!g.Restart()&&!g.Use(Tool.Undo,g.State),"settled guard");
      Check(g.Continue(n)==(n<1000)&&!g.Continue(n)&&g.State.coins==cash+reward,"double claim");
     }
     rows.Add($"{(real?"unity":"plan")},{mode},{n},{opening},{free},{paid},{na},{lack},{opening-cash},{reward},{cash+reward}");
     cash+=reward;awards+=reward;
    }
    Check(awards==39000&&cash==240+awards-spent,"total");
    Debug.Log($"ECON_RUN real={real} mode={mode} income={awards} spent={spent} closing={cash} short={miss} first={first} unavailable={skip}");
   }
   File.WriteAllLines(Path.Combine(Application.dataPath,"../../Tests/economy.csv"),rows);
   SaveChecks.Run();
  }
 }
}
