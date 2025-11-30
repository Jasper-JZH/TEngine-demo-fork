using UnityEngine;
using TEngine;

namespace GameLogic.Entity.Roguelike.Components
{
    /// <summary>
    /// 自动攻击组件。
    /// 定义自动攻击属性和行为。
    /// </summary>
    public class AutoAttackComponent : ComponentBase, IMemory
    {
        private float _attackRange;
        private float _attackSpeed;
        private float _damage;
        private float _lastAttackTime;
        private int _targetEntityId;

        /// <summary>
        /// 攻击范围。
        /// </summary>
        public float AttackRange
        {
            get => _attackRange;
            set => _attackRange = Mathf.Max(0, value);
        }

        /// <summary>
        /// 攻击速度（每秒攻击次数）。
        /// </summary>
        public float AttackSpeed
        {
            get => _attackSpeed;
            set => _attackSpeed = Mathf.Max(0.1f, value);
        }

        /// <summary>
        /// 伤害值。
        /// </summary>
        public float Damage
        {
            get => _damage;
            set => _damage = Mathf.Max(0, value);
        }

        /// <summary>
        /// 上次攻击时间。
        /// </summary>
        public float LastAttackTime
        {
            get => _lastAttackTime;
            private set => _lastAttackTime = value;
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
        /// 检查是否可以攻击。
        /// </summary>
        /// <param name="currentTime">当前时间</param>
        /// <returns>是否可以攻击</returns>
        public bool CanAttack(float currentTime)
        {
            if (_attackSpeed <= 0) return false;
            
            float attackInterval = 1f / _attackSpeed;
            return currentTime - _lastAttackTime >= attackInterval;
        }

        /// <summary>
        /// 更新攻击时间。
        /// </summary>
        /// <param name="currentTime">当前时间</param>
        public void UpdateAttackTime(float currentTime)
        {
            _lastAttackTime = currentTime;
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
        /// 清理组件数据，用于内存池回收。
        /// </summary>
        public override void Clear()
        {
            base.Clear();
            
            _attackRange = 0f;
            _attackSpeed = 1f;
            _damage = 0f;
            _lastAttackTime = 0f;
            _targetEntityId = 0;
        }
    }
}