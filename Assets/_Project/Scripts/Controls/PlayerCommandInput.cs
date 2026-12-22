using System;
using RealTimeStrategyGame.Base;
using UnityEngine;
using UnityEngine.InputSystem;

namespace RealTimeStrategyGame.Controls
{
    /// <summary>
    /// プレイヤーの入力を受けて、選択の切り替えと指示を出すコンポーネント。
    /// 入力をここ1か所に集め、選択は SelectionManagerBase、移動は各ユニットのイベント購読側に任せる。
    /// </summary>
    public class PlayerCommandInput : MonoBehaviour
    {
        private const string ActionMapName = "Rts";
        private const string PointActionName = "Point";
        private const string SelectActionName = "Select";
        private const string CommandActionName = "Command";
        private const string SelectAllActionName = "SelectAll";
        private const string AttackMoveModeActionName = "AttackMoveMode";
        private const string CancelActionName = "Cancel";

        private static readonly string[] SelectUnitActionNames =
        {
            "SelectUnit1",
            "SelectUnit2",
            "SelectUnit3",
            "SelectUnit4",
        };

        [SerializeField] private InputActionAsset _actions;
        [SerializeField] private SelectionManagerBase _selectionManager;
        [SerializeField] private Camera _cam;
        [SerializeField] private LayerMask _groundLayer;
        [SerializeField] private LayerMask _unitLayer;
        [SerializeField] private float _maxRayDistance = 500f;

        private InputActionMap _map;
        private InputAction _pointAction;
        private InputAction _selectAction;
        private InputAction _commandAction;
        private InputAction _selectAllAction;
        private InputAction _attackMoveModeAction;
        private InputAction _cancelAction;
        private InputAction[] _selectUnitActions;
        private bool _isAttackMoveMode;

        /// <summary>アタックムーブ待ち（A を押して、地面の左クリックを待っている状態）が変わったとき。</summary>
        public event Action<bool> OnAttackMoveModeChanged;

        /// <summary>アタックムーブ待ちの状態か。</summary>
        public bool IsAttackMoveMode => _isAttackMoveMode;

        private void Awake()
        {
            if (_actions == null || _selectionManager == null)
            {
                Debug.LogError("PlayerCommandInput：Actions（RtsControls）と Selection Manager を設定してください。", this);
                return;
            }

            if (_cam == null)
            {
                _cam = Camera.main;
            }

            _map = _actions.FindActionMap(ActionMapName, true);
            _pointAction = _map.FindAction(PointActionName, true);
            _selectAction = _map.FindAction(SelectActionName, true);
            _commandAction = _map.FindAction(CommandActionName, true);
            _selectAllAction = _map.FindAction(SelectAllActionName, true);
            _attackMoveModeAction = _map.FindAction(AttackMoveModeActionName, true);
            _cancelAction = _map.FindAction(CancelActionName, true);

            _selectUnitActions = new InputAction[SelectUnitActionNames.Length];
            for (int i = 0; i < SelectUnitActionNames.Length; i++)
            {
                _selectUnitActions[i] = _map.FindAction(SelectUnitActionNames[i], true);
            }
        }

        private void OnEnable()
        {
            if (_map == null) return;

            _selectAction.performed += HandleSelectPerformed;
            _commandAction.performed += HandleCommandPerformed;
            _selectAllAction.performed += HandleSelectAllPerformed;
            _attackMoveModeAction.performed += HandleAttackMoveModePerformed;
            _cancelAction.performed += HandleCancelPerformed;
            foreach (InputAction action in _selectUnitActions)
            {
                action.performed += HandleSelectUnitPerformed;
            }

            _map.Enable();
        }

        private void OnDisable()
        {
            if (_map == null) return;

            _selectAction.performed -= HandleSelectPerformed;
            _commandAction.performed -= HandleCommandPerformed;
            _selectAllAction.performed -= HandleSelectAllPerformed;
            _attackMoveModeAction.performed -= HandleAttackMoveModePerformed;
            _cancelAction.performed -= HandleCancelPerformed;
            foreach (InputAction action in _selectUnitActions)
            {
                action.performed -= HandleSelectUnitPerformed;
            }

            _map.Disable();
            SetAttackMoveMode(false);
        }

        private void HandleSelectPerformed(InputAction.CallbackContext context)
        {
            if (_isAttackMoveMode)
            {
                // 地面以外をクリックしたときは、待ち状態のまま次のクリックを待つ
                if (TryGetGroundPoint(out Vector3 point))
                {
                    IssueToSelectedUnits(CommandType.AttackMove, point);
                    SetAttackMoveMode(false);
                }
                return;
            }

            if (TryGetPlayerUnitUnderPointer(out SelectableUnitBase unit))
            {
                _selectionManager.SelectSingle(unit);
            }
        }

        private void HandleCommandPerformed(InputAction.CallbackContext context)
        {
            // アタックムーブ待ちの右クリックは「取り消し」
            if (_isAttackMoveMode)
            {
                SetAttackMoveMode(false);
                return;
            }

            if (TryGetGroundPoint(out Vector3 point))
            {
                IssueToSelectedUnits(CommandType.Move, point);
            }
        }

        private void HandleSelectUnitPerformed(InputAction.CallbackContext context)
        {
            int unitIndex = Array.IndexOf(_selectUnitActions, context.action);
            if (unitIndex < 0) return;

            _selectionManager.SelectByIndex(unitIndex);
        }

        private void HandleSelectAllPerformed(InputAction.CallbackContext context)
        {
            _selectionManager.SelectAll();
        }

        private void HandleAttackMoveModePerformed(InputAction.CallbackContext context)
        {
            // 誰も選んでいないときは、指示を出す相手がいないので待ち状態にしない
            if (_selectionManager.SelectedUnits.Count == 0) return;

            SetAttackMoveMode(true);
        }

        private void HandleCancelPerformed(InputAction.CallbackContext context)
        {
            SetAttackMoveMode(false);
        }

        private void IssueToSelectedUnits(CommandType type, Vector3 point)
        {
            var command = new UnitCommand(type, point, null);
            foreach (SelectableUnitBase unit in _selectionManager.SelectedUnits)
            {
                if (unit != null)
                {
                    unit.IssueCommand(command);
                }
            }
        }

        private bool TryGetGroundPoint(out Vector3 point)
        {
            point = Vector3.zero;
            if (!TryRaycastFromPointer(_groundLayer, out RaycastHit hit)) return false;

            point = hit.point;
            return true;
        }

        private bool TryGetPlayerUnitUnderPointer(out SelectableUnitBase unit)
        {
            unit = null;
            if (!TryRaycastFromPointer(_unitLayer, out RaycastHit hit)) return false;

            unit = hit.collider.GetComponentInParent<SelectableUnitBase>();
            return unit != null && unit.Team == TeamType.Player;
        }

        private bool TryRaycastFromPointer(LayerMask layerMask, out RaycastHit hit)
        {
            hit = default;
            if (_cam == null) return false;

            Ray ray = _cam.ScreenPointToRay(_pointAction.ReadValue<Vector2>());
            return Physics.Raycast(ray, out hit, _maxRayDistance, layerMask, QueryTriggerInteraction.Ignore);
        }

        private void SetAttackMoveMode(bool isAttackMoveMode)
        {
            if (_isAttackMoveMode == isAttackMoveMode) return;

            _isAttackMoveMode = isAttackMoveMode;
            OnAttackMoveModeChanged?.Invoke(_isAttackMoveMode);
        }
    }
}
