using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Garden
{
    public static class SessionChecks
    {
        public static void Require(bool v,string reason){if(!v)throw new Exception(reason);}
        public static Dictionary<string,List<int[]>> Solutions(){
            var result=new Dictionary<string,List<int[]>>();
            foreach(string row in File.ReadLines(Path.Combine(Application.dataPath,"../../Tests/paths.tsv"))){
                var pair=row.Split('\t');
                if(pair[1]=="EXHAUSTED")continue;
                var moves=new List<int[]>();
                foreach(string step in pair[1].Split(' '))moves.Add(Array.ConvertAll(step.Split(','),int.Parse));
                result.Add(pair[0],moves);
            }
            return result;
        }
        [MenuItem("Garden/Session checks")]
        public static void Run(){
            var c=GroveSession.LoadCampaign();
            var paths=Solutions();
            var dir=Path.Combine(Application.temporaryCachePath,"GardenQA-"+Guid.NewGuid().ToString("N"));
            var file=Path.Combine(dir,"slot.json");
            var save=new SaveStore(file);
            var game=new GroveSession(c,save);
            Require(!game.Move(0,0)&&!game.Move(0,1)&&game.State.board.moves==0,"reject");
            Require(game.Move(0,3,2)&&game.State.board.b[0]=="21"&&game.State.board.b[3]=="00","opening");
            var reloaded=new GroveSession(c,save);
            Require(reloaded.State.board.b[3]=="00","reload");
            File.WriteAllText(file,"{");
            reloaded=new GroveSession(c,save);
            Require(reloaded.Recovered&&reloaded.State.board.moves==0,"backup");
            reloaded.Settings(true);
            Require(new GroveSession(c,save).State.reducedMotion,"save after recovery");
            int n=0;
            game=new GroveSession(c);
            for(int i=1;i<=game.Total;i++){
                var path=paths[game.Current.id];
                foreach(var step in path){
                    Require(game.Move(step[0],step[1],step[2]),"invalid move "+i);
                    n++;
                }
                Require(game.State.settled && !game.Restart()&&!game.Move(0,1),"result guard");
                if(i==5)Require(game.State.coins==435,"coins");
                if(i==3)Require(game.State.rank==2,"promotion");
                if(i<game.Total)Require(game.Continue(i)&&!game.Continue(i),"idempotence");
                else Require(!game.Continue(i),"last");
            }
            int expected=240+35*game.Total+20*(game.Total/5);
            Require(game.State.coins==expected,"balance");
            game=new GroveSession(c,save);
            for(int j=1;j<=12;j++){
                if(j==4){
                    Require(game.Restart()&&game.State.rank==2&&game.State.actual==1,"relief");
                    Require(game.Restart()&&game.State.rank==1&&game.State.actual==1,"demotion");
                }
                var path=paths[game.Current.id];
                if(j==12){
                    Require(game.State.actual==1,"standard 12");
                    int dest=-1;
                    foreach(var step in path){
                        Require(game.Move(step[0],step[1],step[2]),"refill");
                        if(game.State.board.i>0){dest=step[1];break;}
                    }
                    Require(dest>=0&&game.State.board.b[dest]==game.Current.q[0]&&game.State.board.i==1&&game.State.board.t[3]=="","refill content");
                    game=new GroveSession(c,save);
                    Require(game.Use(Tool.Undo,game.State)&&game.State.board.i==0&&game.State.board.done==0,"undo refill");
                    Require(game.Use(Tool.Extra,game.State)&&!game.Use(Tool.Extra,game.State),"extra cap");
                    Require(game.Restart()&&game.State.inventory[2]==0,"nonrefund");
                    Require(game.Use(Tool.Extra,game.State)&&game.State.coins==240+11*35+40-180-60,"price");
                    break;
                }
                if(j==4 || j==7 || j==10){
                    var hint=HintSearch.Find(game.Current,game.State.board);
                    var old=game.State;
                    Require(game.Use(Tool.Hint,old,hint.from,hint.to,hint.take)&&!game.Use(Tool.Hint,old,hint.from,hint.to,hint.take),"hint stale");
                }
                foreach(var step in path)Require(game.Move(step[0],step[1],step[2]),"early path");
                var coins=game.State.coins;
                game=new GroveSession(c,save);
                Require(game.State.settled&&game.State.coins==coins&&game.Continue(j),"reward resume");
            }
            var l=c.stages[0].variants[1];
            var dead=new Board(l){b=new[]{"0012","1120","2201","",""},t=new[]{"","","","L","L"}};
            Require(!dead.HasMove(l)&&!dead.Won(l),"dead");
            Require(HintSearch.Find(l,dead).from<0,"no false hint");
            Debug.Log($"SESSION_OK levels={game.Total} moves={n} coins={expected} save/reload/undo/dda/guard/dead/hints OK");
        }
    }
}
