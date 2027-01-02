using System;
using UnityEngine;

namespace Garden
{
    public sealed partial class GrovePlay
    {
        static readonly string[] Themes={"Orchard","Wisteria","Marigold","Lagoon","Moonflower"};
        static readonly string[] Seasons={"Dawn","Mist","Solstice","Blush","Dew","Sunset","Aurora","Midnight"};
        int chapter;
        Sheet settingsBack,privacyBack;
        int Completed=>S.stage-(S.settled?0:1);
        int Chapters=>(session.Total+24)/25;
        int CurrentGarden=>Math.Min(Chapters-1,Completed/25);
        int Lit(int c)=>Mathf.Clamp(Completed-c*25,0,25);
        string GardenName(int c)=>Themes[c%5]+" at "+Seasons[(c/5)%8];
        void OpenGarden(){
            gardenStart=Time.unscaledTime;chapter=CurrentGarden;sheet=Sheet.Garden;CancelInput();dirty=true;
        }
        void OpenSettings(){settingsBack=sheet;sheet=Sheet.Settings;settingsStart=Time.unscaledTime;switchIndex=-1;}
        bool HomeVisible=>session!=null&&(sheet==Sheet.Garden||sheet==Sheet.Album);
        Rect HomePlay=>R(53,H*.805f,284,86);
        bool SettingsOverlay=>sheet==Sheet.Settings||sheet==Sheet.Privacy;
        bool GardenBehindSettings=>SettingsOverlay&&(sheet==Sheet.Settings||privacyBack==Sheet.Settings)&&
            (settingsBack==Sheet.Garden||settingsBack==Sheet.Album);
        static readonly Rect HomeSettings=R(324,9,50,50);
        void Gallery(){
            chapter=CurrentGarden;
            int lit=Lit(chapter);
            bool complete=Completed==session.Total;
            float time=S.reducedMotion?0:Time.unscaledTime;
            var f=ui.Full;
            float width=Mathf.Max(f.width,f.height*862/1825);
            float height=width*1825/862;
            var scene=R(f.center.x-width/2,f.y-(height-f.height)*.24f,width,height);
            GardenBackground(scene,chapter,true);
            GrowGarden(scene,chapter,lit,Time.unscaledTime-gardenStart,true);
            GardenMotes(scene,time);
            var accent=GardenInk[chapter%5];
            Art("HomeMoney",R(15,13,112,42));
            Art("coin",R(19,16,33,33));
            Text(S.coins.ToString(),R(51,13,71,39),20,Pine);
            Art("HomeGear",HomeSettings);
            buttons.Add((HomeSettings,OpenSettings));
            float logo=Mathf.Min(354,H*.44f);
            Art("GroveTitle",R(195-logo/2,H*.082f+2*Mathf.Sin(time*1.5f),logo,logo*.30f));

            float card=H*.605f;
            Art("HomePlaque",R(33,card,324,99));
            LightWindow(R(45,card+6,80,80),chapter,lit,2,1);
            Text("CHAPTER "+(chapter+1),R(134,card+7,198,19),12,accent);
            Text(GardenName(chapter),R(132,card+25,203,32),GardenName(chapter).Length>20?16:18,Pine);
            if(lit>0)Box(R(139,card+63,190*lit/25f,12),accent);
            Text(lit+" / 25 panes",R(135,card+76,198,16),12,Pine);
            var play=HomePlay;
            Art("HomePlay",play);
            string action=complete?"Celebrate":S.settled?"Results":B.moves>0?"Resume":"Play";
            Text(action,R(60,play.y+8,270,40),30,Color.white);
            Text(complete?"All levels cleared":"Level "+S.stage,R(60,play.y+44,270,25),17,Cream);
            if(complete)buttons.Add((play,()=>OpenFinale(true)));
            else{
                float shine=6*Mathf.Sin(time*2.6f);
                Art("Spark",Center(new Vector2(play.x+19,play.y+14),19+shine));
                Art("Spark",Center(new Vector2(play.xMax-17,play.y+61),18-shine));
                buttons.Add((play,()=>{Sound(Cue.Turn);EnterLevel();}));
            }
        }
    }
}
