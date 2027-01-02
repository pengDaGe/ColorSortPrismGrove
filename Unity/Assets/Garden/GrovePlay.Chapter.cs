using UnityEngine;

namespace Garden
{
    public sealed partial class GrovePlay
    {
        bool ChapterWon=>S.settled&&S.stage%25==0;
        const float ChapterStart=.94f;
        int soundedChapter;
        void ChapterBurst(Vector2 center,float age,int seed){
            if(age<0||age>=1.18f||S.reducedMotion)return;
            int count=conserve?10:20;
            for(int i=0;i<count;i++){
                float u=Mathf.Clamp01((age-i%3*.05f)/1.05f);
                float angle=seed+i*2*Mathf.PI/count;
                float r=(55+i%4*10)*(1-(1-u)*(1-u)*(1-u));
                var p=center+new Vector2(Mathf.Cos(angle)*r,Mathf.Sin(angle)*r+59*u*u);
                Color c=i%3==0?Gold:Paper[(seed+i)%Paper.Length];
                c.a=1-u;
                ui.ImageAt("Spark",Center(p,13*(1-u)+2),c);
            }
        }
        void ChapterCelebration(int garden,float y,float t){
            float u=EaseHint(t,0,.48f);
            Color backdrop=GardenInk[garden%5]*.37f;backdrop.a=u;
            Box(ui.Full,backdrop);
            ui.ImageAt(LightLayers[garden/5],ui.Full,new Color(1,1,1,.28f*u));
            var center=new Vector2(195,y+223);
            float wave=S.reducedMotion?0:Mathf.Sin(t*5)*(1-EaseHint(t,2,1));
            ui.ImageAt("ChapterGlow",Center(center,500+wave*32),new Color(1,1,1,.62f*u));
            ChapterBurst(new Vector2(71,y+133),t-.32f,1);
            ChapterBurst(new Vector2(319,y+164),t-.54f,2);
            ChapterBurst(new Vector2(60,y+280),t-1.13f,4);
            ChapterBurst(new Vector2(330,y+277),t-1.4f,3);
            var pos=Vector2.Lerp(new Vector2(89,y+453),center,u);
            pos.x-=32*Mathf.Sin(u*Mathf.PI);
            var pane=Center(pos,Mathf.Lerp(112,210,u)+wave*3);
            LightWindow(pane,garden,25,2,1);
            if(t<.25f)return;
            float pop=Pop(t,.26f);
            var white=new Color(1,1,1,Mathf.Min(1,pop));
            ui.ImageAt("ChapterTitle",R(195-186*pop,y+46-34*pop,372*pop,68*pop),white);
            ui.ImageAt("Bloom5",Center(new Vector2(195,pane.y+6),55*pop),white);
            for(int i=0;i<12;i++){
                float growth=Pop(t,.3f+i*.022f);
                if(growth<=0)continue;
                float sign=i%2==0?-1:1;
                float angle=(i/2)*.23f;
                var p=new Vector2(195+sign*(14+99*Mathf.Sin(angle)),pane.yMax-4-44*(1-Mathf.Cos(angle)));
                Art("Sprout",Center(p,44*growth));
                Art(Blossoms[(garden+i)%5],Center(p,(i<2?34:26)*growth));
            }
            ui.PlayType=true;
            Text("CHAPTER "+(garden+1)+"   •   25 / 25",R(20,y+359,350,27),16,new Color(1,.83f,.37f,white.a));
            Text(GardenName(garden),R(10,y+388,370,44),GardenName(garden).Length>20?23:27,white);
            Text(session.Last?"All gardens complete!":"Next garden: "+GardenName(garden+1),R(10,y+452,370,36),17,white);
            if(session.Last){
                float flash=EaseHint(t,1.49f,.29f);
                if(flash>0)Box(ui.Full,new Color(1,.94f,.71f,flash));
                ui.PlayType=false;return;
            }
            float button=Pop(t,.64f);
            if(button>.05f){
                var play=R(195-142*button,y+554-40*button,284*button,80*button);
                Art("HomePlay",play);
                if(button>.6f)Text("Next chapter",R(play.x,play.y-4,play.width,play.height),Mathf.RoundToInt(24*button),Color.white);
                int stage=S.stage;
                if(t>=.98f)buttons.Add((play,()=>NextStage(stage)));
            }
            ui.PlayType=false;
        }
    }
}
