#if GROVE_QA
using System;
using System.IO;
using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine;
namespace Garden
{
    public sealed partial class GrovePlay
    {
        bool benchmarking;
        [DllImport("__Internal")] static extern int PGRunBenchmark();
        IEnumerator Benchmark(){
            if(PGRunBenchmark()==0 || session==null || LowCost(PGPowerState()))yield break;
            benchmarking=true;
            var original=session;
            string path=Path.Combine(Application.persistentDataPath,"grove-perf.txt");
            bool originalSound=soundOn,originalHaptic=hapticOn;
            soundOn=hapticOn=false;
            try{
                var power=PGPowerState();
                File.WriteAllText(path,$"GROVE_PERF {SystemInfo.deviceModel} {Screen.width}x{Screen.height} safe={Screen.safeArea} {Application.unityVersion} target={Application.targetFrameRate} lowPower={power>=10} thermal={power%10} refresh={Screen.currentResolution.refreshRateRatio.value:F0}\n");
                for(int phase=0;phase<3;phase++){
                    if(phase==1){
                        session=new GroveSession(GroveSession.LoadCampaign());
                        ResetView();Paint();Press(Slot(0,0).center);
                    }
                    if(phase==2){
                        CancelInput();ResetView();
                        // Synthetic near-complete stack, entirely isolated from the live save.
                        S.board.b=new[]{"00","00","1212","2121",""};
                        S.board.t=new[]{"","","","",""};
                        S.board.caps="102..";
                        Press(Slot(0,0).center);Drag(Slot(1,0).center);Release(Slot(1,0).center);
                    }
                    var samples=new float[240];double elapsed=0;
                    int moves=0;
                    for(int j=-45;j<samples.Length;j++){
                        var start=Time.realtimeSinceStartupAsDouble;
                        if(phase==1){
                            Drag(new Vector2(193+Mathf.Sin(j*.12f)*135,385+Mathf.Cos(j*.1f)*60));Paint();
                        }
                        if(phase==2){
                            if(Time.unscaledTime>=releaseTime){
                                S.board=new Board(L){b=new[]{"00","00","1212","2121",""},t=new[]{"","","","",""}};
                                S.board.caps="102..";
                                Press(Slot(0,0).center);Drag(Slot(1,0).center);Release(Slot(1,0).center);moves++;
                            }
                            AdvanceEffects();Paint();
                        }
                        if(j>=0)elapsed+=Time.realtimeSinceStartupAsDouble-start;
                        yield return null;
                        if(j>=0)samples[j]=Time.unscaledDeltaTime*1000;
                    }
                    Array.Sort(samples);double sum=0;int slow=0;foreach(var f in samples){sum+=f;if(f>33.34f)slow++;}
                    string name=new[]{"home","drag","collect"}[phase];
                    var line=FormattableString.Invariant($"GROVE_PERF {name} n=240 fps={240000/sum:F1} p50={samples[119]:F2}ms p95={samples[227]:F2}ms max={samples[239]:F2}ms slow33={slow} drawCPU={elapsed*1000/240:F3}ms cycles={moves}");
                    File.AppendAllText(path,line+"\n");Debug.Log(line);
                }
            }finally{
                session=original;soundOn=originalSound;hapticOn=originalHaptic;
                Interrupt();ResetView();OpenGarden();Paint();benchmarking=false;
            }
        }
    }
}
#endif
