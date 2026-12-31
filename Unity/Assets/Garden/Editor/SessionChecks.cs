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
            Require(game.Move(0,3)&&game.State.board.b[0]=="21"&&game.State.board.b[3]=="00","opening");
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
                    Require(game.Move(step[0],step[1]),"invalid move "+i);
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
                    for(int z=0;z<3;z++)Require(game.Move(path[z][0],path[z][1]),"refill");
                    Require(game.State.board.b[4]=="011"&&game.State.board.i==1&&game.State.board.t[3]=="","refill content");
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
                    Require(game.Use(Tool.Hint,old,hint.from,hint.to)&&!game.Use(Tool.Hint,old,hint.from,hint.to),"hint stale");
                }
                foreach(var step in path)Require(game.Move(step[0],step[1]),"early path");
                var coins=game.State.coins;
                game=new GroveSession(c,save);
                Require(game.State.settled&&game.State.coins==coins&&game.Continue(j),"reward resume");
            }
            var l=c.stages[0].variants[1];
            var dead=new Board(l){b=new[]{"0012","1120","2201","",""},t=new[]{"","","","L","L"}};
            Require(!dead.HasMove(l)&&!dead.Won(l),"dead");
            Require(HintSearch.Find(l,dead).from<0,"no false hint");
            var raw=Resources.Load<TextAsset>("AdService").text;
            var policy=AdRules.Read(raw);
            Require(AdRules.Read("{}")==null&&AdRules.Read(raw.Replace("\"dayCap\":3","\"dayCap\":8"))==null,"remote guard");
            var stage=new RunState{stage=17,settled=true};
            Require(!policy.Allow(stage,true,200000,3,5,1000),"defaults off");
            policy.enabled=policy.reward.enabled=policy.inter.enabled=true;
            Require(policy.Allow(stage,true,200000,3,5,1000)&&policy.Allow(stage,false,200000,3,5,1000),"eligible");
            Require(!policy.Allow(stage,false,200000,1,5,1000),"launch protection");
            stage.lastRewardClose=199950;
            Require(!policy.Allow(stage,false,200000,3,5,1000)&&!policy.Allow(stage,true,200000,3,5,1000),"cooldowns");
            stage.lastRewardClose=0;stage.stage=20;
            Require(!policy.Allow(stage,false,200000,3,5,1000),"peak protection");
            stage.stage=17;stage.rewardViews=5;stage.adDay=2;
            Require(!policy.Allow(stage,true,200000,3,5,1000)&&policy.Allow(stage,true,300000,3,5,1000),"daily cap");
            int credit=game.State.coins;
            game.RecordAd(true,12,200000,0);
            game.RecordAd(true,12,200000,1);
            game.RecordAd(true,12,200001,3);
            Require(game.State.coins==credit,"close alone");
            game.RecordAd(true,12,200002,2,30);
            game.RecordAd(true,12,200003,2,30);
            Require(new GroveSession(c,save).State.coins==credit+30,"reward once");
            Debug.Log("GROVE_AD_RULES_OK");
            Debug.Log($"SESSION_OK levels={game.Total} moves={n} coins={expected} save/reload/undo/dda/guard/dead/hints OK");
        }
    }
}
