namespace RealTimeStrategyGame.Base
{
    /// <summary>
    /// 攻撃対象の種類。
    /// 自動ターゲットの優先度（攻撃してきた敵キャラ＞宝箱＞中立モンスター＞ミニオン＞拠点）を決めるときに使う。
    /// </summary>
    public enum TargetCategory
    {
        Unit,
        Chest,
        NeutralMonster,
        Minion,
        Base,
    }
}
