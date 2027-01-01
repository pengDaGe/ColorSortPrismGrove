using System;
using System.Collections.Generic;

namespace Garden
{
    // Only the first action is retained. A hint must reach a winning node.
    public static class HintSearch
    {
        class Node {
            public Board board;
            public int a,b,g,serial;
            public string key;
            public double score;
        }
        public static (int from,int to) Find(Level level, Board start,int limit=7000)
        {
            var heap=new SortedSet<Node>(Comparer<Node>.Create((a,b)=>{
                int cmp=a.score.CompareTo(b.score);
                return cmp!=0?cmp:a.serial.CompareTo(b.serial);
            }));
            var seen=new Dictionary<string,int>();
            int serial=0;
            void Push(Board s,int g,int a,int b){
                var cols=new string[s.b.Length];int open=0,mix=0;
                for(int i=0;i<cols.Length;i++){
                    var c=s.b[i];cols[i]=s.Cap(level,i)+s.t[i]+c;if(c.Length>0)open++;
                    for(int j=1;j<c.Length;j++)if(c[j]!=c[j-1])mix++;
                }
                Array.Sort(cols,StringComparer.Ordinal);
                string key=s.done+"/"+s.i+"/"+Math.Min(2,s.moves)+"/"+string.Join("/",cols);
                if(seen.TryGetValue(key,out int dist)&&dist<=g)return;
                seen[key]=g;
                heap.Add(new Node{board=s,g=g,key=key,a=a,b=b,serial=serial++,
                    score=100*g+240*mix+350*(level.q.Length-s.i)+130*open-180*s.done});
            }
            Push(start,0,-1,-1);
            while(heap.Count>0){
                Node node=heap.Min;heap.Remove(node);
                if(seen[node.key]<node.g)continue;
                Board s=node.board;
                if(s.Won(level))return (node.a,node.b);
                if(--limit<0)break;
                bool ice=Array.IndexOf(s.t,"I")>=0;
                var sources=new HashSet<string>();
                for(int i=0;i<s.b.Length;i++){
                    if(s.b[i]==""||!sources.Add(s.Cap(level,i)+s.t[i]+s.b[i]))continue;
                    var dest=new HashSet<string>();
                    for(int j=0;j<s.b.Length;j++){
                        int n=s.Amount(level,i,j);
                        if(n==0||!dest.Add(s.Cap(level,j)+s.b[j]))continue;
                        if(s.Cap(level,i)==s.Cap(level,j)&&!ice&&s.t[i]==""&&s.b[j]==""&&n==s.b[i].Length)continue;
                        Board b=s.Copy();b.Move(level,i,j);
                        Push(b,node.g+1,node.g==0?i:node.a,node.g==0?j:node.b);
                    }
                }
            }
            return (-1,-1);
        }
    }
}
