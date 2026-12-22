using RealTimeStrategyGame.Base;
using UnityEngine;

namespace RealTimeStrategyGame.Views
{
    /// <summary>
    /// 選ばれているユニットの足元に、LineRenderer で円を出す仮表示。
    /// 選択状態は OnSelectedChanged だけで受け取り、選択のロジックには触らない。
    /// ユニットの子にした「足元の高さ」のオブジェクトに、LineRenderer と一緒に付ける。
    /// </summary>
    [RequireComponent(typeof(LineRenderer))]
    public class SelectionRingView : MonoBehaviour
    {
        private const float FullCircleRadians = Mathf.PI * 2f;

        [SerializeField] private SelectableUnitBase _unit;
        [SerializeField] private float _radius = 0.7f;
        [SerializeField] private int _segmentCount = 32;
        [SerializeField] private float _lineWidth = 0.08f;
        [SerializeField] private Color _color = Color.green;

        private LineRenderer _line;

        private void Awake()
        {
            _line = GetComponent<LineRenderer>();
            if (_unit == null)
            {
                _unit = GetComponentInParent<SelectableUnitBase>();
            }

            BuildCircle();
        }

        private void OnEnable()
        {
            if (_unit == null) return;

            _unit.OnSelectedChanged += HandleSelectedChanged;
            HandleSelectedChanged(_unit.IsSelected);
        }

        private void OnDisable()
        {
            if (_unit == null) return;

            _unit.OnSelectedChanged -= HandleSelectedChanged;
        }

        private void HandleSelectedChanged(bool isSelected)
        {
            _line.enabled = isSelected;
        }

        private void BuildCircle()
        {
            _line.useWorldSpace = false;
            _line.loop = true;
            _line.startWidth = _lineWidth;
            _line.endWidth = _lineWidth;
            _line.startColor = _color;
            _line.endColor = _color;
            _line.positionCount = _segmentCount;

            for (int i = 0; i < _segmentCount; i++)
            {
                float angle = FullCircleRadians * i / _segmentCount;
                _line.SetPosition(i, new Vector3(Mathf.Cos(angle) * _radius, 0f, Mathf.Sin(angle) * _radius));
            }
        }
    }
}
