using UnityEngine;
using UnityEngine.UI;

namespace Garden
{
    // Coordinates follow the 300-unit Vista arch. The crown is the last pane.
    public sealed class GardenWindow : MaskableGraphic
    {
        static readonly int[] Fan={0,4,1,3,2};
        static readonly Color[] Jewels={
            new Color32(15,204,159,255),new Color32(53,169,255,255),
            new Color32(163,104,254,255),new Color32(255,101,161,255),
            new Color32(255,180,35,255)
        };
        int chapter,lit;
        float light,opacity;
        static Vector2 Arc(float sector,float radius){
            float a=sector*Mathf.PI/5;
            return new Vector2(150-136*radius*Mathf.Cos(a),142-127*radius*Mathf.Sin(a));
        }
        public static Vector2 CenterOf(int i){
            if(i>=20)return Arc(Fan[i-20]+.5f,.66f);
            return new Vector2(14+(i%5+.5f)*54.4f,287-(i/5+.5f)*36.25f);
        }
        public void Show(int garden,int count,float progress,float alpha){
            if(chapter==garden&&lit==count&&light==progress&&opacity==alpha)return;
            chapter=garden;lit=count;light=progress;opacity=alpha;SetVerticesDirty();
        }
        protected override void OnPopulateMesh(VertexHelper mesh){
            mesh.Clear();
            float scale=rectTransform.rect.width/300;
            void Vertex(Vector2 p,Color c){
                c.a*=opacity;
                mesh.AddVert(new Vector3(p.x*scale,-p.y*scale,0),c,Vector2.zero);
            }
            void Tri(Vector2 a,Vector2 b,Vector2 c,Color tint){
                int n=mesh.currentVertCount;
                Vertex(a,tint);Vertex(b,tint);Vertex(c,tint);mesh.AddTriangle(n,n+1,n+2);
            }
            for(int i=0;i<25;i++){
                float u=i>=lit?0:i==lit-1?light:1;
                var center=CenterOf(i);
                Color jewel=Jewels[(chapter+i%5+2*(i/5))%5];
                if(i==24)jewel=Jewels[4];
                jewel.a=.77f;
                Color fill=Color.Lerp(new Color(.13f,.26f,.34f,.82f),jewel,u);
                Color rim=Color.Lerp(new Color(.09f,.22f,.29f,.96f),new Color(1,.87f,.47f,1),u);
                void Facet(Vector2 a,Vector2 b,float shade){
                    Vector2 v=Vector2.Lerp(a,center,.095f),w=Vector2.Lerp(b,center,.095f);
                    Tri(a,b,w,rim);Tri(a,w,v,rim);
                    Tri(v,w,center,Color.Lerp(fill,Color.white,shade*(.2f+.8f*u)));
                }
                if(i<20){
                    var half=new Vector2(27.2f,18.125f);
                    var a=center-half;var c=center+half;
                    var b=new Vector2(c.x,a.y);var d=new Vector2(a.x,c.y);
                    Facet(a,b,.42f);Facet(b,c,.08f);Facet(c,d,0);Facet(d,a,.22f);
                }else{
                    int k=Fan[i-20];
                    Facet(Arc(k,0),Arc(k,1),.2f);
                    for(int j=0;j<10;j++)Facet(Arc(k+j*.1f,1),Arc(k+(j+1)*.1f,1),.37f);
                    Facet(Arc(k+1,1),Arc(k,0),0);
                }
            }
        }
    }
}
