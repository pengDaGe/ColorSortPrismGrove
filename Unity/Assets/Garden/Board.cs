using System;
namespace Garden {
[Serializable] public class Campaign { public string version; public Config cfg; public Stage[] stages; }
[Serializable] public class Config { public int coins,win,peakExtra; public Props props; public Dda dda; public Rhythm rhythm; }
[Serializable] public class Dda { public int promote,demote; }
[Serializable] public class Rhythm { public int start,end,period,peak,rest; }
[Serializable] public class Props { public Prop undo,hint,extra,reveal; }
[Serializable] public class Prop { public int unlock,stock,price,limit; }
[Serializable] public class Stage { public int n,aim; public Level[] variants; }
[Serializable] public class Level { public string id; public int k,h; public string[] b,q,t; public float score; }
[Serializable] public class Board {
 public string[] b,t;
 public int moves,done,i;
 public Board(Level l){ b=(string[])l.b.Clone(); t=(string[])l.t.Clone(); }
 public bool Won(Level l)=>done==l.k+l.q.Length && i==l.q.Length && Array.TrueForAll(b,string.IsNullOrEmpty);
 public int Move(Level l,int from,int to){
  if(from==to||(uint)from>=b.Length||(uint)to>=b.Length||t[to]!=""||t[from]=="I"||t[from]=="L")return 0;
  var s=b[from];var d=b[to];
  if(s.Length==0||d.Length>=l.h)return 0;
  char c=s[s.Length-1];
  if(d.Length>0&&d[d.Length-1]!=c)return 0;
  int n=1;
  while(n<s.Length&&n+d.Length<l.h&&s[s.Length-n-1]==c)n++;
  s=s.Substring(0,s.Length-n);d+=new string(c,n);moves++;
  if(s.Length>0&&s[s.Length-1]>='a')s=s.Substring(0,s.Length-1)+(char)('0'+s[s.Length-1]-'a');
  b[from]=s;
  if(s.Length==0&&t[from]=="O")t[from]="";
  if(d==new string(c,l.h)){done++;d=i<l.q.Length?l.q[i++]:"";}
  b[to]=d;
  for(int j=0;j<t.Length;j++)if((t[j]=="I"&&moves>=2)||(t[j]=="L"&&done>0))t[j]="";
  return n;
 }
}
}
