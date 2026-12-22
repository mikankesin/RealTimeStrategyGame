using RealTimeStrategyGame.Base;
using UnityEngine;
using UnityEngine.AI;

namespace RealTimeStrategyGame.Movement
{
    /// <summary>
    /// ユニットが受けた指示を見て、NavMeshAgent で目的地まで動かすコンポーネント。
    /// 着いたら SelectableUnitBase.NotifyArrived で知らせる。
    /// 移動速度・回転速度・停止距離は、同じオブジェクトの NavMeshAgent の Inspector で変える。
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public class NavMeshUnitMover : MonoBehaviour
    {
        [SerializeField] private SelectableUnitBase _unit;

        [Tooltip("残りの距離が「停止距離＋この値」以下になったら到着とする")]
        [SerializeField] private float _arrivalDistance = 0.3f;

        [Tooltip("同じ地点に何体かで向かったとき、目的地からこの距離以内で止まっていれば到着とする")]
        [SerializeField] private float _crowdArrivalRadius = 1.5f;

        [Tooltip("この速さより遅ければ「止まっている」とみなす")]
        [SerializeField] private float _stuckSpeed = 0.1f;

        [Tooltip("この秒数止まっていたら、押し合いで進めないとみなして到着にする")]
        [SerializeField] private float _stuckSeconds = 0.5f;

        [Tooltip("クリックした地点から、この距離以内で NavMesh 上の一番近い点を探す")]
        [SerializeField] private float _sampleMaxDistance = 2f;

        private NavMeshAgent _agent;
        private bool _isMoving;
        private float _stuckTimer;

        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
            if (_unit == null)
            {
                _unit = GetComponent<SelectableUnitBase>();
            }
        }

        private void OnEnable()
        {
            if (_unit == null) return;

            _unit.OnCommandIssued += HandleCommandIssued;
        }

        private void Update()
        {
            if (!_isMoving) return;
            if (_agent.pathPending) return;

            if (CheckArrived())
            {
                Arrive();
            }
        }

        private void OnDisable()
        {
            if (_unit != null)
            {
                _unit.OnCommandIssued -= HandleCommandIssued;
            }

            _isMoving = false;
            if (_agent != null && _agent.isOnNavMesh)
            {
                _agent.ResetPath();
            }
        }

        private void HandleCommandIssued(UnitCommand command)
        {
            // FocusTarget（対象の攻撃・回収）は Step 2 で扱う
            if (command.Type != CommandType.Move && command.Type != CommandType.AttackMove) return;

            if (!_agent.isOnNavMesh)
            {
                Debug.LogWarning($"{name} が NavMesh の上にいないので動けません。NavMesh をベイクしたか確認してください。", this);
                return;
            }

            Vector3 destination = command.TargetPosition;
            if (NavMesh.SamplePosition(destination, out NavMeshHit navMeshHit, _sampleMaxDistance, NavMesh.AllAreas))
            {
                destination = navMeshHit.position;
            }

            if (!_agent.SetDestination(destination))
            {
                // 行ける場所がないときは、指示を終わらせて移動ラインを消す
                _unit.NotifyArrived();
                return;
            }

            _isMoving = true;
            _stuckTimer = 0f;
        }

        private bool CheckArrived()
        {
            if (_agent.pathStatus == NavMeshPathStatus.PathInvalid) return true;

            float remainingDistance = _agent.remainingDistance;
            if (remainingDistance <= _agent.stoppingDistance + _arrivalDistance) return true;

            // 押し合いや、途中までしか行けない道（PathPartial）で止まったままになるのを防ぐ
            bool isNearEnough = remainingDistance <= _crowdArrivalRadius
                || _agent.pathStatus == NavMeshPathStatus.PathPartial;
            bool isStopped = _agent.velocity.sqrMagnitude <= _stuckSpeed * _stuckSpeed;
            if (!isNearEnough || !isStopped)
            {
                _stuckTimer = 0f;
                return false;
            }

            _stuckTimer += Time.deltaTime;
            return _stuckTimer >= _stuckSeconds;
        }

        private void Arrive()
        {
            _isMoving = false;
            _agent.ResetPath();
            _unit.NotifyArrived();
        }
    }
}
