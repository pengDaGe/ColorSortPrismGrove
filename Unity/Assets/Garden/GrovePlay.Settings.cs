using UnityEngine;

namespace Garden
{
    public sealed partial class GrovePlay
    {
        float settingsStart,switchStart;
        int switchIndex=-1;
        static readonly string[] SettingLabels={"Effects","Haptics","Reduce motion","Music","Privacy"};
        static readonly string[] SettingIcons={"SettingAudio","SettingHaptic","SettingMotion","SettingMusic","SettingPrivacy"};

        void ChangeSetting(int i){
            if(i==4){privacyBack=sheet;sheet=Sheet.Privacy;return;}
            switchIndex=i;switchStart=Time.unscaledTime;
            if(i==2){session.Settings(!S.reducedMotion);return;}
            if(i==3){
                musicOn=!musicOn;
                PlayerPrefs.SetInt("music",musicOn?1:0);
            }else if(i==0){
                soundOn=!soundOn;
                PlayerPrefs.SetInt("sound",soundOn?1:0);
            }else{
                hapticOn=!hapticOn;
                PlayerPrefs.SetInt("touch",hapticOn?1:0);
            }
            PlayerPrefs.Save();
            Sound(i==0?Cue.Pick:Cue.Place);
        }

        void DrawPreferences(){
            bool privacy=sheet==Sheet.Privacy;
            float age=S.reducedMotion||privacy?1:Time.unscaledTime-settingsStart;
            float y=H/2-195+32*(1-Pop(age,0));
            float alpha=Mathf.SmoothStep(0,1,age/.16f);
            Box(ui.Full,new Color(.012f,.09f,.13f,.74f*alpha));
            ui.PlayType=true;
            Color Fade(Color c){c.a*=alpha;return c;}
            void Image(string name,Rect rect)=>ui.ImageAt(name,rect,Fade(Color.white));
            bool Held(Rect r)=>pressed!=null&&pressedRect==r&&r.Contains(pointer);
            void Close()=>sheet=privacy?privacyBack:settingsBack;
            Image("SettingsFrame",R(28,y,334,416));
            Image("HomeGear",R(161,y-40,68,68));
            Image("Spark",R(136,y-16,19,19));
            Image("Spark",R(232,y-27,14,14));
            var close=R(319,y-6,44,44);
            Image("PauseClose",Held(close)?Center(close.center,40):close);
            buttons.Add((close,Close));
            Text(privacy?"Privacy":"Settings",R(54,y+32,282,46),31,Fade(Pine));
            if(privacy){
                ui.ImageAt("SettingPrivacy",R(161,y+98,68,68),Fade(Sea));
                Text("Progress is saved on this device.\nNo account is required.\nThis release contains no advertising.",R(54,y+172,282,122),16,Fade(Pine));
            }else for(int i=0;i<5;i++){
                int index=i;
                var hit=R(50,y+78+i*48,290,44);
                float cy=hit.center.y;
                Box(hit,Fade(Held(hit)?new Color32(198,235,217,255):new Color32(226,244,232,255)));
                ui.ImageAt(SettingIcons[i],R(61,cy-16,32,32),Fade(Sea));
                ui.Label(SettingLabels[i],R(103,cy-22,151,44),17,Fade(Pine),true,TextAnchor.MiddleLeft);
                if(i==4)Text("›",R(282,cy-22,40,42),32,Fade(Sea));
                else{
                    bool on=i==0?soundOn:i==1?hapticOn:i==2?S.reducedMotion:musicOn;
                    float u=i==switchIndex&&!S.reducedMotion?EaseHint(Time.unscaledTime-switchStart,0,.17f):1;
                    float pos=on?u:1-u;
                    ui.ImageAt("SwitchTrack",R(255,cy-17,74,34),Fade(Color.Lerp(new Color32(107,134,143,255),Sea,pos)));
                    if(u>.75f)Text(on?"ON":"OFF",R(on?259:286,cy-13,41,26),13,Fade(Color.white));
                    Image("SwitchKnob",R(257+38*pos,cy-15,32,32));
                }
                buttons.Add((hit,()=>ChangeSetting(index)));
            }
            var done=R(67,y+324,256,68);
            float push=Held(done)?3:0;
            Image("HomePlay",R(done.x+push,done.y+push,done.width-2*push,done.height-push));
            Text(privacy?"Back":"Done",R(67,done.y-3+push,256,68),25,Fade(Color.white));
            buttons.Add((done,Close));
            ui.PlayType=false;
        }
    }
}
