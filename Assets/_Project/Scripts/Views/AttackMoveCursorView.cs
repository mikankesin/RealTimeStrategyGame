using RealTimeStrategyGame.Controls;
using UnityEngine;

namespace RealTimeStrategyGame.Views
{
    /// <summary>
    /// アタックムーブ待ち（A を押して、地面の左クリックを待っている状態）の間だけ目印を出す仮表示。
    /// 待ち状態に気づかずに左クリックして、思わぬ指示を出してしまうのを防ぐため。
    /// </summary>
    public class AttackMoveCursorView : MonoBehaviour
    {
        [SerializeField] private PlayerCommandInput _input;

        [Tooltip("待ちの間だけ表示するもの（画面の文字や目印のオブジェクトなど）")]
        [SerializeField] private GameObject _indicator;

        private void OnEnable()
        {
            if (_input == null) return;

            _input.OnAttackMoveModeChanged += HandleAttackMoveModeChanged;
            HandleAttackMoveModeChanged(_input.IsAttackMoveMode);
        }

        private void OnDisable()
        {
            if (_input == null) return;

            _input.OnAttackMoveModeChanged -= HandleAttackMoveModeChanged;
        }

        private void HandleAttackMoveModeChanged(bool isAttackMoveMode)
        {
            if (_indicator != null)
            {
                _indicator.SetActive(isAttackMoveMode);
            }
        }
    }
}
