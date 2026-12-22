using RealTimeStrategyGame.Base;
using UnityEngine;

namespace RealTimeStrategyGame.Views
{
    /// <summary>
    /// ユニットから目的地までの線と、目的地のマーカーを出す仮表示。
    /// 指示（OnCommandIssued）で出し、到着（OnArrived）で消す。
    /// 通常移動とアタックムーブで色を分け、どちらの指示を出したか目で確かめられるようにする。
    /// </summary>
    public class MovePathView : MonoBehaviour
    {
        private const int LinePointCount = 2;
        private const int LineStartIndex = 0;
        private const int LineEndIndex = 1;

        // URP の Lit / Unlit シェーダーの色の名前
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        [SerializeField] private SelectableUnitBase _unit;
        [SerializeField] private LineRenderer _line;
        [SerializeField] private Transform _marker;
        [SerializeField] private Renderer _markerRenderer;
        [SerializeField] private Color _moveColor = Color.cyan;
        [SerializeField] private Color _attackMoveColor = new Color(1f, 0.5f, 0f);
        [SerializeField] private float _lineWidth = 0.05f;

        [Tooltip("線とマーカーを地面から浮かせる高さ（地面にめり込んで見えなくなるのを防ぐ）")]
        [SerializeField] private float _heightOffset = 0.05f;

        private MaterialPropertyBlock _propertyBlock;
        private Vector3 _targetPosition;
        private bool _isShowing;

        private void Awake()
        {
            if (_unit == null)
            {
                _unit = GetComponentInParent<SelectableUnitBase>();
            }

            _propertyBlock = new MaterialPropertyBlock();

            if (_line != null)
            {
                _line.useWorldSpace = true;
                _line.positionCount = LinePointCount;
                _line.startWidth = _lineWidth;
                _line.endWidth = _lineWidth;
            }
        }

        private void OnEnable()
        {
            if (_unit == null) return;

            _unit.OnCommandIssued += HandleCommandIssued;
            _unit.OnArrived += HandleArrived;

            if (_unit.HasCommand)
            {
                HandleCommandIssued(_unit.CurrentCommand);
            }
            else
            {
                Hide();
            }
        }

        private void LateUpdate()
        {
            if (!_isShowing) return;

            UpdatePositions();
        }

        private void OnDisable()
        {
            if (_unit != null)
            {
                _unit.OnCommandIssued -= HandleCommandIssued;
                _unit.OnArrived -= HandleArrived;
            }

            Hide();
        }

        private void HandleCommandIssued(UnitCommand command)
        {
            if (command.Type != CommandType.Move && command.Type != CommandType.AttackMove)
            {
                Hide();
                return;
            }

            Color color = command.Type == CommandType.AttackMove ? _attackMoveColor : _moveColor;
            Show(command.TargetPosition, color);
        }

        private void HandleArrived()
        {
            Hide();
        }

        private void Show(Vector3 targetPosition, Color color)
        {
            _targetPosition = targetPosition;
            _isShowing = true;

            if (_line != null)
            {
                _line.startColor = color;
                _line.endColor = color;
                _line.enabled = true;
            }

            if (_markerRenderer != null)
            {
                _markerRenderer.GetPropertyBlock(_propertyBlock);
                _propertyBlock.SetColor(BaseColorId, color);
                _markerRenderer.SetPropertyBlock(_propertyBlock);
            }

            if (_marker != null)
            {
                _marker.gameObject.SetActive(true);
            }

            UpdatePositions();
        }

        private void Hide()
        {
            _isShowing = false;

            if (_line != null)
            {
                _line.enabled = false;
            }

            if (_marker != null)
            {
                _marker.gameObject.SetActive(false);
            }
        }

        private void UpdatePositions()
        {
            Vector3 offset = Vector3.up * _heightOffset;
            Vector3 targetPoint = _targetPosition + offset;

            if (_line != null)
            {
                Vector3 unitPosition = _unit.transform.position;
                Vector3 startPoint = new Vector3(unitPosition.x, _targetPosition.y, unitPosition.z) + offset;
                _line.SetPosition(LineStartIndex, startPoint);
                _line.SetPosition(LineEndIndex, targetPoint);
            }

            // マーカーはユニットの子なので、毎フレーム目的地に置き直してユニットについて行かないようにする
            if (_marker != null)
            {
                _marker.position = targetPoint;
            }
        }
    }
}
