using UnityEngine;

namespace Garden
{
    public sealed partial class GrovePlay
    {
        float hintStart;
        int hintTake;
        const float HintCycle=2.9f;
        bool HintVisible=>hintTarget>=0&&selected>=0&&sheet==Sheet.Play&&!dragging&&!flying;
        float HintTime=>S.reducedMotion?.55f:Mathf.Repeat(Time.unscaledTime-hintStart,HintCycle);
        void ShowHint(int from,int to,int take){
            hintTake=take;
            selected=from;hintTarget=to;hintStart=Time.unscaledTime;
            message=S.reducedMotion?"Drag the gold pieces to the green stack.":"Follow the hand to the green stack.";
            dirty=true;
        }
        void HintDestination(int col){
            Rect r=ColumnBounds(col);
            r.xMin-=3;r.xMax+=3;r.yMin-=5;r.yMax+=5;
            float glow=.5f-.5f*Mathf.Cos(HintTime*2*Mathf.PI/HintCycle);
            Box(r,new Color(.94f,1,.8f,.94f));
            r.xMin+=1.5f;r.xMax-=1.5f;r.yMin+=1.5f;r.yMax-=1.5f;
            Box(r,new Color(.35f,.94f,.54f,.56f+.24f*glow));
        }
        static float EaseHint(float t,float start,float duration){
            float u=Mathf.Clamp01((t-start)/duration);
            return u*u*u*(10+u*(-15+6*u));
        }
        Vector2 HintPoint(int index,int count,float time){
            Vector2 start=Slot(selected,B.b[selected].Length-count+index).center;
            Vector2 end=Slot(hintTarget,B.b[hintTarget].Length+index).center;
            float delay=.11f*index/Mathf.Max(1,count-1);
            float u=EaseHint(time,.68f+delay,1.02f);
            Vector2 p=Vector2.Lerp(start,end,u);
            p.y-=Mathf.Sin(Mathf.PI*u)*Mathf.Min(26,tileHeight*.47f);
            return p;
        }
        void DrawHint(){
            int count=HeldCount();
            if(count==0)return;
            float t=HintTime;
            float handAlpha=EaseHint(t,0,.3f)*(1-EaseHint(t,1.86f,.29f));
            float ghost=EaseHint(t,.5f,.19f)*(1-EaseHint(t,2.24f,.39f));
            float lift=EaseHint(t,.56f,.31f)*(1-EaseHint(t,1.49f,.31f));
            var grip=Slot(selected,B.b[selected].Length-count);
            float side=grip.width*(1+.065f*lift);
            for(int j=count-1;j>=0;j--){
                Vector2 p=HintPoint(j,count,t);
                string art=Tile(B.b[selected][B.b[selected].Length-count+j]);
                Box(Center(p,side+4),new Color(1,.88f,.45f,ghost));
                ui.ImageAt(art,Center(p,side),new Color(1,1,1,ghost));
            }
            float press=EaseHint(t,.32f,.2f)*(1-EaseHint(t,.54f,.25f));
            float size=Mathf.Clamp(grip.width*1.45f,46,78)*(1-.13f*press);
            Vector2 tip=HintPoint(0,count,t);
            // Turn around the fingertip near the right edge without flipping the hand.
            float edge=Mathf.SmoothStep(0,1,(tip.x+size*1.42f-ui.Full.xMax)/size);
            float approach=S.reducedMotion?0:1-EaseHint(t,0,.43f)+EaseHint(t,1.82f,.35f);
            tip+=new Vector2(19-34*edge,12)*approach;
            Rect hand=R(tip.x-size*.105f,tip.y-size*.24f,size,size);

            ui.ImageAt("HintHand",hand,new Color(1,1,1,handAlpha),70*edge);
        }
    }
}
