using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

namespace Garden
{
    [RequireComponent(typeof(Camera))]
    public sealed partial class GrovePlay : MonoBehaviour
    {
        enum Sheet { Play, Pause, Restart, Win, Dead, Purchase, Garden, Supply, End, Storage, Privacy, Album, Settings }
        GroveSession session;
        GlassCanvas ui;
        Sheet sheet;
        Sheet previous;
        Tool purchase;
        int selected=-1, down=-1, finger=-1, guide, hintTarget=-1;
        Rect viewport,lastSafe;
        int lastWidth,lastHeight;
        Vector2 pointer,press;
        bool dragging,dirty,thinking,scrolling;
        float shift,initialShift,travel,maxShift,columnWidth;
        string message,problem;
        readonly List<(Rect area,Action action)> buttons=new List<(Rect,Action)>();
        Action pressed;
        Rect pressedRect;
        float releaseTime;
        int flyingColor;
        int flyTargetIndex=-1;
        float flightStart;
        bool flying;
        RunState S=>session.State;
        Level L=>session.Current;
        Board B=>S.board;
        float H=>ui.Height;
        static readonly string[] ToolNames={"Undo","Hint","Extra","Reveal"};
        static readonly string[] ToolIcons={"undo","hint","extra","reveal"};
        static readonly string[] Lessons={
            "Tap stack 1, then tap stack 4 to move the pair.",
            "Undo restores your previous move, including a refill.",
            "Need a move? Hint can suggest a safe next step.",
            "A mist tile reveals its color when it reaches the top.",
            "Extra adds an empty stack for this attempt.",
            "Reveal uncovers one mist tile, starting on the left.",
            "Ice melts after two valid moves.",
            "Match a set to bring in the next stack from the queue.",
            "An OUT stack accepts tiles only after you empty it.",
            "Complete one set to open the locked stack."
        };

