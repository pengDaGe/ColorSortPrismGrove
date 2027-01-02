using UnityEngine;

namespace Garden
{
    public sealed partial class GrovePlay
    {
        const float CoveredAt=.40f,OpenAt=.53f,TransitionEnd=.97f;
        bool transitioning,stageSwitched;
        float transitionStart;
        int departingStage;

        void NextStage(int stage){
            if(transitioning||sheet!=Sheet.Win||!S.settled||stage!=S.stage)return;
            if(session.Last){OpenFinale(true);return;}
            departingStage=stage;
            stageSwitched=false;
            transitionStart=Time.unscaledTime;
            transitioning=dirty=true;
            buttons.Clear();
            Sound(Cue.Turn);
            if(S.reducedMotion)FinishTransition();
        }
        void SwitchStage(){
            if(stageSwitched)return;
            stageSwitched=true;
            if(!session.Continue(departingStage)){transitioning=false;return;}
            EnterLevel();
        }
        void FinishTransition(){
            transitioning=false;dirty=true;
            SwitchStage();
        }
        void UpdateTransition(){
            float t=Time.unscaledTime-transitionStart;
            dirty=true;
            try{
                if(t>=CoveredAt)SwitchStage();
                if(t>=TransitionEnd)transitioning=false;
                if(stageSwitched&&entering)entranceStart=transitionStart+(ChallengeLevel?CoveredAt:.73f);
            }catch(System.Exception e){transitioning=false;Error(e);}
        }
        void DrawTransition(){
            buttons.Clear();
            float t=Time.unscaledTime-transitionStart;
            int next=departingStage+1,garden=departingStage/25;
            float aperture=1-EaseHint(t,0,CoveredAt)+EaseHint(t,OpenAt,TransitionEnd-OpenAt);
            ui.Iris(aperture,t*.52f,GardenInk[garden%5]);
            float alpha=EaseHint(t,.17f,.21f)*(1-EaseHint(t,.53f,.22f));
            if(alpha<=0)return;
            var center=ui.Full.center;
            ui.ImageAt("ChapterGlow",Center(center,395*alpha),new Color(1,1,1,.52f*alpha));
            if(next%session.Rules.rhythm.period==0)return;
            float scale=.67f+.33f*alpha;
            Vector2 flower=center-Vector2.up*21;
            ui.ImageAt(Blossoms[garden%5],Center(flower,76*scale),new Color(1,1,1,alpha));
            for(int i=0;i<8;i++){
                float a=i*Mathf.PI/4+t;
                var p=flower+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*(39+30*t);
                ui.ImageAt("Spark",Center(p,13*alpha),Gold);
            }
            ui.PlayType=true;
            Text("Level "+next,R(20,center.y+24,350,45),32,new Color(1,1,1,alpha));
            ui.PlayType=false;
        }
    }
}
