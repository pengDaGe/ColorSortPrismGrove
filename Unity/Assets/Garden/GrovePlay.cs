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
        string flightTiles;
        int flyTargetIndex=-1;
        float flightStart;
        bool flying;
        RunState S=>session.State;
        Level L=>session.Current;
        Board B=>renderBoard??S.board;
        float H=>ui.Height;
        static readonly string[] ToolNames={"Undo","Hint","Extra","Reveal"};
        static readonly string[] ToolIcons={"ToolUndo","ToolHint","ToolExtra","ToolReveal"};
        static readonly string[] Lessons={
            "Drag the outlined piece and everything below it.",
            "Undo restores your previous move, including a refill.",
            "Use Hint to see which pieces to drag next.",
            "A mist tile reveals its color when it reaches the top.",
            "Extra adds an empty stack for this attempt.",
            "Reveal uncovers one mist tile, starting on the left.",
            "Drag twice successfully to break the ice.",
            "Match a set to bring in the next stack from the queue.",
            "An OUT stack accepts tiles only after you empty it.",
            "Complete one set to open the locked stack."
        };

        void Start()
        {
            Application.targetFrameRate=60;
            UpdateCost();
            InitFeedback();
            InitMusic();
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
        void OnApplicationPause(bool pause){backgrounded=pause;if(pause){Interrupt();UpdateMusic();}}
        void OnApplicationFocus(bool focused){focusLost=!focused;if(!focused){Interrupt();UpdateMusic();}}
        void Interrupt(){if(transitioning)Try(FinishTransition);if(sheet==Sheet.Purchase)CancelSpend();shortTool=-1;revealing=false;undoView=null;entering=false;if(HintVisible)message=null;CancelInput();flying=false;selected=-1;hintTarget=-1;}
        void CancelInput(){highlightedColumn=-1;if(dragging)selected=-1;pressed=null;down=finger=-1;dragging=scrolling=false;dirty=true;}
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
            undoView=null;entering=false;CancelInput();selected=hintTarget=-1;shift=0;message=null;
            victoryStart=Time.unscaledTime;
            sheet=S.settled?Sheet.Win:session.Stuck?Sheet.Dead:Sheet.Play;
            // A restored result already owns the reward. Show the completed chapter directly.
            if(ChapterWon){victoryStart-=5;soundedChapter=S.stage;if(session.Last)OpenFinale(false);}
            guide=-1;
            if(sheet!=Sheet.Play)return;
            bool mist=Array.Exists(B.b,c=>c.IndexOfAny("abcdefgh".ToCharArray())>=0);
            bool[] show={S.stage==1&&B.done==0,S.stage>=2&&S.undo.Count>0,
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
            if(transitioning)UpdateTransition();
            if(entering){
                float age=Time.unscaledTime-entranceStart;
                if(ChallengeLevel&&!challengePlayed&&age>=.24f){
                    challengePlayed=true;
                    if(soundOn&&source&&chimes[3])source.PlayOneShot(chimes[3],.83f);
                }
                if(age>=EntranceDuration+ChallengeDelay)entering=false;
                dirty=true;
            }
            if(flying){
                AdvanceEffects();
                if(Time.unscaledTime>=releaseTime){
                    flying=false;revealing=false;undoView=null;
                    if(sheet==Sheet.Win||sheet==Sheet.Dead)victoryStart=Time.unscaledTime;
                }
                dirty=true;
            }
            if((sheet==Sheet.Win||sheet==Sheet.Dead)&&!flying&&!S.reducedMotion&&VictoryAge<4.1f)dirty=true;
            if(sheet==Sheet.Win&&!flying&&ChapterWon&&VictoryAge>=ChapterStart+.42f&&soundedChapter!=S.stage){
                soundedChapter=S.stage;
                if(soundOn&&source&&chimes[4])source.PlayOneShot(chimes[4],.86f);
            }
            if(changedTool>=0){
                if(ToolAge>=.52f)changedTool=-1;
                dirty=true;
            }
            if(shortTool>=0){
                if(WarningAge>=2.4f||sheet!=Sheet.Play)shortTool=-1;
                dirty=true;
            }
            if(SettingsOverlay&&(pressed!=null||Time.unscaledTime-settingsStart<.4f||Time.unscaledTime-switchStart<.25f))dirty=true;
            UpdateMusic();
            UpdateFinale();
            UpdatePause();
            UpdateAds();
            if(!transitioning&&!thinking&&!flying&&!adShowing){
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
            if(highlightedColumn>=0&&!dragging){
                if(HighlightStrength()<=0)highlightedColumn=-1;
                dirty=true;
            }
            if((HomeVisible||HintVisible)&&!S.reducedMotion)dirty=true;
            TeachDrag();
            CheckDeadEnd();
            if(dirty)Paint();
        }
        int Column(Vector2 pos)
        {
            if(!viewport.Contains(pos))return -1;
            int i=Mathf.FloorToInt((pos.x-viewport.x+shift)/columnWidth);
            for(int k=0;k<B.b.Length;k++){
                int col=B.ColumnAt(k);
                if(B.Cap(L,col)=='-')continue;
                if(i--==0)return col;
            }
            return -1;
        }
        bool Source(int i)=>i>=0&&B.b[i].Length>0&&B.t[i]!="I"&&B.t[i]!="L";
        void Press(Vector2 pos)
        {
            if(guide==0)lessonReady=Time.unscaledTime+.48f;
            if(transitioning)return;
            if(shortTool>=0){shortTool=-1;dirty=true;}
            if(entering){entering=false;dirty=true;}
            pressed=null;dragging=scrolling=false;down=-1;press=pointer=pos;initialShift=shift;
            if(HintVisible){
                selected=hintTarget=-1;message=null;dirty=true;
            }
            for(int i=buttons.Count-1;i>=0;i--){
                if(!buttons[i].area.Contains(pos))continue;
                pressTime=Time.unscaledTime;dirty=true;
                pressed=buttons[i].action;pressedRect=buttons[i].area;return;
            }
            if(sheet==Sheet.Play)down=Column(pos);
        }
        void Drag(Vector2 pos)
        {
            if(pressed!=null&&(sheet==Sheet.Pause||sheet==Sheet.Play||sheet==Sheet.End||SettingsOverlay)){pointer=pos;dirty=true;return;}
            if(down<0||sheet!=Sheet.Play||pressed!=null)return;
            if(!dragging&&pointer==pos&&maxShift==0)return;
            pointer=pos;
            if(Vector2.Distance(press,pos)<3&&!dragging&&!scrolling)return;
            if(!dragging&&!scrolling){
                int row=Mathf.FloorToInt((press.y-firstRow)/tileHeight+.5f);
                if(Source(down)&&row>=0&&row<B.b[down].Length)BeginCarry(row);
                else scrolling=true;
            }
            if(dragging){Swing();RecordDrag();}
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
                var fn=pressed;pressed=null;dirty=true;
                if(pressedRect.Contains(pos))Try(fn);
                return;
            }
            if(sheet!=Sheet.Play||down<0)return;
            int src=down,dst=Column(pos);bool wasDrag=dragging,wasScroll=scrolling;
            if(wasDrag){
                highlightPeak=HighlightStrength();highlightStart=Time.unscaledTime;
                if(S.reducedMotion)highlightedColumn=-1;
            }
            down=-1;dragging=scrolling=false;dirty=true;
            if(wasScroll){SnapScroll();return;}
            if(!wasDrag)return;
            pointer=pos;SnapScroll();
            if(dst<0 && pos.y>=viewport.y-20 && pos.y<=viewport.yMax+20 && pos.x>=viewport.x-12 && pos.x<=viewport.xMax+12)
                dst=Column(new Vector2(Mathf.Clamp(pos.x,viewport.x+1,viewport.xMax-1),Mathf.Clamp(pos.y,viewport.y+1,viewport.yMax-1)));
            if(dst<0||B.Amount(L,src,dst,dragCount)==0){
                ReturnCarry(src,dst>=0&&src!=dst);return;
            }
            Try(()=>Transfer(src,dst));
        }
        void Transfer(int a,int b)
        {
            int old=B.done,queue=B.i;
            var before=B.Copy();
            if(guide!=0)DismissGuide();
            if(!session.Move(a,b,dragCount,SaveDrag(a,b)))return;
            selected=hintTarget=-1;message=B.i>queue?"Fresh tiles have arrived.":B.done>old?"Set collected!":null;
            LaunchEffect(before,a,b,dragCount);
            if(guide==0){
                lessonReady=releaseTime+.14f;
                if(B.done>0){guide=-1;message="First set collected! Match the other target colors.";}
            }
            if(S.settled){sheet=Sheet.Win;OnWin();}
            else if(session.Stuck)sheet=Sheet.Dead;
            else if(S.stage==2&&B.moves==1&&(S.tutorialFlags&2)==0)guide=1;
        }
        void AskTool(Tool tool)
        {
            string reason=session.Restriction(tool);
            if(reason!=null){
                if(reason.StartsWith("Need "))WarnBalance(tool);
                else message=reason;
                return;
            }
            if(S.inventory[(int)tool]==0){
                ApplyTool(tool);
                return;
            }
            ApplyTool(tool);
        }

        void RestartDirect()
        {
            if(sheet!=Sheet.Play&&sheet!=Sheet.Pause)return;
            session.Restart();
            EnterLevel();
        }
        void ApplyTool(Tool tool)
        {
            if(tool==Tool.Hint){RequestHint();return;}
            float previousShift=shift;
            var after=B;
            var trace=tool==Tool.Undo&&S.undo.Count>0?S.undo[S.undo.Count-1].returnTrace:null;
            int oldStock=S.inventory[(int)tool];
            if(!session.Use(tool,S))return;
            ResetView();
            ToolChanged(tool,oldStock);
            if(tool==Tool.Reveal){shift=previousShift;StartReveal(after);}
            if(tool==Tool.Extra)StartExtra(previousShift);
            if(tool==Tool.Undo){shift=previousShift;StartUndo(after,trace);}
            message=tool==Tool.Reveal?"Mist lifted.":tool==Tool.Extra?"One more stack is open.":"Move restored.";
        }
        async void RequestHint()
        {
            var state=S;var level=L;var snapshot=B.Copy();
            thinking=true;message="Finding a route...";dirty=true;
            try{
                var result=await Task.Run(()=>{
                    var path=HintSearch.Search(level,snapshot,out var outcome);
                    return (path,outcome);
                });
                if(!this||state!=S)return;
                if(result.outcome==HintSearch.Outcome.Exhausted){
                    ReportDeadEnd(state);return;
                }
                if(result.outcome==HintSearch.Outcome.Budget){
                    message="Search limit reached. No hint spent.";return;
                }
                if(result.path.Count==0)return;
                var move=result.path[0];
                if(session.Use(Tool.Hint,state,move.from,move.to,move.take)){
                    ToolChanged(Tool.Hint,state.inventory[(int)Tool.Hint]);
                    ShowHint(move.from,move.to,move.take);
                }else message="No route found. No hint spent.";
            }catch(Exception e){if(this)Error(e);}
            finally{thinking=false;dirty=true;}
        }
    }
}
