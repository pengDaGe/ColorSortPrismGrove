using System;
using UnityEngine;

namespace Garden
{
    public sealed partial class GrovePlay
    {
        float pauseStart,pressTime;
        bool resuming;
        float PauseAge=>S.reducedMotion?1:Time.unscaledTime-pauseStart;
        void PauseGame(){
            sheet=Sheet.Pause;resuming=false;pauseStart=Time.unscaledTime;
            Sound(Cue.Turn);
        }
        void ResumeGame(){
            Sound(Cue.Turn);
            resuming=true;pauseStart=Time.unscaledTime;
            buttons.Clear();
            UpdatePause();
        }
        void UpdatePause(){
            if(sheet!=Sheet.Pause)return;
            if(resuming&&PauseAge>=.19f){
                resuming=false;sheet=Sheet.Play;dirty=true;
            }else if(resuming||pressed!=null||(!S.reducedMotion&&PauseAge<4.1f))dirty=true;
        }
        void PausePanel(){
            float t=PauseAge;
            float opacity=resuming?1-EaseHint(t,0,.19f):EaseHint(t,0,.18f);
            Box(ui.Full,new Color(.012f,.09f,.13f,.74f*opacity));
            if(opacity<=0)return;
            float k=resuming?1-.12f*(1-opacity):.83f+.17f*Pop(t,0);
            float y=H/2-148*k+23*(1-opacity);
            bool ready=!resuming&&t>=.34f;
            Rect Area(float x,float top,float w,float h)=>R(195+(x-195)*k,y+top*k,w*k,h*k);
            Color Fade(Color c){c.a*=opacity;return c;}
            void Image(string name,Rect r)=>ui.ImageAt(name,r,Fade(Color.white));
            void Label(string s,Rect r,int size,Color color)=>Text(s,r,Mathf.RoundToInt(size*k),Fade(color));
            float Push(Rect area){
                if(pressed==null||pressedRect!=area||!area.Contains(pointer))return 0;
                return S.reducedMotion?1:Mathf.SmoothStep(0,1,(Time.unscaledTime-pressTime)/.07f);
            }
            void Bind(Rect r,Action fn){if(ready)buttons.Add((r,fn));}
            Image("PausePanel",Area(28,0,334,395));
            float drift=S.reducedMotion?0:Mathf.Sin(t*3)*2*(1-Mathf.SmoothStep(0,1,t-3));
            Image("PauseBird",Area(32,-100+drift,326,141));
            for(int j=0;j<5;j++){
                float d=9+5*Mathf.Sin(Mathf.Min(t,4)*4+j*2);
                Image("Spark",Center(Area(69+j*62,-45-29*Mathf.Sin(j*.79f),0,0).center,d));
            }
            Label("Paused",Area(48,37,294,45),32,Pine);
            Label("Level "+S.stage+"    •    "+B.moves+" moves",Area(40,83,310,24),16,Muted);
            Rect play=Area(61,123,268,76);
            float push=Push(play);
            Image("HomePlay",Area(61+4*push,123+4*push,268-8*push,76-4*push));
            Image("PausePlay",Area(121,144+3*push,28,28));
            Label("Resume",Area(151,129+3*push,125,55),26,Color.white);
            Bind(play,ResumeGame);
            void Key(int i,string icon,string label,Action fn){
                float x=111.5f+i*95;
                var hit=Area(x-7,219,86,91);
                float p=Push(hit);
                Image("PauseKey",Area(x+2*p,219+4*p,72-4*p,58-4*p));
                ui.ImageAt(icon,Area(x+20,230+3*p,32,32),Fade(i==0?Color.white:Pine));
                Label(label,Area(x-9,280,90,26),15,Pine);
                Bind(hit,()=>{Sound(Cue.Turn);fn();});
            }
            Key(0,"RestartGem","Restart",RestartDirect);
            Key(1,"PauseHome","Garden",OpenGarden);
            var privacy=Area(95,334,200,44);
            Label("Privacy",privacy,15,Push(privacy)>0?Pine:Muted);
            Bind(privacy,()=>{privacyBack=sheet;sheet=Sheet.Privacy;});
            var close=Area(318,-9,44,44);
            Image("PauseClose",Area(318,-9+3*Push(close),44,44));
            Bind(close,ResumeGame);
        }
    }
}
