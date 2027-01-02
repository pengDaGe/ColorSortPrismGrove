using System;
using UnityEngine;

namespace Garden
{
    public sealed partial class GrovePlay
    {
        // Samples use column/row units so restored saves can run at a different resolution.
        const int MaxFrames=36,MaxPieces=6;
        readonly Vector2[] samples=new Vector2[MaxFrames*MaxPieces];
        int traceFrames;
        void RecordDrag(){
            if(S.reducedMotion)return;
            if(traceFrames>0){
                float distance=0;
                for(int j=0;j<dragCount;j++)
                    distance=Mathf.Max(distance,(chain[j]-samples[(traceFrames-1)*MaxPieces+j]).sqrMagnitude);
                if(distance<.01f)return;
            }
            if(traceFrames==MaxFrames){
                for(int i=1;i<MaxFrames/2;i++)
                    Array.Copy(samples,2*i*MaxPieces,samples,i*MaxPieces,MaxPieces);
                traceFrames=MaxFrames/2;
            }
            Array.Copy(chain,0,samples,traceFrames++*MaxPieces,dragCount);
        }
        int[] SaveDrag(int from,int to){
            if(traceFrames<2)return null;
            int[] data=new int[3+traceFrames*dragCount];
            data[0]=from;data[1]=to;data[2]=dragCount;
            for(int j=0;j<dragCount;j++){
                var origin=samples[j];
                for(int i=0;i<traceFrames;i++){
                    var delta=samples[i*MaxPieces+j]-origin;
                    int x=Mathf.RoundToInt(delta.x/columnWidth*512);
                    int y=Mathf.RoundToInt(delta.y/tileHeight*512);
                    data[3+i*dragCount+j]=(x<<16)|(y&65535);
                }
            }
            return data;
        }

        Board undoView,renderBoard;
        int[] undoPath;
        float rewindTime,reverseSpan;
        float ReverseAge=>reverseSpan*Mathf.Clamp01(1-(Time.unscaledTime-flightStart)/rewindTime);
        void StartUndo(Board after,int[] trace){
            if(S.reducedMotion)return;
            var restored=S.board;
            int a=-1,b=-1,n=0;
            if(trace!=null&&trace.Length>=5&&trace[2]>0&&trace[2]<=L.h&&
                (trace.Length-3)%trace[2]==0&&restored.Amount(L,trace[0],trace[1],trace[2])>0){
                a=trace[0];b=trace[1];n=trace[2];
            }else{
                // Previous saves have snapshots but no recorded gesture.
                trace=null;
                for(int i=0;i<restored.b.Length&&a<0;i++){
                    int take=restored.b[i].Length-after.b[i].Length;
                    if(take<=0)continue;
                    for(int j=0;j<restored.b.Length;j++){
                        if(restored.Amount(L,i,j,take)==0)continue;
                        var test=restored.Copy();test.Move(L,i,j,take);
                        if(test.done!=after.done||test.caps!=after.caps)continue;
                        if(!System.Linq.Enumerable.SequenceEqual(test.b,after.b))continue;
                        a=i;b=j;n=take;break;
                    }
                }
            }
            if(a<0)return;
            undoView=after;undoPath=trace;
            renderBoard=after;
            try{LaunchEffect(restored,a,b,n);}
            finally{renderBoard=null;}
            reverseSpan=travel;
            rewindTime=collecting?(unlocking!=null?.81f:refilling?.69f:.61f):thawing!=null?.45f:releasingOut?.36f:.12f;
            travel=rewindTime+.34f;releaseTime=flightStart+travel;
            Sound(Cue.Pick);
        }
        Vector2 ReturnPoint(int j){
            var src=new Vector2(viewport.x+(Rank(S.board,flyFrom)+.5f)*columnWidth-shift,
                firstRow+(S.board.b[flyFrom].Length-flyCount+j)*tileHeight);
            float t=EaseHint(Time.unscaledTime-flightStart,rewindTime,.34f);
            if(undoPath==null){
                var dst=Slot(flyTo,targetHeight+j).center;
                return Vector2.Lerp(dst,src,t)-Vector2.up*(Mathf.Sin(t*Mathf.PI)*22);
            }
            int last=(undoPath.Length-3)/flyCount-1;
            float f=(1-t)*last;
            int i=Mathf.FloorToInt(f);
            Vector2 Sample(int index){
                int code=undoPath[3+Mathf.Clamp(index,0,last)*flyCount+j];
                return new Vector2((code>>16)*columnWidth,unchecked((short)code)*tileHeight)/512;
            }
            return src+Vector2.Lerp(Sample(i),Sample(i+1),f-i);
        }
    }
}
