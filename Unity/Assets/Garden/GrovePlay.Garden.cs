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
            chapter=CurrentGarden;sheet=Sheet.Garden;CancelInput();dirty=true;
        }
        void OpenSettings(){settingsBack=sheet;sheet=Sheet.Settings;}
        void Gallery(){
            bool home=sheet==Sheet.Garden;
            int lit=Lit(chapter);
            bool complete=Completed==session.Total;
            Box(ui.Full,new Color(.04f,.20f,.18f,.14f));
            float y=(H-646)/2;
            Face(R(18,12,99,36),Pine);
            ui.ImageAt("coin",R(23,17,25,25),Gold);
            Text(S.coins.ToString(),R(48,12,66,36),17,Cream);
            Button(R(272,9,100,43),home?"Settings":"Home",home?(Action)OpenSettings:OpenGarden);
            Face(R(35,y+64,320,428),Cream);
            Text(home?"C O L O R   S O R T":"Y O U R   C O L L E C T I O N",R(44,y+80,302,21),12,Sea);
            Text(home?"Prism Grove":"Glass Gardens",R(38,y+98,314,47),34,Pine);
            var tint=Color.HSVToRGB((chapter/5)*.124f,.17f,1);
            var panel=R(66,y+147,258,258);
            ui.ImageAt("Vista"+chapter%5,panel,tint);
            for(int j=0;j<25;j++){
                int col=j%5,row=4-j/5;
                float px=76+col*48,py=y+155+row*48;
                if(row==0){px=125+col*28;py=y+179;}
                if(j>=lit){
                    Box(R(px,py,row==0?26:46,row==0?22:46),new Color(.14f,.27f,.31f,home?.22f:.56f));
                }else ui.ImageAt("Spark",R(px+(row==0?4:14),py+(row==0?2:14),18,18),Color.white);
            }
            if(!home){
                if(chapter>0)Button(R(39,y+246,45,48),"<",()=>{chapter--;Sound(Cue.Turn);});
                if(chapter<Chapters-1)Button(R(306,y+246,45,48),">",()=>{chapter++;Sound(Cue.Turn);});
            }
            Text(GardenName(chapter),R(42,y+404,306,32),22,Pine);
            Text("Chapter "+(chapter+1)+" / "+Chapters+"    •    "+lit+" / 25 panes",R(41,y+437,308,26),15,Muted);
            Box(R(78,y+469,234,7),new Color32(212,222,206,255));
            if(lit>0)Box(R(78,y+469,234*lit/25f,7),Sea);
            if(home){
                string action=complete?"All gardens complete":S.settled?"Level "+S.stage+" results":(B.moves>0?"Resume":"Play")+" level "+S.stage;
                Button(R(58,y+514,274,56),action,()=>{Sound(Cue.Turn);if(complete)sheet=Sheet.End;else ResetView();});
                Button(R(58,y+585,274,46),"Collection    "+(Completed/25)+" / "+Chapters,()=>{sheet=Sheet.Album;Sound(Cue.Turn);},true);
            }else{
                Face(R(40,y+512,310,114),Pine);
                Text(lit==25?"Garden restored":lit==0?"Waiting for light":"Growing your garden",R(45,y+519,300,31),18,Gold);
                Text("Levels "+(chapter*25+1)+" - "+Math.Min((chapter+1)*25,session.Total),R(45,y+552,300,26),16,Cream);
                Text("Each new level lights one pane.",R(45,y+581,300,31),14,Cream,false);
            }
        }
        void SettingsPanel(float y)
        {
            Text("Settings",R(45,y+18,300,45),25,Pine);
            void Option(int i,string label,Action fn){
                Button(R(54,y+68+i*61,282,48),label,fn,i<4);
            }
            Option(0,"Sounds: "+(soundOn?"On":"Off"),()=>{
                soundOn=!soundOn;PlayerPrefs.SetInt("sound",soundOn?1:0);PlayerPrefs.Save();Sound(Cue.Pick);
            });
            Option(1,"Haptics: "+(hapticOn?"On":"Off"),()=>{
                hapticOn=!hapticOn;PlayerPrefs.SetInt("touch",hapticOn?1:0);PlayerPrefs.Save();Sound(Cue.Place);
            });
            Option(2,S.reducedMotion?"Motion: reduced":"Motion: full",()=>session.Settings(!S.reducedMotion));
            Option(3,"Privacy & ads",()=>{privacyBack=sheet;sheet=Sheet.Privacy;});
            Option(4,"Done",()=>sheet=settingsBack);
        }
    }
}
