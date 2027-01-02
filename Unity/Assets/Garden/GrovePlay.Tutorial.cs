using System;
using System.Threading.Tasks;
using UnityEngine;

namespace Garden
{
    public sealed partial class GrovePlay
    {
        // Curated first collection. A move is always (source, destination, suffix length).
        static readonly (int from,int to,int take)[][] IntroRoutes={
            new[]{(2,3,2),(1,4,1),(1,2,2)},
            new[]{(0,3,2),(1,0,1),(1,4,2),(0,1,2),(2,3,2),(2,1,1)},
            new[]{(3,4,2),(1,3,2),(1,4,2),(3,1,4)}
        };
        RunState lessonState;
        (int from,int to,int take) lesson;
        Task<(int from,int to,int take)> alternate;
        float lessonReady;

        void TeachDrag(){
            if(guide!=0||sheet!=Sheet.Play||entering||flying||thinking||dragging||
                down>=0||finger>=0||pressed!=null||HintVisible||Time.unscaledTime<lessonReady)return;
            if(lessonState!=S){
                lessonState=S;
                var route=IntroRoutes[S.actual];
                var expected=new Board(L);
                bool match=B.moves<route.Length;
                for(int i=0;match&&i<B.moves;i++){
                    var m=route[i];
                    match=expected.Move(L,m.from,m.to,m.take)==m.take;
                }
                match=match&&Array.TrueForAll(B.t,x=>x=="")&&
                    System.Linq.Enumerable.SequenceEqual(B.b,expected.b);
                alternate=null;
                if(match)lesson=route[B.moves];
                else{
                    // Never block input or charge a Hint for a different legal opening.
                    var snapshot=B.Copy();var level=L;
                    alternate=Task.Run(()=>HintSearch.Find(level,snapshot));
                }
            }
            if(alternate!=null){
                if(!alternate.IsCompleted)return;
                if(alternate.IsFaulted){Debug.LogException(alternate.Exception);guide=-1;return;}
                lesson=alternate.Result;alternate=null;
            }
            var (a,b,n)=lesson;
            if(n<=0||B.Amount(L,a,b,n)!=n){guide=-1;dirty=true;return;}
            ShowHint(a,b,n);
            string group=B.b[a].Substring(B.b[a].Length-n);
            bool mixed=group!=new string(group[0],n);
            bool clear=B.b[b]+group==new string(B.Cap(L,b),L.h);
            message=clear?"Fill the stack with its target color to collect it.":
                B.moves==0?"Drag the outlined piece and everything below it to the green stack.":
                mixed?"Mixed colors can travel together. Drag both pieces to the green stack.":
                B.b[b].Length>0?"Join matching colors. Drag the outlined group to green.":
                n==1?"Drag just the bottom piece to the empty stack.":
                "Drag the outlined pieces together to the green stack.";
        }
    }
}
