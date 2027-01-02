using UnityEngine;

namespace Garden
{
    public sealed partial class GrovePlay
    {
        const int CoinCount=9;
        const float CoinStart=.85f,CoinSpacing=.062f,CoinFlight=.69f;
        const float FirstDeposit=CoinStart+CoinFlight;
        const float CoinEnd=FirstDeposit+(CoinCount-1)*CoinSpacing+.29f;
        static readonly Vector2 Wallet=new Vector2(296,34);
        bool Paying=>flying&&collecting&&S.settled&&!S.reducedMotion;

        // The save already contains the reward. Only animate the displayed balance.
        int WalletValue{
            get{
                if(!Paying)return S.coins;
                int landedCoins=Mathf.Clamp(1+Mathf.FloorToInt((Age-FirstDeposit)/CoinSpacing),0,CoinCount);
                return S.coins-S.reward+Mathf.RoundToInt(S.reward*landedCoins/(float)CoinCount);
            }
        }
        void DrawWallet(){
            float pulse=0;
            if(Paying){
                for(int i=0;i<CoinCount;i++){
                    float t=Mathf.Clamp01((Age-FirstDeposit-i*CoinSpacing)/.18f);
                    pulse=Mathf.Max(pulse,Mathf.Sin(t*Mathf.PI)*(1-t));
                }
            }
            float u=shortTool<0?1:Mathf.Clamp01(WarningAge/.42f);
            float offset=S.reducedMotion?0:7*Mathf.Sin(u*6*Mathf.PI)*(1-u)*(1-u);
            ui.ImageAt("HomeMoney",R(279+offset,14,99,42),shortTool<0?Color.white:Color.Lerp(Coral,Color.white,Mathf.SmoothStep(0,1,(WarningAge-.55f)/.4f)));
            Art("coin",Center(Wallet+Vector2.right*offset,29+8*pulse));
            Text(WalletValue.ToString(),R(310+offset,16,62,36),17,Pine);
        }
        void DrawCoins(){
            float elapsed=Age-CoinStart;
            if(elapsed<0)return;
            Vector2 origin=new Vector2(195,TrayTop+TrayHeight);
            for(int i=0;i<CoinCount;i++){
                float t=(elapsed-i*CoinSpacing)/CoinFlight;
                if(t<=0||t>=1)continue;
                float a=i*2.4f;
                Vector2 spread=new Vector2(Mathf.Cos(a)*58,45+Mathf.Sin(a)*32);
                float u=t*t;
                Vector2 p=Vector2.Lerp(origin,Wallet,u)+spread*(Mathf.Sin(t*Mathf.PI)*(1-t)*1.64f);
                float size=Mathf.Lerp(32,23,u)*Mathf.SmoothStep(0,1,t/.17f);
                float width=size*Mathf.Lerp(.16f,1,Mathf.Abs(Mathf.Cos(t*Mathf.PI*(2+i%2))));
                ui.ImageAt("Spark",Center(p+new Vector2(-6,12),size*.48f),new Color(1,.87f,.39f,.72f));
                Art("coin",R(p.x-width/2,p.y-size/2,width,size));
            }
            for(int j=0;j<18;j++){
                float t=(Age-FirstDeposit-(j%CoinCount)*CoinSpacing)/.28f;
                if(t<0||t>=1)continue;
                float a=j*2.4f;
                Vector2 p=Wallet+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*(11+21*(1-(1-t)*(1-t)));
                Color c=j%2==0?Gold:Color.white;c.a=1-t;
                ui.ImageAt("Spark",Center(p,15-10*t),c);
            }
        }
    }
}
