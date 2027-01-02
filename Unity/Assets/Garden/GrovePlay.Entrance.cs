using UnityEngine;

namespace Garden
{
    public sealed partial class GrovePlay
    {
        const float EntranceDuration=1.04f;
        bool ChallengeLevel=>S.stage%session.Rules.rhythm.period==0;
        float ChallengeDelay=>ChallengeLevel?.92f:0;
        bool challengePlayed;
        bool entering;
        float entranceStart;

        void EnterLevel(){
            ResetView();
            if(sheet!=Sheet.Play||S.reducedMotion||B.moves!=0||S.assisted)return;
            challengePlayed=false;entranceStart=Time.unscaledTime;
            entering=dirty=true;
        }

        // Keep the layout and hit targets fixed. Only animate the rendered sprites.
        float ColumnTime(int col,int visible)=>Time.unscaledTime-entranceStart-ChallengeDelay
            -.14f*VisibleBefore(col)/Mathf.Max(1,visible-1);

        static Rect ArrivingTile(Rect slot,float time,int row){
            float u=Mathf.Clamp01((time-row*.024f)/.29f);
            float travel=1-Mathf.Pow(1-u,3);
            float settle=Mathf.Sin(Mathf.PI*u)*Mathf.Sin(Mathf.PI*u);
            var p=slot.center+Vector2.up*slot.width*(.72f*(1-travel)-.07f*settle);
            return Center(p,slot.width*(.72f+.28f*travel+.075f*settle));
        }

        void DrawColumnHead(Rect cap,char target,bool hover,float time){
            float rise=entering?Pop(time,.54f):1;
            if(rise<.01f)return;
            float alpha=entering?Mathf.SmoothStep(0,1,(time-.54f)/.11f):1;
            Vector2 p=cap.center+Vector2.up*(rise-1)*16;
            float size=.78f+.22f*rise;
            Color fill=hover?Gold:Color.white;fill.a=alpha;
            ui.ImageAt("PlayCap",R(p.x-(cap.width+2)*size/2,p.y-16*size,(cap.width+2)*size,34*size),fill);
            if(target!='.')ui.ImageAt(Tile(target),Center(p,Mathf.Min(26,cap.width)*size),new Color(1,1,1,alpha));
            else{
                Box(Center(p,Mathf.Min(26,cap.width)*size),new Color(.71f,.824f,.78f,alpha));
                Box(Center(p,Mathf.Min(20,cap.width-5)*size),new Color(.91f,.957f,.922f,alpha));
            }
            if(entering){
                float flash=Mathf.Clamp01((time-.62f)/.25f);
                float d=14*Mathf.Sin(flash*Mathf.PI);
                if(d>0)Art("Spark",Center(p+new Vector2(-10,-8-flash*6),d));
            }
        }
    }
}
