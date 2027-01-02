using UnityEngine;

namespace Garden
{
    public sealed partial class GrovePlay
    {
        static readonly string[] HomeScenes={"HomeGarden","HomeGarden1","HomeGarden2","HomeGarden3","HomeGarden4"};
        static readonly string[] PlayScenes={"PlayGarden","PlayGarden1","PlayGarden2","PlayGarden3","PlayGarden4"};
        static readonly string[] LightLayers={"Sky0","Sky1","Sky2","Sky3","Sky4","Sky5","Sky6","Sky7"};
        static readonly Color[] GardenInk={
            new Color32(10,112,88,255),new Color32(112,59,168,255),new Color32(172,77,16,255),
            new Color32(6,113,158,255),new Color32(60,68,164,255)
        };
        static readonly float[] SkyOpacity={.08f,.47f,.32f,.4f,.34f,.54f,.57f,.69f};
        // Keep the finishing board in its original garden until Continue commits the next stage.
        int PlayingGarden=>session==null?0:(S.stage-1)/25;
        void GardenBackground(Rect area,int garden,bool home){
            int theme=garden%5,light=garden/5%8;
            var tint=light==7?new Color(.62f,.71f,1):light==6?new Color(.76f,.93f,1):
                light==5?new Color(1,.81f,.72f):Color.white;
            ui.ImageAt(home?HomeScenes[theme]:PlayScenes[theme],area,home?tint:Color.Lerp(Color.white,tint,.48f));
            ui.ImageAt(LightLayers[light],area,new Color(1,1,1,SkyOpacity[light]*(home?1:.59f)));
        }
        void GardenMotes(Rect scene,float time){
            int theme=chapter%5,light=chapter/5;
            for(int i=0;i<(conserve?9:16);i++){
                float phase=i*2.4f+time*(1.4f+i%4*.22f);
                float u=Mathf.Repeat(i*.38197f+time*(.07f+.01f*light),1);
                float x=scene.x+scene.width*(.08f+((i*37)%85)*.01f)+10*Mathf.Sin(phase);
                float y=scene.y+scene.height*(.22f+.37f*(theme==3||theme==4?1-u:u));
                float glow=.5f+.5f*Mathf.Cos(phase);
                string sprite=theme==3?"ComboRing":theme==4||i%2==0?"Spark":Blossoms[theme];
                var color=theme==4?new Color(1,1,.73f):Color.white;
                color.a=Mathf.Sin(Mathf.PI*u)*(.42f+.56f*glow);
                ui.ImageAt(sprite,Center(new Vector2(x,y),8+glow*10),color);
            }
        }
    }
}
