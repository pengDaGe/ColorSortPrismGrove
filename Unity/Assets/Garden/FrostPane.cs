using UnityEngine;
using UnityEngine.UI;

namespace Garden
{
    // The same facets form the intact slab and its fragments. Local Y points down.
    public sealed class FrostPane : MaskableGraphic
    {
        float age;
        int rows;
        public void Show(int capacity,float elapsed){
            if(rows==capacity&&age==elapsed)return;
            rows=capacity;age=elapsed;SetVerticesDirty();
        }

        static float Noise(int i)=>Mathf.Repeat(Mathf.Sin(i*37.17f+7)*4217,1);
        Vector2 Node(int x,int y){
            var size=rectTransform.rect.size;
            float px=x==1?.27f+.46f*Noise(y):x*.5f;
            float py=y==0||y==rows?y:y+.66f*(Noise(91+y*3+x)-.5f);
            return new Vector2(px*size.x,py*size.y/rows);
        }

        protected override void OnPopulateMesh(VertexHelper mesh){
            mesh.Clear();
            for(int y=0;y<rows;y++)for(int x=0;x<2;x++){
                Vector2 a=Node(x,y),b=Node(x+1,y),c=Node(x+1,y+1),d=Node(x,y+1);
                int id=y*4+x*2;
                if((x+y)%2==0){
                    Facet(mesh,a,b,c,id);Facet(mesh,a,c,d,id+1);
                }else{
                    Facet(mesh,a,b,d,id);Facet(mesh,b,c,d,id+1);
                }
            }
        }

        static void Vertex(VertexHelper mesh,Vector2 p,Color tint){
            mesh.AddVert(new Vector3(p.x,-p.y,0),tint,Vector2.zero);
        }
        static void Rim(VertexHelper mesh,Vector2 a,Vector2 b,Vector2 center,float inset,Color tint){
            int n=mesh.currentVertCount;
            Vertex(mesh,a,tint);Vertex(mesh,b,tint);
            tint.a*=.1f;
            Vertex(mesh,Vector2.Lerp(b,center,inset),tint);
            Vertex(mesh,Vector2.Lerp(a,center,inset),tint);
            mesh.AddTriangle(n,n+1,n+2);mesh.AddTriangle(n,n+2,n+3);
        }
        void Facet(VertexHelper mesh,Vector2 a,Vector2 b,Vector2 c,int id){
            Vector2 mid=(a+b+c)/3;
            var size=rectTransform.rect.size;
            float seed=Noise(id+32),dir=mid.x<size.x*.5f?-1:1;
            float local=age-.20f*Mathf.Abs(mid.y/size.y-.5f);
            float crack=Mathf.SmoothStep(0,1,local/.075f);
            float u=Mathf.Clamp01((local-.085f)/(.34f+.12f*seed));
            float fade=1-Mathf.SmoothStep(0,1,(u-.26f)/.74f);
            if(fade<=0)return;
            float angle=dir*(.5f+2*seed)*u;
            float scale=1-.55f*u*u;
            float co=Mathf.Cos(angle)*scale,si=Mathf.Sin(angle)*scale;
            Vector2 offset=new Vector2(dir*size.x*(.48f+seed)*u,105*u*u-(18+Noise(id+58)*64)*u);
            Vector2 TransformPoint(Vector2 p){
                Vector2 v=p-mid;
                return mid+offset+new Vector2(v.x*co-v.y*si,v.x*si+v.y*co);
            }
            Vector2 p=TransformPoint(a),q=TransformPoint(b),r=TransformPoint(c);
            Color ice=Color.Lerp(new Color(.22f,.66f,.92f,.87f),new Color(.77f,.98f,1,.89f),seed);
            ice=Color.Lerp(ice,Color.white,.42f*crack*(1-u));
            ice.a*=fade;
            int n=mesh.currentVertCount;
            Vertex(mesh,p,ice);Vertex(mesh,q,Color.Lerp(ice,new Color(.94f,1,1,ice.a),.52f));
            Vertex(mesh,r,ice);mesh.AddTriangle(n,n+1,n+2);
            void Edge(Vector2 v,Vector2 w,Vector2 start,Vector2 end){
                bool outer=(v.x==w.x&&(v.x==0||v.x==size.x))||(v.y==w.y&&(v.y==0||v.y==size.y));
                float alpha=outer?.96f:.15f+.85f*crack;
                Rim(mesh,start,end,mid+offset,outer?.33f:.11f+.12f*crack,
                    new Color(.94f,1,1,alpha*fade));
            }
            Edge(a,b,p,q);Edge(b,c,q,r);Edge(c,a,r,p);
        }
    }
}
