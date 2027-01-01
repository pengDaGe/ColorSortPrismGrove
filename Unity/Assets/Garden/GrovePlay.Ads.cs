namespace Garden
{
    // Reserved extension point for a future monetization module.
    // The current release has no ad SDK, ad network calls, consent flow, or ad UI.
    public sealed partial class GrovePlay
    {
        bool adShowing;

        void InitAds() { }
        void UpdateAds() { }
        void OnWin() { }
        void NextStage(int stage)
        {
            if(session.Last){chapter=CurrentGarden;sheet=Sheet.End;return;}
            Advance(stage);
        }
        void Advance(int stage)
        {
            if(!session.Continue(stage))return;
            ResetView();
        }
        void RewardButton(float y) { }

        void PrivacyPanel(float y)
        {
            Text("Privacy",R(43,y+24,304,42),24,Pine);
            Text("Offline saves. No account required.\nThis release contains no advertising.",R(44,y+70,302,76),15,Muted,false);
            Button(R(54,y+329,282,45),"Back",()=>sheet=privacyBack);
        }
    }
}
