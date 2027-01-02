using UnityEngine;

namespace Garden
{
    public sealed partial class GrovePlay
    {
        int changedTool=-1,previousCount;
        float toolChangeTime;
        float ToolAge=>Time.unscaledTime-toolChangeTime;
        Rect ToolArea(int k)=>R(15+73*k,DockTop+10,68,92);
        void ToolChanged(Tool tool,int oldStock){
            changedTool=S.reducedMotion?-1:(int)tool;
            previousCount=oldStock;
            toolChangeTime=Time.unscaledTime;
            dirty=true;
        }
        void DrawToolKeys(){
            for(int k=0;k<=4;k++){
                bool restart=k==4;
                var tool=(Tool)k;
                string reason=restart?null:session.Restriction(tool);
                Rect hit=ToolArea(k);
                float x=hit.center.x;
                bool downNow=pressed!=null&&pressedRect==hit&&hit.Contains(pointer);
                float push=!downNow?0:S.reducedMotion?1:Mathf.SmoothStep(0,1,(Time.unscaledTime-pressTime)/.075f);
                bool changed=k==changedTool&&ToolAge<.52f;
                float t=changed?ToolAge:1;
                float bounce=Mathf.Sin(Mathf.PI*Mathf.Clamp01(t/.27f));
                float top=hit.y+4*push-2*bounce;
                bool muted=reason!=null&&t>.35f;
                Art(restart?"ToolRestart":muted?"ToolMuted":"ToolKey",R(x-33+push,top,66-2*push,(restart?88:80)-4*push));
                float size=(restart?48:46)-5*push+4*bounce;
                var center=new Vector2(x,top+(restart?28:21)-bounce*3);
                if(restart){
                    Art("RestartGem",Center(center,size));
                    Text("Restart",R(x-33,top+52,66,23),14,Wood);
                    buttons.Add((hit,RestartDirect));
                    continue;
                }
                ui.ImageAt(ToolIcons[k],Center(center,size),muted?new Color(.77f,.84f,.82f,.64f):Color.white);
                Text(ToolNames[k],R(x-33,top+42,66,19),14,muted?Muted:Pine);
                float flip=Mathf.Clamp01(t/.14f);
                float pulse=Mathf.Sin(Mathf.PI*Mathf.Clamp01((t-.14f)/.27f));
                bool old=changed&&t<.14f;
                int stock=old?previousCount:S.inventory[k];
                bool paid=stock==0&&(reason==null||reason.StartsWith("Need ")||changed&&t<.35f);
                string caption=old||changed&&t<.35f||reason==null?"x"+stock:reason;
                float badgeScale=1+.15f*pulse-(old?.2f*flip:0);
                float cy=top+75-3*push+(old?-6*flip:0);
                float w=(paid||caption.Length>3?62:42)*badgeScale;
                Color bg=k==shortTool?Coral:muted?new Color32(56,98,92,255):paid?Wood:DeepBlue;
                var badge=R(x-w/2,cy-11*badgeScale,w,22*badgeScale);
                Box(R(badge.x-1,badge.y-1,w+2,badge.height+2),Cream);
                Box(badge,bg);
                if(paid){
                    Art("coin",Center(new Vector2(x-17,cy),17));
                    caption=session.Price(tool).price.ToString();
                }
                Text(caption,R(x-33+(paid?8:0),cy-11,66,22),Mathf.RoundToInt((caption.Length>4?11:14)*badgeScale),Cream);
                if(changed){
                    float rise=Mathf.Clamp01(t/.52f);
                    Color ink=new Color(1,1,1,1-rise*rise);
                    string cost=previousCount>0?"-1":"-"+session.Price(tool).price;
                    var label=R(x-24,hit.y-12-rise*34,48,22);
                    Box(label,new Color(.04f,.25f,.25f,ink.a));
                    Text(cost,label,14,ink);
                    for(int i=-1;i<=1;i+=2)
                        ui.ImageAt("Spark",Center(new Vector2(x+i*(18+12*rise),top+48-40*rise),15*Mathf.Sin(rise*Mathf.PI)),Gold);
                }
                buttons.Add((hit,()=>AskTool(tool)));
            }
        }
    }
}
