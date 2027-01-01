using System;
namespace Garden {
[Serializable] public class Campaign { public string version; public Config cfg; public Stage[] stages; }
[Serializable] public class Config { public int coins,win,peakExtra; public Props props; public Dda dda; public Rhythm rhythm; }
[Serializable] public class Dda { public int promote,demote; }
[Serializable] public class Rhythm { public int start,end,period,peak,rest; }
[Serializable] public class Props { public Prop undo,hint,extra,reveal; }
[Serializable] public class Prop { public int unlock,stock,price,limit; }
[Serializable] public class Stage { public int n,aim; public Level[] variants; }
[Serializable] public class Level { public string id; public int k,h; public string[] b,q,t,targets; public float score; }
[Serializable] public class Board {
 public string[] b,t;
 public int moves,done,i;
 public string collected="";
 // Reconstruct the collected colors for saves written before collection visuals.
 public string Collection(Level l){
  if(collected!=null&&collected.Length==done)return collected;
  int[] counts=new int[l.k];
  void Add(string s,int direction){foreach(char c in s)counts[c>='a'?c-'a':c-'0']+=direction;}
  foreach(string s in l.b)Add(s,1);
  for(int j=0;j<i;j++)Add(l.q[j],1);
  foreach(string s in b)Add(s,-1);
  string value="";
  for(int j=0;j<counts.Length;j++)value+=new string((char)('0'+j),Math.Max(0,counts[j]/l.h));
  return value;
 }
 public Board(Level l){ b=(string[])l.b.Clone(); t=(string[])l.t.Clone(); }
 public bool Won(Level l)=>done==l.k+l.q.Length && i==l.q.Length && Array.TrueForAll(b,string.IsNullOrEmpty);
 public Board Copy(){
  var copy=(Board)MemberwiseClone();
  copy.b=(string[])b.Clone();copy.t=(string[])t.Clone();
  return copy;
 }
 public int Amount(Level l,int from,int to){
  if(from==to||(uint)from>=b.Length||(uint)to>=b.Length||t[to]!=""||t[from]=="I"||t[from]=="L")return 0;
  var s=b[from];var d=b[to];
  if(s.Length==0||d.Length>=l.h)return 0;
  char c=s[s.Length-1];
  string cap=(l.b!=null&&to<l.b.Length&&l.b[to].Length>0)?l.b[to].Substring(l.b[to].Length-1):"";
  if(cap!="" && cap[0]!=c)return 0;
  if(d.Length>0&&d[d.Length-1]!=c)return 0;
  // Empty, uncolored columns accept the whole stack. Colored or occupied
  // columns accept the contiguous top group, preserving single/group drag.
  if(d.Length==0&&cap=="")return s.Length<=l.h?s.Length:0;
  int n=1;while(n<s.Length&&s[s.Length-n-1]==c)n++;
  return n+d.Length<=l.h?n:0;
 }
 public bool HasMove(Level l){
  for(int a=0;a<b.Length;a++)for(int j=0;j<b.Length;j++)if(Amount(l,a,j)>0)return true;
  return false;
 }
 public int Move(Level l,int from,int to){
  int n=Amount(l,from,to);
  if(n==0)return 0;
  var s=b[from];var d=b[to];char c=s[s.Length-1];
  // Preserve the original mixed-color stack. Never repaint moved glasses.
  string moved=s.Substring(s.Length-n);
  s=s.Substring(0,s.Length-n);d+=moved;moves++;
  if(s.Length>0&&s[s.Length-1]>='a')s=s.Substring(0,s.Length-1)+(char)('0'+s[s.Length-1]-'a');
  b[from]=s;
  if(s.Length==0&&t[from]=="O")t[from]="";
  if(d==new string(c,l.h) && l.targets!=null && i<l.targets.Length && l.targets[i]==c.ToString()){
   // The pre-move board includes the completed target; calculate from its final state.
   string prior=collected;
   done++;d=i<l.q.Length?l.q[i++]:"";
   b[to]=d;
   collected=prior!=null&&prior.Length==done-1?prior+c:Collection(l);
  }
  b[to]=d;
  for(int j=0;j<t.Length;j++)if((t[j]=="I"&&moves>=2)||(t[j]=="L"&&done>0))t[j]="";
  return n;
 }
}
}
