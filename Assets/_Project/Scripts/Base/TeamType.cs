namespace RealTimeStrategyGame.Base
{
    /// <summary>
    /// どの陣営に属しているか。
    /// 味方・敵・中立（宝箱など）を同じ型で見分けるため。
    /// </summary>
    public enum TeamType
    {
        Player,
        Enemy,
        Neutral,
    }
}