        void Start()
        {
            Application.targetFrameRate=60;
            UpdateCost();
            InitFeedback();
            Setup(Path.Combine(Application.persistentDataPath,"grove-v1.json"),Screen.safeArea,Screen.width,Screen.height);
            if(session!=null && !S.settled){OpenGarden();Paint();}
            InitAds();
#if GROVE_QA
            StartCoroutine(Benchmark());
#endif
        }
        public void Setup(string file,Rect safe,int width,int height)
        {
            if(ui==null)ui=new GlassCanvas(transform,GetComponent<Camera>());
            Resize(safe,width,height);
            try{
                session=new GroveSession(GroveSession.LoadCampaign(),new SaveStore(file));
                ResetView();
                if(session.Recovered)message="Restored your last backup.";
            }catch(Exception e){Error(e);}
            Paint();
        }
        void OnDestroy(){ui?.Dispose();DisposeFeedback();}
        void OnApplicationPause(bool pause){if(pause)Interrupt();}
        void OnApplicationFocus(bool focused){if(!focused)Interrupt();}
        void Interrupt(){CancelInput();flying=false;selected=-1;hintTarget=-1;shakeUntil=0;}
        void CancelInput(){pressed=null;down=finger=-1;dragging=scrolling=false;dirty=true;}
        void Resize(Rect safe,int width,int height)
        {
            lastSafe=safe;lastWidth=width;lastHeight=height;
            if(safe.width<=0||safe.height<=0)safe=new Rect(0,0,width,height);
            ui.Layout(safe,width,height);
            CancelInput();
        }
        void Error(Exception e)
        {
            Debug.LogError("Grove data: "+e.GetType().Name);
            sheet=Sheet.Storage;problem="Could not read or save progress. Your last save was kept. Check available storage and restart.";
            dirty=true;
        }
        void Try(Action act)
        {
            try{act();}catch(Exception e){Error(e);}
            dirty=true;
        }
        void ResetView()
        {
            CancelInput();selected=hintTarget=-1;shift=0;message=null;
            sheet=S.settled?Sheet.Win:session.Stuck?Sheet.Dead:Sheet.Play;
            guide=-1;
            if(sheet!=Sheet.Play)return;
            bool mist=Array.Exists(B.b,c=>c.IndexOfAny("abcdefgh".ToCharArray())>=0);
            bool[] show={S.stage==1&&B.moves==0&&S.actual==1,S.stage>=2&&S.undo.Count>0,
                S.stage>=3,mist,S.stage>=5,S.stage>=7&&mist,Array.IndexOf(B.t,"I")>=0,L.q.Length>0,
                Array.IndexOf(B.t,"O")>=0,Array.IndexOf(B.t,"L")>=0};
            for(int i=0;i<show.Length;i++)if(show[i]&&(S.tutorialFlags&(1<<i))==0){guide=i;break;}
        }
        void DismissGuide()
        {
            if(guide<0)return;
            session.Settings(S.reducedMotion,1<<guide);
            guide=-1;
        }
        void Update()
        {
            if(ui==null)return;
            UpdateCost();
#if GROVE_QA
            if(benchmarking)return;
#endif
            if(Screen.width!=lastWidth||Screen.height!=lastHeight||Screen.safeArea!=lastSafe)
                Resize(Screen.safeArea,Screen.width,Screen.height);
            if(flying){
                AdvanceEffects();
                if(Time.unscaledTime>=releaseTime)flying=false;
                dirty=true;
            }
            if(shakeUntil!=0){dirty=true;if(Time.unscaledTime>=shakeUntil)shakeUntil=0;}
            UpdateAds();
            if(!thinking&&!flying&&!adShowing){
                if(Input.touchCount>0){
                    for(int j=0;j<Input.touchCount;j++){
                        var t=Input.GetTouch(j);var pos=ui.Local(t.position);
                        if(t.phase==TouchPhase.Began&&finger<0){finger=t.fingerId;Press(pos);}
                        if(t.fingerId!=finger)continue;
                        if(t.phase==TouchPhase.Moved||t.phase==TouchPhase.Stationary)Drag(pos);
                        if(t.phase==TouchPhase.Ended){Release(pos);finger=-1;}
                        if(t.phase==TouchPhase.Canceled)CancelInput();
                        if(flying||thinking)break;
                    }
                }else if(!Input.touchSupported||Application.isEditor||Application.platform!=RuntimePlatform.IPhonePlayer){
                    Vector2 pos=ui.Local(Input.mousePosition);
                    if(Input.GetMouseButtonDown(0))Press(pos);
                    if(Input.GetMouseButton(0))Drag(pos);
                    if(Input.GetMouseButtonUp(0))Release(pos);
                }
            }
            if(dirty)Paint();
        }
        int Column(Vector2 pos)
        {
            if(!viewport.Contains(pos))return -1;
            int i=Mathf.FloorToInt((pos.x-viewport.x+shift)/columnWidth);
            return i>=0&&i<B.b.Length?i:-1;
        }
        bool Source(int i)=>i>=0&&B.b[i].Length>0&&B.t[i]!="I"&&B.t[i]!="L";
        void Press(Vector2 pos)
        {
            pressed=null;dragging=scrolling=false;down=-1;press=pointer=pos;initialShift=shift;
            for(int i=buttons.Count-1;i>=0;i--){
                if(!buttons[i].area.Contains(pos))continue;
                pressed=buttons[i].action;pressedRect=buttons[i].area;return;
            }
            if(sheet==Sheet.Play)down=Column(pos);
        }
        void Drag(Vector2 pos)
        {
            if(down<0||sheet!=Sheet.Play||pressed!=null)return;
            if(pointer==pos&&maxShift==0)return;
            pointer=pos;
            if(Vector2.Distance(press,pos)<8&&!dragging&&!scrolling)return;
            if(!dragging&&!scrolling){
                if(Source(down)){dragging=true;selected=down;hintTarget=-1;dragSide=Slot(down,B.b[down].Length-1).width;dragSpacing=tileHeight;dragOffset=Slot(down,B.b[down].Length-1).center-press;Sound(Cue.Pick);}
                else scrolling=true;
            }
            if(scrolling)shift=Mathf.Clamp(initialShift+press.x-pos.x,0,maxShift);
            else if(maxShift>0){
                int sign=pos.x<viewport.x+20?-1:pos.x>viewport.xMax-20?1:0;
                shift=Mathf.Clamp(shift+sign*Time.unscaledDeltaTime*165,0,maxShift);
            }
            dirty=true;
        }
        void Release(Vector2 pos)
        {
            if(pressed!=null){
                var fn=pressed;pressed=null;
                if(pressedRect.Contains(pos))Try(fn);
                return;
            }
            if(sheet!=Sheet.Play||down<0)return;
            int src=down,dst=Column(pos);bool wasDrag=dragging,wasScroll=scrolling;
            down=-1;dragging=scrolling=false;dirty=true;
            if(wasScroll){SnapScroll();return;}
            if(wasDrag){
                pointer=pos;SnapScroll();
                if(dst<0 && pos.y>=viewport.y-20 && pos.y<=viewport.yMax+20 && pos.x>=viewport.x-12 && pos.x<=viewport.xMax+12)
                    dst=Column(new Vector2(Mathf.Clamp(pos.x,viewport.x+1,viewport.xMax-1),Mathf.Clamp(pos.y,viewport.y+1,viewport.yMax-1)));
            }
            if(dst<0){selected=-1;message=null;return;}
            if(wasDrag){
                if(src==dst){selected=-1;return;}
                Try(()=>Transfer(src,dst,true));return;
            }
            if(src!=dst)return;
            if(selected==dst){selected=hintTarget=-1;message=null;return;}
            if(selected<0){
                if(Source(dst)){selected=dst;message=null;Sound(Cue.Pick);}
                else message="Choose an open stack with tiles.";
                return;
            }
            Try(()=>Transfer(selected,dst));
        }
        void Transfer(int a,int b,bool fromDrag=false)
        {
            int count=B.Amount(L,a,b);
            if(count==0){message="Choose an empty stack or a matching top.";Reject(a);return;}
            int old=B.done,queue=B.i;
            flyingColor=B.b[a][B.b[a].Length-1]-'0';
            var before=B.Copy();
            DismissGuide();
            if(!session.Move(a,b))return;
            selected=hintTarget=-1;message=B.i>queue?"Fresh tiles have arrived.":B.done>old?"Set collected!":null;
            LaunchEffect(before,a,b,count,fromDrag);
            if(S.settled){sheet=Sheet.Win;OnWin();}
            else if(session.Stuck)sheet=Sheet.Dead;
            else if(S.stage==2&&B.moves==1&&(S.tutorialFlags&2)==0)guide=1;
        }
        void AskTool(Tool tool)
        {
            string reason=session.Restriction(tool);
            if(reason!=null){message=reason;return;}
            ApplyTool(tool);
        }
        void ApplyTool(Tool tool)
        {
            if(tool==Tool.Hint){RequestHint();return;}
            if(!session.Use(tool,S))return;
            ResetView();
            if(tool==Tool.Extra)shift=10000;
            message=tool==Tool.Reveal?"Mist lifted.":tool==Tool.Extra?"One more stack is open.":"Move restored.";
        }
        async void RequestHint()
        {
            var state=S;var level=L;var snapshot=B.Copy();
            thinking=true;message="Finding a route...";dirty=true;
            try{
                var move=await Task.Run(()=>HintSearch.Find(level,snapshot));
                if(!this||state!=S)return;
                if(session.Use(Tool.Hint,state,move.from,move.to)){
                    selected=move.from;hintTarget=move.to;
                    message=$"Move stack {selected+1} to {hintTarget+1}.";
                }else message="No route found. No hint spent.";
            }catch(Exception e){if(this)Error(e);}
            finally{thinking=false;dirty=true;}
        }
    }
}
