using UnityEngine;

namespace Garden
{
    public sealed partial class GrovePlay
    {
        int shortTool=-1;
        float warningStart;
        RunState purchaseState;
        float WarningAge=>Time.unscaledTime-warningStart;
        static readonly Color Coral=new Color32(190,61,42,255);

        void WarnBalance(Tool tool){
            if(shortTool<0||WarningAge>.35f)Sound(Cue.Miss);
            shortTool=(int)tool;
            warningStart=Time.unscaledTime;
            dirty=true;
        }
        void BalanceNotice(Rect card){
            int price=session.Price((Tool)shortTool).price;
            int need=price-S.coins;
            Face(card,Coral);
            Box(R(card.x+2,card.y+2,card.width-4,card.height-4),Cream);
            Art("coin",R(card.x+13,card.y+12,34,34));
            Text("Not enough coins",R(card.x+50,card.y+4,296,25),18,Coral);
            Text($"{ToolNames[shortTool]} costs {price}. You need {need} more.",R(card.x+49,card.y+29,298,23),14,Pine);
        }
        void CancelSpend(){
            sheet=previous;purchaseState=null;buttons.Clear();dirty=true;
        }
        void ConfirmSpend(){
            if(sheet!=Sheet.Purchase)return;
            bool current=purchaseState==S;
            CancelSpend();
            if(current&&session.Restriction(purchase)==null)ApplyTool(purchase);
        }
        void SpendPanel(){
            float y=H/2-153;
            Art("PausePanel",R(28,y,334,306));
            Art(ToolIcons[(int)purchase],R(149,y-42,92,92));
            Text("Use "+ToolNames[(int)purchase]+"?",R(34,y+57,322,40),27,Pine);
            int price=session.Price(purchase).price;
            Text($"Balance after use: {S.coins-price} coins",R(40,y+105,310,29),16,Muted);
            var pay=R(67,y+147,256,71);
            Art("HomePlay",pay);
            Art("coin",R(105,pay.y+16,31,31));
            Text($"Spend {price}",R(138,pay.y+6,141,52),22,Color.white);
            buttons.Add((pay,ConfirmSpend));
            var cancel=R(67,y+226,256,54);
            Text("Cancel",cancel,19,Pine);
            buttons.Add((cancel,CancelSpend));
            Art("PauseClose",R(319,y-6,44,44));
            buttons.Add((R(319,y-6,44,44),CancelSpend));
        }
    }
}
