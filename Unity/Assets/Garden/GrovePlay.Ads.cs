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
        void RewardButton(float y) { }

    }
}
