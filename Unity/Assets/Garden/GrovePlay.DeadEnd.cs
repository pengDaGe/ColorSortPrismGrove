using System.Threading.Tasks;
using UnityEngine;

namespace Garden
{
    public sealed partial class GrovePlay
    {
        // One bounded search in flight. Never wait on the input/render thread.
        Task<HintSearch.Outcome> deadSearch;
        RunState searchedState;
        bool IdleBoard=>sheet==Sheet.Play&&!flying&&!thinking&&!adShowing&&
            down<0&&finger<0&&pressed==null&&!dragging&&!scrolling;

        void CheckDeadEnd(){
            if(!IdleBoard||session==null||S.settled)return;
            if(deadSearch!=null){
                if(!deadSearch.IsCompleted)return;
                var completed=deadSearch;
                deadSearch=null;
                if(completed.IsFaulted)Debug.LogException(completed.Exception);
                else if(!completed.IsCanceled&&completed.Result==HintSearch.Outcome.Exhausted)
                    ReportDeadEnd(searchedState);
                if(sheet!=Sheet.Play)return;
            }
            // Initial boards have already passed release verification.
            if(S==searchedState||B.moves==0||HintVisible)return;
            searchedState=S;
            var level=L;
            var snapshot=B.Copy();
            deadSearch=Task.Run(()=>{
                HintSearch.Search(level,snapshot,out var outcome,1500);
                return outcome;
            });
        }

        void ReportDeadEnd(RunState expected){
            if(S!=expected||S.settled||sheet!=Sheet.Play)return;
            searchedState=expected;
            selected=hintTarget=-1;message=null;buttons.Clear();
            victoryStart=Time.unscaledTime;sheet=Sheet.Dead;dirty=true;
        }
    }
}
