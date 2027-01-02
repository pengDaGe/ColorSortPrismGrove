using UnityEngine;
using UnityEngine.UI;

namespace Garden
{
    // One continuous, opaque stained-glass border, even at the scene swap.
    public sealed class PetalIris : MaskableGraphic
    {
        float aperture,turn;
        public void Show(float opening,float rotation){
            aperture=opening;turn=rotation;SetVerticesDirty();
        }
        protected override void OnPopulateMesh(VertexHelper mesh){
            mesh.Clear();
            const int count=160;
            Vector2 center=rectTransform.rect.center;
            float radius=center.magnitude+4;
            Color light=Color.Lerp(color,Color.white,.52f);
            Color dark=Color.Lerp(color,new Color(.01f,.05f,.17f),.65f);
            for(int j=0;j<=count;j++){
                float a=j*2*Mathf.PI/count;
                float lobe=.5f+.5f*Mathf.Cos(a*8);
                float r=radius*aperture*(1+.29f*lobe);
                Vector2 dir=new Vector2(Mathf.Cos(a+turn),Mathf.Sin(a+turn));
                void Point(float distance,Color ink)=>mesh.AddVert(center+dir*distance,ink,Vector2.zero);
                Point(r,new Color(1,.99f,.78f));
                Point(r+3,new Color(1,.67f,.15f));
                Point(r+5,light);
                Point(r+19+13*lobe,Color.Lerp(color,light,.55f*lobe));
                Point(r+radius*(.24f+.25f*lobe),Color.Lerp(color,dark,.48f*lobe));
                Point(r+radius*1.15f,dark);
                if(j==0)continue;
                for(int i=j*6-6;i<j*6-1;i++){
                    mesh.AddTriangle(i,i+6,i+1);mesh.AddTriangle(i+1,i+6,i+7);
                }
            }
        }
    }
}
