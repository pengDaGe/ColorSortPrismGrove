using System;
using System.Collections.Generic;

namespace Garden
{
    public static class HintSearch
    {
        public enum Outcome { Solved, Exhausted, Budget }
        class Node {
            public Board board;
            public Node parent;
            public (int from,int to,int take) move;
            public int score,depth,serial;
        }

        public static (int from,int to,int take) Find(Level level,Board start,int limit=7000){
            var path=Solve(level,start,limit);
            return path!=null&&path.Count>0?path[0]:(-1,-1,0);
        }

        // A null result never consumes a hint. An empty path is already won.
        public static List<(int from,int to,int take)> Solve(Level level,Board start,int limit=7000){
            return Search(level,start,out _,limit);
        }
        public static List<(int from,int to,int take)> Search(Level level,Board start,out Outcome result,int limit=7000){
            result=Outcome.Exhausted;
            var heap=new SortedSet<Node>(Comparer<Node>.Create((a,b)=>{
                int cmp=a.score.CompareTo(b.score);
                return cmp!=0?cmp:a.serial.CompareTo(b.serial);
            }));
            var seen=new HashSet<string>();
            int serial=0;
            var cols=new string[start.b.Length];
            void Push(Board s,Node parent,int from,int to,int take){
                int depth=parent==null?0:parent.depth+1;
                int score=depth-45*s.done;
                for(int i=0;i<cols.Length;i++){
                    string tiles=s.b[i];
                    char cap=s.Cap(level,i);
                    cols[i]=cap+s.t[i]+tiles;
                    if(tiles.Length==0)continue;
                    score+=6;
                    if(tiles[0]!=cap)score+=13;
                    if(s.t[i]=="O")score+=10;
                    for(int j=1;j<tiles.Length;j++)if(tiles[j]!=tiles[j-1])score+=12;
                }
                // Only permute complete (cap, obstacle, contents) tuples.
                Array.Sort(cols,StringComparer.Ordinal);
                string key=s.done+"/"+s.i+"/"+Math.Min(2,s.moves)+"/"+string.Join("/",cols);
                if(!seen.Add(key))return;
                heap.Add(new Node{board=s,parent=parent,move=(from,to,take),
                    depth=depth,score=score,serial=serial++});
            }
            Push(start.Copy(),null,-1,-1,0);
            while(heap.Count>0){
                Node node=heap.Min;heap.Remove(node);
                Board s=node.board;
                if(s.Won(level)){
                    var path=new List<(int,int,int)>(node.depth);
                    for(;node.parent!=null;node=node.parent)path.Add(node.move);
                    result=Outcome.Solved;path.Reverse();return path;
                }
                if(limit--<=0){result=Outcome.Budget;break;}
                for(int i=0;i<s.b.Length;i++){
                    if(s.b[i].Length==0)continue;
                    for(int j=0;j<s.b.Length;j++){
                        int room=Math.Min(s.b[i].Length,level.h-s.b[j].Length);
                        for(int n=room;n>0;n--){
                            if(s.Amount(level,i,j,n)==0)continue;
                            var next=s.Copy();
                            next.Move(level,i,j,n);
                            Push(next,node,i,j,n);
                        }
                    }
                }
                node.board=null;
            }
            return null;
        }
    }
}
