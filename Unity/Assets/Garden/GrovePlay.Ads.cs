using System;
using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;

namespace Garden
{
    [Serializable] public sealed class AdRules
    {
        [Serializable] public sealed class Slot{
            public bool enabled;
            public int minStage,dayCap,cooldown,bonusCoins,timeout,minWins,afterReward;
        }
        public string url;
        public int schema,revision,ttlHours;
        public bool enabled;
        public Slot reward,inter;
        public static AdRules Read(string json){
            if(string.IsNullOrEmpty(json)||json.Length>8192)return null;
            try{
                var r=JsonUtility.FromJson<AdRules>(json);
                if(r==null||r.schema!=1||r.revision<1||r.ttlHours<1||r.ttlHours>24)return null;
                var a=r.reward;var b=r.inter;
                if(a==null||b==null||a.minStage<8||a.cooldown<90||a.dayCap<0||a.dayCap>5||
                    a.timeout<1||a.timeout>10||a.bonusCoins<0||a.bonusCoins>50||b.minStage<16||
                    b.minWins<3||b.dayCap<0||b.dayCap>3||b.cooldown<180||b.afterReward<300)return null;
                return r;
            }catch(ArgumentException){return null;}
        }
        public bool Allow(RunState s,bool video,long now,int winsThisLaunch,int period,int last){
            if(!enabled||!s.settled||now<s.lastRewardClose||now<s.lastInterClose||now/86400<s.adDay)return false;
            var a=video?reward:inter;
            int views=now/86400==s.adDay?(video?s.rewardViews:s.interViews):0;
            if(!a.enabled||s.stage<a.minStage||views>=a.dayCap||s.attemptedStage==s.stage)return false;
            if(video)return a.bonusCoins>0 && s.paidStage<s.stage && now-s.lastRewardClose>=a.cooldown;
            return winsThisLaunch>1&&s.stage<last&&s.stage%25!=0&&s.stage%period!=0&&
                s.stage-s.lastInterStage>=a.minWins&&now-s.lastInterClose>=a.cooldown&&now-s.lastRewardClose>=a.afterReward;
        }
    }
    public sealed partial class GrovePlay
    {
        const string Cache="grove-ads-cache",Stamp="grove-ads-at",OptIn="grove-test-consent";
        AdRules ads;
        long expires;
        int winCount,serial,showToken,showStage,showBonus;
        bool adShowing,online,preparing,videoShowing,optedIn;
        float prepareStart;
        string adMessage;
        static long Now=>DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        sealed class AdLoad {public int ticket;public bool ready,pending;public float started,retry;}
        readonly AdLoad video=new AdLoad(),full=new AdLoad();
#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void PGEnable(int on);
        [DllImport("__Internal")] static extern void PGLoad(int reward,int ticket);
        [DllImport("__Internal")] static extern int PGShow(int reward,int ticket);
        [DllImport("__Internal")] static extern int PGEvent();
        [DllImport("__Internal")] static extern void PGConsent();
        [DllImport("__Internal")] static extern int PGNeedsConsent();
#else
        static void PGEnable(int on){}
        static void PGLoad(int reward,int ticket){}
        static int PGShow(int reward,int ticket)=>0;
        static int PGEvent()=>0;
        static void PGConsent(){}
        static int PGNeedsConsent()=>0;
#endif
        void InitAds(){
            if(session==null)return;
            ads=AdRules.Read(Resources.Load<TextAsset>("AdService").text);
            if(ads==null)return;
            optedIn=PlayerPrefs.GetInt(OptIn)==1;
            if(Uri.TryCreate(ads.url,UriKind.Absolute,out var uri)&&uri.Scheme=="https"){
                var cached=AdRules.Read(PlayerPrefs.GetString(Cache));
                if(cached!=null&&cached.revision>=ads.revision&&long.TryParse(PlayerPrefs.GetString(Stamp),out long ts)&&
                    Now>=ts&&Now-ts<cached.ttlHours*3600){ads=cached;expires=ts+ads.ttlHours*3600;}
                StartCoroutine(Fetch(uri.AbsoluteUri));
            }
#if GROVE_QA
            else {ads.enabled=ads.reward.enabled=ads.inter.enabled=true;}
#endif
            if(optedIn&&ads.enabled)EnableAds(true);
        }
        IEnumerator Fetch(string endpoint){
            using(var req=UnityWebRequest.Get(endpoint)){
                req.timeout=3;req.redirectLimit=0;
                yield return req.SendWebRequest();
                if(req.result!=UnityWebRequest.Result.Success||req.responseCode!=200||req.downloadedBytes>8192)yield break;
                string body=req.downloadHandler.text;
                var r=AdRules.Read(body);
                if(r==null||r.revision<ads.revision)yield break;
                PlayerPrefs.SetString(Cache,body);PlayerPrefs.SetString(Stamp,Now.ToString());PlayerPrefs.Save();
                expires=Now+r.ttlHours*3600;
                if(!r.enabled){ads=r;EnableAds(false);}
                else if(S.board.moves==0&&!S.settled){ads=r;if(optedIn&&!online)EnableAds(true);}
                else pendingConfig=r;
                dirty=true;
            }
        }
        AdRules pendingConfig;
        void OnWin(){winCount++;adMessage=null;}
        void NextStage(int stage){
            if(session.Last){chapter=CurrentGarden;sheet=Sheet.End;return;}
            if(!Present(false))Advance(stage);
        }
        void Advance(int stage){
            if(!session.Continue(stage))return;
            if(pendingConfig!=null){ads=pendingConfig;pendingConfig=null;if(optedIn&&!online)EnableAds(true);}
            ResetView();
        }
        void EnableAds(bool enable){
            online=false;preparing=enable;prepareStart=Time.realtimeSinceStartup;
            foreach(var slot in new[]{video,full}){slot.ready=slot.pending=false;slot.ticket=0;slot.retry=0;}
            PGEnable(enable?1:0);dirty=true;
        }
        bool Ready(bool reward){
            var load=reward?video:full;
            return !adShowing&&online&&optedIn&&load.ready&&ads.Allow(S,reward,Now,winCount,session.Rules.rhythm.period,session.Total);
        }
        void LoadAd(AdLoad load,bool rewarded,float t){
            var slot=rewarded?ads.reward:ads.inter;
            if(!slot.enabled)return;
#if !GROVE_QA
            if(S.stage<slot.minStage-1)return;
#endif
            if(load.ready&&t-load.started>=3300){load.ready=false;dirty=true;}
            if(load.pending&&t-load.started>=ads.reward.timeout){load.pending=false;load.retry=t+60;load.ticket=0;}
            if(!load.pending&&!load.ready&&t>=load.retry){
                load.started=t;load.pending=true;load.ticket=++serial;
                PGLoad(rewarded?1:0,load.ticket);
            }
        }
        bool Present(bool reward){
            if(!Ready(reward))return false;
            var slot=reward?video:full;
            showStage=S.stage;showBonus=ads.reward.bonusCoins;showToken=++serial;
            if(reward)session.RecordAd(true,showStage,Now,0);
            slot.ready=false;videoShowing=reward;
            adShowing=PGShow(reward?1:0,showToken)==1;
            if(!adShowing){adMessage="Unavailable. You can continue.";dirty=true;}
            return adShowing;
        }
        void UpdateAds(){
            if(ads==null||session==null)return;
            float t=Time.realtimeSinceStartup;
            if(expires>0&&Now>=expires){expires=0;ads.enabled=false;pendingConfig=null;EnableAds(false);}
            if(preparing&&t-prepareStart>25){preparing=false;dirty=true;}
            if(!optedIn&&!adShowing&&!preparing)return;
            for(int e=PGEvent();e!=0;e=PGEvent()){
                int code=e%10,token=e/10;dirty=true;
                if(e==5){preparing=false;online=true;continue;}
                if(e==6){EnableAds(false);optedIn=false;PlayerPrefs.SetInt(OptIn,0);continue;}
                if(code==7||code==8){
                    var slot=token==video.ticket?video:token==full.ticket?full:null;
                    if(slot!=null&&slot.pending){slot.pending=false;slot.ready=code==7;slot.retry=t+60;}
                    continue;
                }
                if(token!=showToken)continue;
                if(showStage==0){
                    if(code==3||code==4)adShowing=false;
                    continue;
                }
                Try(()=>{
                    if(code==1||code==2||code==3)session.RecordAd(videoShowing,showStage,Now,code,showBonus);
                    if(code==2&&videoShowing)adMessage="Reward received";
                    if((code==3||code==4)&&adShowing){
                        adShowing=false;if(!videoShowing)Advance(showStage);
                    }
                });
            }
            if(online&&ads.enabled&&optedIn&&!adShowing){
                LoadAd(video,true,t);LoadAd(full,false,t);
            }
        }
        void RewardButton(float y){
            if(Ready(true)){
                Button(R(54,y+259,282,45),"Watch test ad   +"+ads.reward.bonusCoins+" coins",()=>Present(true),true);
            }else if(S.paidStage==S.stage || adMessage!=null){
                Box(R(54,y+259,282,45),Cream);
                Text(S.paidStage==S.stage?"Bonus received":adMessage,R(54,y+259,282,45),14,Pine);
            }
        }
        void PrivacyPanel(float y){
            Text("Privacy & ads",R(43,y+24,304,42),24,Pine);
            Text("Offline saves. No account required.\nOptional test ads use Google services.\nDeclining will not affect play.",R(44,y+70,302,76),15,Muted,false);
            if(Application.platform==RuntimePlatform.IPhonePlayer&&ads!=null&&ads.enabled){
                Button(R(54,y+156,282,45),optedIn?"Disable test ads":"Allow test ads",()=>{
                    optedIn=!optedIn; PlayerPrefs.SetInt(OptIn,optedIn?1:0);PlayerPrefs.Save();EnableAds(optedIn);
                });
                Text(preparing?"Checking consent...":online?"Test mode ready":"Test ads inactive",R(50,y+202,290,34),14,Muted);
                if(PGNeedsConsent()!=0)Button(R(54,y+239,282,36),"Manage consent",PGConsent,true);
#if GROVE_QA
                if(online&&optedIn&&video.ready)
                    Button(R(54,y+278,282,42),"Preview test ad (no coins)",()=>{
                        showStage=0;showToken=++serial;video.ready=false;
                        adShowing=PGShow(1,showToken)==1;
                    },true);
#endif
            }else Text("Ads are off.",R(50,y+160,290,40),16,Pine);
            Button(R(54,y+329,282,45),"Back",()=>sheet=privacyBack);
        }
    }
}
