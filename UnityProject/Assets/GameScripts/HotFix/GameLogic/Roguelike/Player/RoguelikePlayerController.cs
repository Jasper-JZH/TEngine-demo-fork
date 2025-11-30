using TEngine;
using UnityEngine;
using GameLogic.Entity;

namespace GameLogic.Roguelike.Player
{
    /// <summary>
    /// Roguelike 玩家控制器。
    /// 负责玩家移动、血量管理和状态更新。
    /// </summary>
    public class RoguelikePlayerController : MonoBehaviour
    {
        private RoguelikeRuntimeData _runtimeData;
        private EntityBase _playerEntity;
        private bool _isInitialized;

        [Header("移动设置")]
        [SerializeField] private float _moveSpeed = 5f;

        /// <summary>
        /// 初始化玩家控制器。
        /// </summary>
        /// <param name="runtimeData">运行时数据</param>
        /// <param name="playerEntity">玩家实体</param>
        public void Initialize(RoguelikeRuntimeData runtimeData, EntityBase playerEntity)
        {
            _runtimeData = runtimeData;
            _playerEntity = playerEntity;
            _isInitialized = true;

            // 同步初始数据
            _runtimeData.PlayerPosition = transform.position;
            _runtimeData.PlayerMoveSpeed = _moveSpeed;

            Log.Info("[RoguelikePlayerController] 初始化完成");
        }

        private void Update()
        {
            if (!_isInitialized || _runtimeData == null) return;
            if (_runtimeData.IsStageFinished) return;

            HandleMovement();
            UpdateRuntimeData();
        }

        /// <summary>
        /// 处理移动输入。
        /// </summary>
        private void HandleMovement()
        {
            // TODO: 【待补充输入绑定】
            // 当前 MVP 阶段使用 Unity 默认输入系统
            float horizontal = Input.GetAxis("Horizontal");
            float vertical = Input.GetAxis("Vertical");

            Vector3 moveDirection = new Vector3(horizontal, 0f, vertical).normalized;

            if (moveDirection.magnitude > 0.1f)
            {
                // 移动
                transform.position += moveDirection * _runtimeData.PlayerMoveSpeed * Time.deltaTime;

                // 面向移动方向
                transform.forward = moveDirection;

                // 更新 Entity 的移动组件
                if (_playerEntity != null)
                {
                    var moveComponent = _playerEntity.GetComponent<MoveComponent>();
                    if (moveComponent != null)
                    {
                        moveComponent.Velocity = moveDirection * _runtimeData.PlayerMoveSpeed;
                    }
                }
            }
            else
            {
                // 停止移动时清零速度
                if (_playerEntity != null)
                {
                    var moveComponent = _playerEntity.GetComponent<MoveComponent>();
                    if (moveComponent != null)
                    {
                        moveComponent.Velocity = Vector3.zero;
                    }
                }
            }
        }

        /// <summary>
        /// 更新运行时数据。
        /// </summary>
        private void UpdateRuntimeData()
        {
            _runtimeData.PlayerPosition = transform.position;

            // 同步到 Entity 的 Transform 组件
            if (_playerEntity != null)
            {
                var transformComponent = _playerEntity.GetComponent<TransformComponent>();
                if (transformComponent != null)
                {
                    transformComponent.Position = transform.position;
                    transformComponent.Rotation = transform.rotation;
                }
            }
        }

        /// <summary>
        /// 受到伤害。
        /// </summary>
        /// <param name="damage">伤害值</param>
        public void TakeDamage(int damage)
        {
            if (!_isInitialized || _runtimeData == null) return;
            if (_runtimeData.PlayerHp <= 0) return;

            int previousHp = _runtimeData.PlayerHp;
            _runtimeData.PlayerHp -= damage;
            _runtimeData.TotalDamageTaken += damage;

            if (_runtimeData.PlayerHp < 0)
            {
                _runtimeData.PlayerHp = 0;
            }

            // 派发血量变化事件
            // TODO: 【待补充 RoguelikeBattleUI 监听事件】
            // HUD 将通过监听 OnRoguelikePlayerHpChanged 事件来刷新血量显示
            GameEvent.Send(RoguelikeEventDefined.OnRoguelikePlayerHpChanged, _runtimeData.PlayerHp, _runtimeData.PlayerMaxHp);

            Log.Debug($"[RoguelikePlayerController] 受到伤害: {damage}, 当前血量: {_runtimeData.PlayerHp}/{_runtimeData.PlayerMaxHp}");

            // 检查死亡
            if (_runtimeData.PlayerHp <= 0)
            {
                Die();
            }
        }

        /// <summary>
        /// 恢复血量。
        /// </summary>
        /// <param name="amount">恢复量</param>
        public void Heal(int amount)
        {
            if (!_isInitialized || _runtimeData == null) return;
            if (_runtimeData.PlayerHp <= 0) return;

            _runtimeData.PlayerHp += amount;
            if (_runtimeData.PlayerHp > _runtimeData.PlayerMaxHp)
            {
                _runtimeData.PlayerHp = _runtimeData.PlayerMaxHp;
            }

            // 派发血量变化事件
            GameEvent.Send(RoguelikeEventDefined.OnRoguelikePlayerHpChanged, _runtimeData.PlayerHp, _runtimeData.PlayerMaxHp);

            Log.Debug($"[RoguelikePlayerController] 恢复血量: {amount}, 当前血量: {_runtimeData.PlayerHp}/{_runtimeData.PlayerMaxHp}");
        }

        /// <summary>
        /// 玩家死亡。
        /// </summary>
        private void Die()
        {
            Log.Info("[RoguelikePlayerController] 玩家死亡");

            // 派发玩家死亡事件
            GameEvent.Send(RoguelikeEventDefined.OnRoguelikePlayerDead);
        }

        /// <summary>
        /// 设置移动速度。
        /// </summary>
        /// <param name="speed">新的移动速度</param>
        public void SetMoveSpeed(float speed)
        {
            _moveSpeed = speed;
            if (_runtimeData != null)
            {
                _runtimeData.PlayerMoveSpeed = speed;
            }
        }

        /// <summary>
        /// 获取当前位置。
        /// </summary>
        public Vector3 GetPosition()
        {
            return transform.position;
        }

        /// <summary>
        /// 清理资源。
        /// </summary>
        public void Cleanup()
        {
            _runtimeData = null;
            _playerEntity = null;
            _isInitialized = false;
        }

        private void OnDestroy()
        {
            Cleanup();
        }

        // 碰撞检测（与敌人接触时受伤）
        private void OnTriggerEnter(Collider other)
        {
            if (!_isInitialized) return;

            // 检查是否是敌人
            var enemyBehaviour = other.GetComponent<RoguelikeEnemyBehaviour>();
            if (enemyBehaviour != null && enemyBehaviour.Instance != null)
            {
                // 获取敌人配置以获取伤害值
                var config = Config.RoguelikeEnemyConfigMgr.Instance.GetEnemyConfig(enemyBehaviour.Instance.EnemyId);
                TakeDamage(config.BaseDamage);
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (!_isInitialized) return;

            // 检查是否是敌人
            var enemyBehaviour = collision.gameObject.GetComponent<RoguelikeEnemyBehaviour>();
            if (enemyBehaviour != null && enemyBehaviour.Instance != null)
            {
                // 获取敌人配置以获取伤害值
                var config = Config.RoguelikeEnemyConfigMgr.Instance.GetEnemyConfig(enemyBehaviour.Instance.EnemyId);
                TakeDamage(config.BaseDamage);
            }
        }
    }
}