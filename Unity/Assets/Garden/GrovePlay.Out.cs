using UnityEngine;

namespace Garden
{
    public sealed partial class GrovePlay
    {
        AudioClip outClip;
        bool releasingOut,outPlayed;
        const float OutStart=.11f,OutDuration=.54f;

        void DrawOutlet(int col,float growth,bool release){
            float u=release?EaseHint(Age,OutStart,.33f):0;
            Rect slot=ColumnBounds(col);
            float width=columnWidth-1;
            float x=slot.center.x;
            float extent=(slot.height+9)*growth*(1-u);
            float y=slot.y-5;
            float bottom=y+extent;
            float opacity=Mathf.SmoothStep(0,1,extent/24);
            if(opacity>0){
                var color=new Color(1,1,1,opacity);
                ui.ImageAt("OutRails",R(x-width/2,y,width,extent),color);
                float badgeWidth=Mathf.Min(64,columnWidth+1);
                float badgeHeight=badgeWidth*26/76;
                ui.ImageAt("OutBadge",R(x-badgeWidth/2,bottom-1,badgeWidth,badgeHeight),color);
                for(int side=-1;side<=1;side+=2){
                    float rail=x+side*(width*.445f);
                    for(int j=1;j<L.h;j++){
                        float size=Mathf.Min(10,width*.17f);
                        ui.ImageAt("OutStud",R(rail-size/2,y+extent*j/L.h-size*.64f,size,size*1.28f),color);
                    }
                    if(release||dragging&&selected==col){
                        float v=release?u:Mathf.Repeat(Time.unscaledTime*1.3f,1);
                        float d=15*Mathf.Sin(v*Mathf.PI);
                        ui.ImageAt("Spark",Center(new Vector2(rail,y+extent*(release?1:1-v)),d),Color.white);
                    }
                }
            }
            if(!release)return;
            for(int i=0;i<8;i++){
                float t=Mathf.Clamp01((Age-OutStart-.021f*i)/.27f);
                if(t<=0||t>=1)continue;
                float side=i%2==0?1:-1;
                var pos=new Vector2(x+side*width*(.41f+t*.29f),bottom+23*t);
                ui.ImageAt("Spark",Center(pos,13*Mathf.Sin(Mathf.PI*t)),i%3==0?Color.white:Gold);
            }
        }
    }
}
