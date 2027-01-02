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
 public int moves,done,i,combo;
 public string collected="";
 // Only undo snapshots carry a compact, optional visual trace.
 public int[] returnTrace;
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
 // One character per original column. Extra columns are always neutral.
 public string caps;
 // Immutable display permutation. Appended Extra slots default to the end.
 public int[] order;
 public int extraLayoutSlots;
 public int ColumnAt(int index)=>order!=null&&index<order.Length?order[index]:index;
 void QueueLast(int col){
  var next=new int[b.Length];int n=0;
  for(int j=0;j<b.Length;j++){
   int id=ColumnAt(j);
   if(id!=col)next[n++]=id;
  }
  next[n]=col;order=next;
 }
 public char Cap(Level l,int col){
  if(col>=l.b.Length)return '.';
  if(string.IsNullOrEmpty(caps)){
   var initial=new char[l.b.Length];
   for(int j=0;j<initial.Length;j++)
    initial[j]=l.targets!=null&&j<l.targets.Length&&!string.IsNullOrEmpty(l.targets[j])?l.targets[j][0]:'.';
   caps=new string(initial);
   // Migrate saves made before column state was persisted.
   string history=Collection(l);
   for(int step=0;step<history.Length;step++){
    int at=caps.IndexOf(history[step]);
    if(at>=0)AdvanceCap(l,at,step,b[at].Length>0);
   }
  }
  return caps[col];
 }
 void AdvanceCap(Level l,int col,int step,bool occupied){
  int next=l.b.Length+step;
  char replacement=l.targets!=null&&next<l.targets.Length&&!string.IsNullOrEmpty(l.targets[next])?l.targets[next][0]:
   step<l.q.Length||occupied?'.':'-';
  var chars=caps.ToCharArray();chars[col]=replacement;caps=new string(chars);
 }
 public int Amount(Level l,int from,int to,int take=0){
  if(from==to||(uint)from>=b.Length||(uint)to>=b.Length||t[to]!=""||t[from]=="I"||t[from]=="L")return 0;
  string s=b[from],d=b[to];
  int room=l.h-d.Length;
  if(s.Length==0||room<=0||take<0||take>s.Length||take>room)return 0;
  char cap=Cap(l,to);
  if(cap=='-')return 0;
  char join=d.Length>0?d[d.Length-1]:cap;
  // The first glass under the finger is the one that touches the destination.
  if(take>0)return join=='.'||s[s.Length-take]==join?take:0;
  int limit=Math.Min(room,s.Length);
  if(join=='.')return limit;
  int n=0;
  while(n<limit&&s[s.Length-1-n]==join)n++;
  if(n>0)return n;
  for(int k=2;k<=limit;k++)if(s[s.Length-k]==join)return k;
  return 0;
 }
 public bool HasMove(Level l){
  for(int a=0;a<b.Length;a++)for(int j=0;j<b.Length;j++)if(Amount(l,a,j)>0)return true;
  return false;
 }
 public int Move(Level l,int from,int to,int take=0){
  int n=Amount(l,from,to,take);
  if(n==0)return 0;
  var s=b[from];var d=b[to];char c=Cap(l,to);
  // Preserve the original mixed-color stack. Never repaint moved glasses.
  string moved=s.Substring(s.Length-n);
  s=s.Substring(0,s.Length-n);d+=moved;moves++;
  if(s.Length>0&&s[s.Length-1]>='a')s=s.Substring(0,s.Length-1)+(char)('0'+s[s.Length-1]-'a');
  b[from]=s;
  if(s.Length==0&&t[from]=="O")t[from]="";
  if(c>='0'&&c<='7'&&d.Length==l.h&&d==new string(c,l.h)){
   combo++;
   AdvanceCap(l,to,done,false);
   // The pre-move board includes the completed target; calculate from its final state.
   string prior=collected;
   if(i<l.q.Length)QueueLast(to);
   done++;d=i<l.q.Length?l.q[i++]:"";
   b[to]=d;
   collected=prior!=null&&prior.Length==done-1?prior+c:Collection(l);
  }else combo=0;
  b[to]=d;
  for(int j=0;j<t.Length;j++)if((t[j]=="I"&&moves>=2)||(t[j]=="L"&&done>0))t[j]="";
  return n;
 }
}
}
