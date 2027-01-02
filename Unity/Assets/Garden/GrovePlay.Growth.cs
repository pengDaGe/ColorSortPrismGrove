using UnityEngine;

namespace Garden
{
    public sealed partial class GrovePlay
    {
        static readonly string[] Blossoms={"Bloom0","Bloom1","Bloom2","Bloom3","Bloom4","Bloom5"};
        float gardenStart;
        void LightWindow(Rect frame,int garden,int lit,float t,float alpha){
            ui.ImageAt("Vista"+garden%5,frame,new Color(1,1,1,alpha));
            float light=EaseHint(t,.56f,.31f);
            ui.Panes(frame,garden,lit,light,alpha);
            if(lit==0||S.reducedMotion||t<.56f||t>=1.5f)return;
            Vector2 target=frame.position+GardenWindow.CenterOf(lit-1)*(frame.width/300);
            float u=Mathf.Clamp01((t-.56f)/.94f);
            float glow=Mathf.Sin(Mathf.PI*Mathf.Sqrt(u));
            ui.ImageAt("Mist",Center(target,frame.width*.59f),new Color(1,.91f,.38f,.8f*glow));
            ui.ImageAt("Spark",Center(target,frame.width*.34f*glow),Color.white);
            for(int j=0;j<6;j++){
                float a=j*Mathf.PI/3+u;
                var p=target+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*u*frame.width*.47f;
                ui.ImageAt("Spark",Center(p,9*glow),j%2==0?Gold:Color.white);
            }
        }
        // Alternating shoots follow the left and right outlines of each illustration.
        static Vector2 VinePoint(Rect frame,int index,bool home){
            float side=(index&1)==0?-1:1;
            float u=index<0?0:(index/2+1)/13f;
            float arc=Mathf.Max(0,(u-.32f)/.68f)*Mathf.PI*.5f;
            float radius=home?.37f:.36f;
            float x=.5f+side*(radius*Mathf.Cos(arc)+.012f*Mathf.Sin(u*19)*(1-u));
            float y=(home?.49f:.82f)-(home?.26f:.64f)*(.4f*Mathf.Min(u/.32f,1)+.6f*Mathf.Sin(arc));
            return frame.position+Vector2.Scale(frame.size,new Vector2(x,y));
        }
        void GrowGarden(Rect frame,int garden,int lit,float time,bool home){
            if(lit<=0)return;
            float size=home?Mathf.Min(31,frame.width*.068f):23;
            for(int i=0;i<lit;i++){
                float age=home?time-i*.036f:i==lit-1?time-.43f:time+.9f;
                if(S.reducedMotion)age=3;
                if(age<=0)break;
                Vector2 end=VinePoint(frame,i,home);
                float stem=EaseHint(age,0,.23f);
                for(int branch=0;branch<(i==24?2:1);branch++){
                    var start=VinePoint(frame,i-2+branch,home);
                    var delta=(end-start)*stem;
                    float length=delta.magnitude;
                    if(length<.1f)continue;
                    float angle=Mathf.Atan2(delta.y,delta.x)*Mathf.Rad2Deg;
                    // GlassCanvas rotates around the pointer hotspot. Offset to pin the stem base.
                    float w=length+2;
                    var pivot=start+delta.normalized*(w*.105f);
                    ui.ImageAt("Panel",R(pivot.x-w*.105f,pivot.y-1.2f,w,5),new Color32(60,144,54,255),angle);
                }
            }
            for(int i=0;i<lit;i++){
                float age=home?time-i*.036f:i==lit-1?time-.43f:time+.9f;
                if(S.reducedMotion)age=3;
                if(age<=0)break;
                Vector2 pos=VinePoint(frame,i,home);
                float d=size*(i==24?1.65f:i%3==0?1.12f:.93f);
                float leaves=Pop(age,.08f);
                if(leaves>0)Art("Sprout",Center(pos,d*1.38f*leaves));
                float bloom=Pop(age,.24f);
                if(bloom<=0)continue;
                int color=i==24?5:(garden+(i%5==0?4:i%3==0?1+garden/5%4:0))%5;
                Art(Blossoms[color],Center(pos,d*bloom));
                if(i!=lit-1||age>1.35f||S.reducedMotion)continue;
                int count=i==24?16:7;
                for(int j=0;j<count;j++){
                    float u=Mathf.Clamp01((age-.33f-.04f*(j%4))/.75f);
                    float a=j*2.4f;
                    Vector2 p=pos+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*d*(.3f+u);
                    float flash=Mathf.Sin(u*Mathf.PI);
                    if(flash>0)ui.ImageAt("Spark",Center(p,flash*13),j%2==0?Gold:Color.white);
                }
            }
        }
    }
}
