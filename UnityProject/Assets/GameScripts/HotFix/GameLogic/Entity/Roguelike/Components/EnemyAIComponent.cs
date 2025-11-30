using UnityEngine;
using TEngine;

namespace GameLogic.Entity.Roguelike.Components
{
    /// <summary>
    /// 敌人AI组件。
    /// 定义敌人AI行为和状态。
    /// </summary>
    public class EnemyAIComponent : ComponentBase, IMemory
    {
        private int _aiBehaviorType;
        private float _detectionRange;
        private float _attackRange;
        private float _moveSpeed;
        private int _targetEntityId;
        private int _state;

        /// <summary>
        /// AI行为类型。
        /// 0: 追踪型, 1: 巡逻型, 2: 守卫型
        /// </summary>
        public int AIBehaviorType
        {
            get => _aiBehaviorType;
            set => _aiBehaviorType = Mathf.Max(0, value);
        }

        /// <summary>
        /// 检测范围。
        /// </summary>
        public float DetectionRange
        {
            get => _detectionRange;
            set => _detectionRange = Mathf.Max(0, value);
        }

        /// <summary>
        /// 攻击范围。
        /// </summary>
        public float AttackRange
        {
            get => _attackRange;
            set => _attackRange = Mathf.Max(0, value);
        }

        /// <summary>
        /// 移动速度。
        /// </summary>
        public float MoveSpeed
        {
            get => _moveSpeed;
            set => _moveSpeed = Mathf.Max(0, value);
        }

        /// <summary>
        /// 目标实体ID。
        /// </summary>
        public int TargetEntityId
        {
            get => _targetEntityId;
            private set => _targetEntityId = value;
        }

        /// <summary>
        /// 当前状态。
        /// 0: 空闲, 1: 追踪, 2: 攻击, 3: 逃跑
        /// </summary>
        public int State
        {
            get => _state;
            private set => _state = value;
        }

        /// <summary>
        /// 设置AI状态。
        /// </summary>
        /// <param name="state">状态值</param>
        public void SetState(int state)
        {
            _state = Mathf.Max(0, state);
        }

        /// <summary>
        /// 获取AI状态。
        /// </summary>
        /// <returns>当前状态</returns>
        public int GetState()
        {
            return _state;
        }

        /// <summary>
        /// 设置目标实体。
        /// </summary>
        /// <param name="entityId">目标实体ID</param>
        public void SetTarget(int entityId)
        {
            _targetEntityId = entityId;
        }

        /// <summary>
        /// 获取目标实体ID。
        /// </summary>
        /// <returns>目标实体ID</returns>
        public int GetTarget()
        {
            return _targetEntityId;
        }

        /// <summary>
        /// 检查目标是否在检测范围内。
        /// </summary>
        /// <param name="targetPosition">目标位置</param>
        /// <param name="selfPosition">自身位置</param>
        /// <returns>是否在检测范围内</returns>
        public bool IsInDetectionRange(Vector3 targetPosition, Vector3 selfPosition)
        {
            if (_detectionRange <= 0) return false;
            
            float distance = Vector3.Distance(targetPosition, selfPosition);
            return distance <= _detectionRange;
        }

        /// <summary>
        /// 检查目标是否在攻击范围内。
        /// </summary>
        /// <param name="targetPosition">目标位置</param>
        /// <param name="selfPosition">自身位置</param>
        /// <returns>是否在攻击范围内</returns>
        public bool IsInAttackRange(Vector3 targetPosition, Vector3 selfPosition)
        {
            if (_attackRange <= 0) return false;
            
            float distance = Vector3.Distance(targetPosition, selfPosition);
            return distance <= _attackRange;
        }

        /// <summary>
        /// 清理组件数据，用于内存池回收。
        /// </summary>
        public override void Clear()
        {
            base.Clear();
            
            _aiBehaviorType = 0;
            _detectionRange = 0f;
            _attackRange = 0f;
            _moveSpeed = 0f;
            _targetEntityId = 0;
            _state = 0;
        }
    }
}