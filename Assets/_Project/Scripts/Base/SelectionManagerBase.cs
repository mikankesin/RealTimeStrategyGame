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
            // TODO(東)：_initialUnits を Register する
        }

        /// <summary>
        /// ユニットを一覧に加える。
        /// 最初からいるユニットは Inspector で渡し、雇用（Step 3）で増えたユニットはここから足すため。
        /// </summary>
        public virtual void Register(SelectableUnitBase unit)
        {
            // TODO(東)：null と二重登録を弾いて _units に加える
        }

        /// <summary>
        /// ユニットを一覧から外す。選ばれていたら選択からも外す。
        /// </summary>
        public virtual void Unregister(SelectableUnitBase unit)
        {
            // TODO(東)：_units と _selectedUnits から外し、選択が変わったら OnSelectionChanged を発火する
        }

        /// <summary>
        /// 番号（0〜3）のユニットを1体だけ選ぶ。1〜4キー用。
        /// その番号のユニットがいなければ何もしない（今の選択も残す）。
        /// </summary>
        public virtual void SelectByIndex(int unitIndex)
        {
            // TODO(東)：UnitIndex が一致するユニットを探して SelectSingle に渡す
        }

        /// <summary>
        /// 指定したユニットを1体だけ選ぶ。ユニットを左クリックしたとき用。
        /// </summary>
        public virtual void SelectSingle(SelectableUnitBase unit)
        {
            // TODO(東)：今の選択を外して unit だけを選び、SetSelected と OnSelectionChanged を呼ぶ
        }

        /// <summary>
        /// 登録されているユニットを全員選ぶ。Space キー用。
        /// </summary>
        public virtual void SelectAll()
        {
            // TODO(東)：_units を全部選び、SetSelected と OnSelectionChanged を呼ぶ
        }

        /// <summary>
        /// 選択をすべて外す。
        /// </summary>
        public virtual void ClearSelection()
        {
            // TODO(東)：全員の SetSelected(false) を呼び、_selectedUnits を空にして OnSelectionChanged を発火する
        }
    }
}
