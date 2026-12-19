using UnityEngine;

namespace RealTimeStrategyGame.Base
{
    /// <summary>
    /// ユニットへの指示1回分のデータ。
    /// 入力・移動・見た目が同じ形で指示を受け渡せるように、1つの型にまとめる。
    /// </summary>
    public readonly struct UnitCommand
    {
        /// <summary>
        /// 指示を作る。
        /// 移動系の指示は targetTransform に null を渡す。
        /// </summary>
        public UnitCommand(CommandType type, Vector3 targetPosition, Transform targetTransform)
        {
            Type = type;
            TargetPosition = targetPosition;
            TargetTransform = targetTransform;
        }

        /// <summary>指示の種類。</summary>
        public CommandType Type { get; }

        /// <summary>目的地の座標。</summary>
        public Vector3 TargetPosition { get; }

        /// <summary>攻撃・回収する対象（FocusTarget のときだけ使う。ほかは null）。</summary>
        public Transform TargetTransform { get; }
    }
}
