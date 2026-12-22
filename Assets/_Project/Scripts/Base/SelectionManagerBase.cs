using System;
using System.Collections.Generic;
using UnityEngine;

namespace RealTimeStrategyGame.Base
{
    /// <summary>
    /// 味方ユニットの一覧と、選んでいるユニットを管理する土台。
    /// 選択の切り替えをここに集め、入力や見た目のコンポーネントは結果だけを受け取る。
    /// </summary>
    public class SelectionManagerBase : MonoBehaviour
    {
        [SerializeField] private List<SelectableUnitBase> _initialUnits = new List<SelectableUnitBase>();

        private readonly List<SelectableUnitBase> _units = new List<SelectableUnitBase>();
        private readonly List<SelectableUnitBase> _selectedUnits = new List<SelectableUnitBase>();

        /// <summary>選んでいるユニットが変わったとき。</summary>
        public event Action<IReadOnlyList<SelectableUnitBase>> OnSelectionChanged;

        /// <summary>登録されている味方ユニットの一覧。</summary>
        public IReadOnlyList<SelectableUnitBase> Units => _units;

        /// <summary>今選んでいるユニットの一覧。</summary>
        public IReadOnlyList<SelectableUnitBase> SelectedUnits => _selectedUnits;

        private void Awake()
        {
            foreach (SelectableUnitBase unit in _initialUnits)
            {
                Register(unit);
            }
        }

        /// <summary>
        /// ユニットを一覧に加える。
        /// 最初からいるユニットは Inspector で渡し、雇用（Step 3）で増えたユニットはここから足すため。
        /// </summary>
        public virtual void Register(SelectableUnitBase unit)
        {
            if (unit == null) return;
            if (_units.Contains(unit)) return;

            _units.Add(unit);
        }

        /// <summary>
        /// ユニットを一覧から外す。選ばれていたら選択からも外す。
        /// </summary>
        public virtual void Unregister(SelectableUnitBase unit)
        {
            if (unit == null) return;

            _units.Remove(unit);

            if (_selectedUnits.Remove(unit))
            {
                unit.SetSelected(false);
                NotifySelectionChanged();
            }
        }

        /// <summary>
        /// 番号（0〜3）のユニットを1体だけ選ぶ。1〜4キー用。
        /// その番号のユニットがいなければ何もしない（今の選択も残す）。
        /// </summary>
        public virtual void SelectByIndex(int unitIndex)
        {
            foreach (SelectableUnitBase unit in _units)
            {
                if (unit != null && unit.UnitIndex == unitIndex)
                {
                    SelectSingle(unit);
                    return;
                }
            }
        }

        /// <summary>
        /// 指定したユニットを1体だけ選ぶ。ユニットを左クリックしたとき用。
        /// 登録されていないユニット（敵など）は選ばない。
        /// </summary>
        public virtual void SelectSingle(SelectableUnitBase unit)
        {
            if (unit == null) return;
            if (!_units.Contains(unit)) return;

            DeselectAllWithoutNotify();
            AddToSelection(unit);
            NotifySelectionChanged();
        }

        /// <summary>
        /// 登録されているユニットを全員選ぶ。Space キー用。
        /// </summary>
        public virtual void SelectAll()
        {
            DeselectAllWithoutNotify();

            foreach (SelectableUnitBase unit in _units)
            {
                AddToSelection(unit);
            }

            NotifySelectionChanged();
        }

        /// <summary>
        /// 選択をすべて外す。
        /// </summary>
        public virtual void ClearSelection()
        {
            DeselectAllWithoutNotify();
            NotifySelectionChanged();
        }

        private void AddToSelection(SelectableUnitBase unit)
        {
            if (unit == null) return;

            _selectedUnits.Add(unit);
            unit.SetSelected(true);
        }

        private void DeselectAllWithoutNotify()
        {
            foreach (SelectableUnitBase unit in _selectedUnits)
            {
                if (unit != null)
                {
                    unit.SetSelected(false);
                }
            }

            _selectedUnits.Clear();
        }

        private void NotifySelectionChanged()
        {
            OnSelectionChanged?.Invoke(_selectedUnits);
        }
    }
}
