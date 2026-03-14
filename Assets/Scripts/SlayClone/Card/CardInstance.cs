namespace SlayClone
{
    // 卡牌运行时实例，与 CardData 分离，支持临时改变（如费用变化、升级）
    public class CardInstance
    {
        public CardData Data { get; private set; }
        public bool IsUpgraded { get; private set; }

        // 临时属性修改（不改 ScriptableObject）
        public int CostOverride = -1;
        public int CostThisTurn = -1;

        public int ActualCost
        {
            get
            {
                if (CostThisTurn >= 0) return CostThisTurn;
                if (CostOverride >= 0) return CostOverride;
                return Data.Cost;
            }
        }

        public CardInstance(CardData data) => Data = data;

        public void Upgrade()
        {
            if (!IsUpgraded && Data.UpgradedVersion != null)
            {
                Data = Data.UpgradedVersion;
                IsUpgraded = true;
            }
        }

        public void ResetTurnCost() => CostThisTurn = -1;
    }
}
