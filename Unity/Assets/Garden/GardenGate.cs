using UnityEngine;
using UnityEngine.UI;

namespace Garden
{
    // One pooled mesh per gate. Both leaves rotate around their outside edges.
    public sealed class GardenGate : MaskableGraphic
    {
        public const float Duration=.64f;
        float age;
        static readonly Color Pine=new Color32(15,65,65,255), Jade=new Color32(44,145,122,255),
            Mint=new Color32(131,212,177,255), Brass=new Color32(204,126,38,255),
            Gold=new Color32(255,198,69,255), Light=new Color32(255,245,181,255);

        public void Show(float seconds){
            if(age==seconds)return;
            age=seconds;SetVerticesDirty();
        }
        protected override void OnPopulateMesh(VertexHelper mesh){
            mesh.Clear();
            var size=rectTransform.rect.size;
            float w=size.x,h=size.y;
            float opening=Mathf.SmoothStep(0,1,(age-.17f)/.47f);
            float angle=opening*Mathf.PI*.5f;
            float alpha=1-Mathf.SmoothStep(0,1,(opening-.74f)/.26f);
            void Point(Vector2 p,Color tint){
                tint.a*=alpha;
                mesh.AddVert(new Vector3(p.x,-p.y,0),tint,Vector2.zero);
            }
            void Quad(Vector2 a,Vector2 b,Vector2 c,Vector2 d,Color top,Color bottom){
                int n=mesh.currentVertCount;
                Point(a,top);Point(b,top);Point(c,bottom);Point(d,bottom);
                mesh.AddTriangle(n,n+1,n+2);mesh.AddTriangle(n,n+2,n+3);
            }
            for(int side=0;side<2;side++){
                Vector2 Project(float x,float y){
                    float depth=1+.085f*x*Mathf.Sin(angle);
                    float dx=x*w*.5f*Mathf.Cos(angle)*depth;
                    return new Vector2(side==0?dx:w-dx,h*(.5f+(y-.5f)*depth));
                }
                void Panel(float l,float t,float r,float b,Color top,Color bottom){
                    Quad(Project(l,t),Project(r,t),Project(r,b),Project(l,b),top,bottom);
                }
                Panel(0,0,1,1,Pine,Pine);
                Panel(.055f,.006f,.95f,.994f,Mint,Jade);
                Panel(.085f,.012f,.91f,.987f,Jade,Pine);
                for(int k=0;k<2;k++){
                    float y=.035f+.505f*k;
                    Panel(.19f,y,.82f,y+.425f,Pine,Mint);
                    Panel(.23f,y+.007f,.78f,y+.418f,Pine,Jade);
                    Panel(.29f,y+.016f,.73f,y+.41f,Jade,Pine);
                    float cy=y+.21f;
                    Quad(Project(.51f,cy-.044f),Project(.70f,cy),Project(.51f,cy+.044f),Project(.32f,cy),Light,Brass);
                }
                for(int k=0;k<3;k++){
                    float y=.09f+.398f*k;
                    Panel(0,y,.38f,y+.026f,Light,Brass);
                    Panel(.06f,y+.006f,.15f,y+.019f,Pine,Brass);
                }
            }
            float pop=Mathf.SmoothStep(0,1,(age-.065f)/.085f);
            float drop=Mathf.SmoothStep(0,1,(age-.15f)/.19f);
            if(drop>=1)return;
            alpha=1-drop;
            float unit=w*(1+.09f*Mathf.Sin(pop*Mathf.PI)-.28f*drop);
            Vector2 center=size*.5f+Vector2.up*(drop*drop*.68f*w);
            Vector2 P(float x,float y)=>center+new Vector2(x,y)*unit;
            // The long leg stays seated while the short leg springs clear.
            void Shackle(float thickness,Color tint){
                float top=-.17f-.145f*pop;
                Vector2 Arc(float a,float r)=>P(-Mathf.Cos(a)*r,top-Mathf.Sin(a)*r);
                for(int j=0;j<20;j++){
                    float a=j*Mathf.PI/20,b=(j+1)*Mathf.PI/20;
                    Quad(Arc(a,.175f+thickness),Arc(b,.175f+thickness),
                        Arc(b,.175f-thickness),Arc(a,.175f-thickness),tint,tint);
                }
                for(int j=-1;j<=1;j+=2){
                    float x=.175f*j,end=j<0?0:-.015f-.25f*pop;
                    Quad(P(x-thickness,top),P(x+thickness,top),P(x+thickness,end),P(x-thickness,end),tint,tint);
                }
            }
            Shackle(.068f,Pine);Shackle(.045f,Gold);Shackle(.018f,Light);
            void Rounded(float x,float y,float halfWidth,float halfHeight,float radius,Color top,Color bottom){
                int n=mesh.currentVertCount;
                Point(P(x,y),Color.Lerp(top,bottom,.5f));
                for(int j=0;j<24;j++){
                    int k=j/6;
                    float a=(k+(j%6)/5f)*Mathf.PI*.5f;
                    float dx=(k==0||k==3?1:-1)*(halfWidth-radius)+radius*Mathf.Cos(a);
                    float dy=(k<2?1:-1)*(halfHeight-radius)+radius*Mathf.Sin(a);
                    Point(P(x+dx,y+dy),Color.Lerp(top,bottom,.5f+.5f*dy/halfHeight));
                    mesh.AddTriangle(n,n+1+j,n+1+(j+1)%24);
                }
            }
            Rounded(0,.13f,.35f,.257f,.10f,Pine,Pine);
            Rounded(0,.12f,.323f,.226f,.08f,Light,Brass);
            Rounded(0,.103f,.295f,.18f,.065f,Light,Gold);
            Rounded(0,.085f,.071f,.071f,.071f,Pine,Pine);
            Quad(P(-.033f,.105f),P(.033f,.105f),P(.057f,.226f),P(-.057f,.226f),Pine,Pine);
        }
    }
}
