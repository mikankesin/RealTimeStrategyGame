namespace RealTimeStrategyGame.Base
{
    /// <summary>
    /// プレイヤーがユニットに出す指示の種類。
    /// </summary>
    public enum CommandType
    {
        /// <summary>通常移動。攻撃されても目的地へ直行する。</summary>
        Move,

        /// <summary>アタックムーブ。目的地へ向かいながら、索敵範囲の敵と戦う。</summary>
        AttackMove,

        /// <summary>対象を指定して攻撃・回収する（Step 2 以降で使う）。</summary>
        FocusTarget,
    }
}
