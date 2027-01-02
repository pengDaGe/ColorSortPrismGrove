using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Garden
{
    public enum Tool { Undo, Hint, Extra, Reveal }

    [Serializable]
    public sealed class RunState
    {
        public string revision = "jade-26.1";
        public string boardId;
        public int stage = 1, rank = 1, actual = 1, streak, fails, coins, reward;
        public int[] inventory, used;
        public bool assisted, settled, reducedMotion;
        public Board board;
        public List<Board> undo = new List<Board>();
        public int tutorialFlags;
        public int adDay, rewardViews, interViews, lastInterStage, attemptedStage, paidStage;
        public long lastRewardClose, lastInterClose;

        public RunState Copy()
        {
            var next = (RunState)MemberwiseClone();
            next.inventory = (int[])inventory.Clone();
            next.used = (int[])used.Clone();
            next.board = board.Copy();
            next.undo = new List<Board>(undo); // Each stored board is an immutable snapshot.
            return next;
        }
    }

    public sealed class SaveStore
    {
        readonly string file;
        public SaveStore(string path) { file = path; }
        public bool RestoredBackup { get; private set; }

        public RunState Load(Func<RunState,bool> valid)
        {
            RestoredBackup=false;
            bool exists = false;
            foreach (string path in new[]{file, file+".bak", file+".tmp"})
            {
                if (!File.Exists(path)) continue;
                if(path!=file+".tmp")exists = true;
                RunState state;
                try
                {
                    state = JsonUtility.FromJson<RunState>(File.ReadAllText(path));
                    if(state==null||!valid(state))continue;
                }
                catch (ArgumentException) {continue;}
                catch (IOException) {continue;}
                // An uncommitted temp is last resort. Keep a good copy before reusing it.
                if(path==file+".tmp")File.Copy(path,file+".bak",true);
                RestoredBackup=path!=file;
                return state;
            }
            if (exists) throw new InvalidDataException("No compatible save. Your files have been kept.");
            return null;
        }

        public void Write(RunState state)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(file));
            string temp = file+".tmp";
            var bytes = System.Text.Encoding.UTF8.GetBytes(JsonUtility.ToJson(state));
            using (var stream = new FileStream(temp,FileMode.Create,FileAccess.Write,FileShare.None))
            {
                stream.Write(bytes,0,bytes.Length);
                stream.Flush(true);
            }
            if (File.Exists(file))
                File.Replace(temp,file,RestoredBackup ? null : file+".bak");
            else File.Move(temp,file);
            RestoredBackup = false;
        }
    }

    public sealed class GroveSession
    {
        readonly Campaign data;
        readonly SaveStore store;
        public int Total { get; }
        public RunState State { get; private set; }
        public Level Current => data.stages[State.stage-1].variants[State.actual];
        public bool Stuck => !State.settled && !State.board.HasMove(Current);
        public bool Last => State.stage == Total;
        public Config Rules => data.cfg;
        public bool Recovered => store != null && store.RestoredBackup;

        public static Campaign LoadCampaign()
        {
            var source = Resources.Load<TextAsset>("Campaign");
            if (source == null) throw new InvalidDataException("Missing campaign");
            var pack = JsonUtility.FromJson<Campaign>(source.text);
            if (pack?.version!="cascade/2.0" || pack.stages == null || pack.stages.Length==0 ||
                pack.cfg?.props?.extra == null || pack.cfg.rhythm.period < 1)
                throw new InvalidDataException("Invalid campaign");
            for (int n=0;n<pack.stages.Length;n++)
            {
                var stage = pack.stages[n];
                if(stage.n!=n+1 || stage.variants.Length!=3) throw new InvalidDataException("Invalid stage");
                foreach(var l in stage.variants)
                    if(l.b.Length!=l.t.Length || l.q==null || l.targets==null || l.targets.Length!=l.k+l.q.Length || l.h<3 || l.h>6 || l.k<3 || l.k>8 ||
                        string.IsNullOrEmpty(l.id)) throw new InvalidDataException("Invalid board");
            }
            return pack;
        }

        public GroveSession(Campaign campaign, SaveStore save=null)
        {
            data=campaign; store=save;
            Total=data.stages.Length;
            State=store?.Load(Valid);
            if(State!=null)return;
            var p=Rules.props;
            var s=new RunState { coins=Rules.coins,inventory=new[]{p.undo.stock,p.hint.stock,p.extra.stock,p.reveal.stock} };
            Begin(s);
            Commit(s);
        }

        bool Valid(RunState s)
        {
            if(s.revision!="jade-26.1" || s.stage<1 || s.stage>Total || s.actual<0 || s.actual>2 ||
                s.rank<0 || s.rank>2 || s.inventory?.Length!=4 || s.used?.Length!=4 || s.undo==null ||
                s.coins<0 || Array.Exists(s.inventory,n=>n<0) || Array.Exists(s.used,n=>n<0)) return false;
            Level l=data.stages[s.stage-1].variants[s.actual];
            if(s.boardId!=l.id || !GoodBoard(l,s.board) || s.settled!=s.board.Won(l))return false;
            return s.undo.TrueForAll(b=>GoodBoard(l,b));
        }
        static bool GoodBoard(Level l,Board b)
        {
            if(b?.b==null || b.t==null || b.t.Length!=b.b.Length || b.b.Length<l.b.Length ||
                b.b.Length>l.b.Length+1 || b.moves<0 || b.done<0 || b.done>l.k+l.q.Length ||
                b.done>b.moves || b.i!=Math.Min(b.done,l.q.Length))return false;
            if(!string.IsNullOrEmpty(b.caps)&&b.caps.Length!=l.b.Length)return false;
            if(!string.IsNullOrEmpty(b.collected)&&b.collected.Length!=b.done)return false;
            if(b.order!=null&&b.order.Length>0){
                if(b.order.Length<l.b.Length||b.order.Length>b.b.Length)return false;
                for(int j=0;j<b.order.Length;j++)
                    if((uint)b.order[j]>=b.order.Length||Array.IndexOf(b.order,b.order[j])!=j)return false;
            }
            int blocks=0;
            for(int j=0;j<b.b.Length;j++){
                string col=b.b[j], tag=b.t[j];
                if(col==null || col.Length>l.h || (col.Length>0 && col[col.Length-1]>='a') ||
                    (tag!=""&&tag!="I"&&tag!="O"&&tag!="L"))return false;
                foreach(char c in col)if(!((c>='0'&&c<'0'+l.k)||(c>='a'&&c<'a'+l.k)))return false;
                blocks+=col.Length;
            }
            if(blocks!=(l.k+b.i-b.done)*l.h)return false;
            // Old saves omit history and column caps. Derive them in memory only.
            b.collected=b.Collection(l);
            if(b.collected.Length!=b.done)return false;
            int[] balance=new int[l.k];
            void Count(string tiles,int sign){
                foreach(char c in tiles)balance[c>='a'?c-'a':c-'0']+=sign;
            }
            foreach(string tiles in l.b)Count(tiles,1);
            for(int j=0;j<b.i;j++)Count(l.q[j],1);
            foreach(string tiles in b.b)Count(tiles,-1);
            foreach(char c in b.collected){
                if(c<'0'||c>='0'+l.k)return false;
                balance[c-'0']-=l.h;
            }
            if(Array.Exists(balance,n=>n!=0))return false;
            for(int j=0;j<l.b.Length;j++){
                char cap=b.Cap(l,j);
                if(cap=='-'&&b.b[j].Length!=0)return false;
                if(cap!='-'&&cap!='.'&&(cap<'0'||cap>='0'+l.k))return false;
            }
            return true;
        }
        void Begin(RunState s)
        {
            s.actual=Math.Max(0,s.rank-(s.fails>0?1:0));
            var l=data.stages[s.stage-1].variants[s.actual];
            s.boardId=l.id;s.board=new Board(l);s.used=new int[4];s.assisted=false;
            s.reward=0;s.settled=false;s.undo.Clear();
        }
        void Commit(RunState next)
        {
            store?.Write(next);
            State=next;
        }
        public bool Move(int a,int b,int take=0,int[] trace=null)
        {
            if(State.settled || State.board.Amount(Current,a,b,take)==0)return false;
            var next=State.Copy();
            var prior=State.board.Copy();prior.returnTrace=trace;
            next.undo.Add(prior);
            if(next.undo.Count>Rules.props.undo.limit)next.undo.RemoveAt(0);
            next.board.Move(Current,a,b,take);
            if(next.stage==1&&next.board.done>0)next.tutorialFlags|=1;
            if(next.board.Won(Current)){
                next.settled=true;
                next.reward=Rules.win+(next.stage%Rules.rhythm.period==0? Rules.peakExtra:0);
                next.coins+=next.reward;next.fails=0;
                next.streak=next.assisted?0:next.streak+1;
                if(next.streak>=Rules.dda.promote){next.rank=Math.Min(2,next.rank+1);next.streak=0;}
                next.undo.Clear();
            }
            Commit(next);return true;
        }
        public bool Continue(int stage)
        {
            if(!State.settled || State.stage!=stage || Last)return false;
            var next=State.Copy();next.stage++;Begin(next);Commit(next);return true;
        }
        public bool Restart()
        {
            if(State.settled)return false;
            var next=State.Copy();next.streak=0;next.fails++;
            if(next.fails>=Rules.dda.demote){next.rank=Math.Max(0,next.rank-1);next.fails=0;}
            Begin(next);Commit(next);return true;
        }
        public void Settings(bool reduced,int seen=0)
        {
            var next=State.Copy();next.reducedMotion=reduced;next.tutorialFlags |= seen;Commit(next);
        }
        public Prop Price(Tool t)
        {
            var p=Rules.props;
            switch(t){case Tool.Undo:return p.undo;case Tool.Hint:return p.hint;case Tool.Reveal:return p.reveal;default:return p.extra;}
        }
        public string Restriction(Tool t)
        {
            var s=State;int k=(int)t;var cost=Price(t);
            if(s.settled)return "Finished";
            if(s.stage<cost.unlock)return "Level "+cost.unlock;
            if(s.used[k]>=cost.limit)return "Used up";
            if(t==Tool.Undo&&s.undo.Count==0)return "No moves";
            if(t==Tool.Reveal&&!Array.Exists(s.board.b,c=>c.IndexOfAny(Hidden)>=0))return "No mist";
            if(s.inventory[k]==0&&s.coins<cost.price)return "Need "+cost.price;
            return null;
        }
        static readonly char[] Hidden="abcdefgh".ToCharArray();
        public bool Use(Tool t,RunState expected,int hintFrom=-1,int hintTo=-1,int hintTake=0)
        {
            if(State!=expected || Restriction(t)!=null)return false;
            var next=State.Copy();int k=(int)t;Board b=next.board;
            switch(t)
            {
                case Tool.Undo:
                    int i=next.undo.Count-1;next.board=next.undo[i].Copy();next.board.returnTrace=null;next.undo.RemoveAt(i);break;
                case Tool.Extra:
                    Array.Resize(ref b.b,b.b.Length+1);Array.Resize(ref b.t,b.t.Length+1);
                    b.b[b.b.Length-1]="";b.t[b.t.Length-1]="";
                    b.extraLayoutSlots=0;
                    for(int slotIndex=0;slotIndex<b.b.Length;slotIndex++)if(b.Cap(Current,slotIndex)!='-')b.extraLayoutSlots++;
                    next.undo.Clear();break;
                case Tool.Reveal:
                    int j=Array.FindIndex(b.b,c=>c.IndexOfAny(Hidden)>=0);
                    char[] col=b.b[j].ToCharArray();int at=b.b[j].LastIndexOfAny(Hidden);
                    col[at]=(char)('0'+col[at]-'a');b.b[j]=new string(col);next.undo.Clear();break;
                case Tool.Hint:
                    if(hintTake<=0||b.Amount(Current,hintFrom,hintTo,hintTake)!=hintTake)return false;break;
                default:return false;
            }
            if(next.inventory[k]>0)next.inventory[k]--;else next.coins-=Price(t).price;
            next.used[k]++;next.assisted=true;Commit(next);return true;
        }
    }
}
