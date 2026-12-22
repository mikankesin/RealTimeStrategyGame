using System;
using UnityEngine;

namespace RealTimeStrategyGame.Base
{
    /// <summary>
    /// プレイヤーが選んで指示を出せるユニットの土台。
    /// 選択・指示・到着をイベントで知らせ、移動や見た目は別のコンポーネントが受け取る。
    /// </summary>
    public class SelectableUnitBase : MonoBehaviour
    {
        [SerializeField] private TeamType _team;
        [SerializeField] private int _unitIndex;

        private bool _isSelected;
        private bool _hasCommand;
        private UnitCommand _currentCommand;

        /// <summary>選択状態が変わったとき（true＝選ばれた）。</summary>
        public event Action<bool> OnSelectedChanged;

        /// <summary>新しい指示を受けたとき。</summary>
        public event Action<UnitCommand> OnCommandIssued;

        /// <summary>今の指示の目的地に着いたとき。</summary>
        public event Action OnArrived;

        /// <summary>陣営。</summary>
        public TeamType Team => _team;

        /// <summary>1〜4キーに対応する番号（0〜3）。</summary>
        public int UnitIndex => _unitIndex;

        /// <summary>今選ばれているか。</summary>
        public bool IsSelected => _isSelected;

        /// <summary>まだ終わっていない指示を持っているか。</summary>
        public bool HasCommand => _hasCommand;

        /// <summary>最後に受けた指示。</summary>
        public UnitCommand CurrentCommand => _currentCommand;

        /// <summary>
        /// 選択状態を変える。SelectionManagerBase から呼ぶ。
        /// 選択の管理はマネージャーに任せ、ユニットは状態とイベントだけを持つため。
        /// </summary>
        public virtual void SetSelected(bool isSelected)
        {
            if (_isSelected == isSelected) return;

            _isSelected = isSelected;
            OnSelectedChanged?.Invoke(_isSelected);
        }

        /// <summary>
        /// 指示を受ける。入力のコンポーネントから呼ぶ。
        /// 指示を受けたことをイベントで知らせ、移動や表示は購読側に任せるため。
        /// </summary>
        public virtual void IssueCommand(UnitCommand command)
        {
            _currentCommand = command;
            _hasCommand = true;
            OnCommandIssued?.Invoke(_currentCommand);
        }

        /// <summary>
        /// 目的地に着いたことを知らせる。移動のコンポーネントから呼ぶ。
        /// 移動ライン（Step 1）とAIの状態切り替え（Step 2）の両方が到着を知る必要があるため、土台で知らせる。
        /// </summary>
        public virtual void NotifyArrived()
        {
            if (!_hasCommand) return;

            _hasCommand = false;
            OnArrived?.Invoke();
        }
    }
}
