using UnityEngine;

namespace Garden
{
    public sealed partial class GrovePlay
    {
        AudioSource gardenMusic;
        bool musicOn,musicStarted,musicPaused,backgrounded,focusLost;
        float musicFade;
        bool MusicWanted=>musicOn&&!backgrounded&&!focusLost&&(HomeVisible||GardenBehindSettings);

        void InitMusic(){
            // Respect existing muted installs until a distinct music preference is saved.
            musicOn=PlayerPrefs.GetInt("music",soundOn?1:0)!=0;
            gardenMusic=gameObject.AddComponent<AudioSource>();
            gardenMusic.playOnAwake=false;
            gardenMusic.loop=true;
            gardenMusic.spatialBlend=0;
            gardenMusic.volume=0;
            gardenMusic.clip=Resources.Load<AudioClip>("GardenLight");
        }

        void UpdateMusic(){
            if(!gardenMusic||!gardenMusic.clip)return;
            bool play=MusicWanted;
            if(play&&!musicStarted){
                gardenMusic.Play();musicStarted=true;
            }else if(play&&musicPaused){
                gardenMusic.UnPause();musicPaused=false;
            }
            float duration=play?1.1f:musicOn?.42f:.12f;
            musicFade=backgrounded||focusLost?0:Mathf.MoveTowards(musicFade,play?1:0,Time.unscaledDeltaTime/duration);
            gardenMusic.volume=.38f*Mathf.SmoothStep(0,1,musicFade);
            if(!play&&musicFade==0&&musicStarted&&!musicPaused){
                gardenMusic.Pause();musicPaused=true;
            }
        }
    }
}
