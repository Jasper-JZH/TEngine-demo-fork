    
using System.Collections.Generic;
using UnityEngine;
using TEngine;
using GameLogic.Entity.Roguelike.Components;
using GameLogic.Roguelike;
using GameLogic.Entity;

namespace GameLogic.Entity.Core.Systems
{
    /// <summary>
    /// 自动攻击系统。
    /// 处理实体的自动攻击逻辑，包括目标选择和攻击执行。
    /// </summary>
    public class AutoAttackSystem : UpdateSystemBase
    {
        private readonly List<IEntity> _attackerEntities = new List<IEntity>();
        /// <summary>
        /// 系统优先级，数值越小越先执行。
        /// 自动攻击系统应该在输入系统之后、移动系统之前执行，默认设置为100。
        /// </summary>
        public override int Priority => 100;

        /// <summary>
        /// 每帧更新。
        /// </summary>
        /// <param name="deltaTime">帧时间间隔</param>
        public override void Update(float deltaTime)
        {
            if (World == null) return;
            
            _attackerEntities.Clear();

            // 获取所有具有AutoAttackComponent和TransformComponent的实体
            foreach (var entity in World.GetAllEntities())
            {
                if (!entity.IsAlive) continue;
                
                if (entity.HasComponent<AutoAttackComponent>() && 
                    entity.HasComponent<TransformComponent>())
                {
                    _attackerEntities.Add(entity);
                }
            }

            // 处理自动攻击
            foreach (var entity in _attackerEntities)
            {
                ProcessAutoAttack(entity, deltaTime);
            }
        }

        /// <summary>
        /// 处理自动攻击。
        /// </summary>
        /// <param name="entity">攻击者实体</param>
        /// <param name="deltaTime">帧时间间隔</param>
        private void ProcessAutoAttack(IEntity entity, float deltaTime)
        {
            var autoAttack = entity.GetComponent<AutoAttackComponent>();
            var transform = entity.GetComponent<TransformComponent>();

            if (autoAttack == null || transform == null) return;

            // 获取当前时间
            float currentTime = Time.time;

            // 检查是否可以攻击
            if (autoAttack.CanAttack(currentTime))
            {
                // 获取或寻找目标
                int targetId = autoAttack.GetTarget();
                if (targetId == 0 || !IsTargetValid(targetId))
                {
                    targetId = FindNearestTarget(entity, autoAttack.AttackRange);
                    if (targetId != 0)
                    {
                        autoAttack.SetTarget(targetId);
                    }
                }

                // 如果有有效目标，执行攻击
                if (targetId != 0)
                {
                    ExecuteAttack(entity, targetId);
                    autoAttack.UpdateAttackTime(currentTime);
                }
            }
        }

        /// <summary>
        /// 检查目标是否有效。
        /// </summary>
        /// <param name="targetId">目标实体ID</param>
        /// <returns>目标是否有效</returns>
        private bool IsTargetValid(int targetId)
        {
            var target = World.GetEntity(targetId);
            return target != null && target.IsAlive && target.HasComponent<HealthComponent>();
        }

        /// <summary>
        /// 寻找最近的目标。
        /// </summary>
        /// <param name="attacker">攻击者实体</param>
        /// <param name="attackRange">攻击范围</param>
        /// <returns>目标实体ID，如果没有找到则返回0</returns>
        private int FindNearestTarget(IEntity attacker, float attackRange)
        {
            var attackerTransform = attacker.GetComponent<TransformComponent>();
            if (attackerTransform == null) return 0;

            Vector3 attackerPosition = attackerTransform.Position;
            int nearestTargetId = 0;
            float nearestDistance = float.MaxValue;

            // 遍历所有实体，寻找最近的目标
            foreach (var entity in World.GetAllEntities())
            {
                if (!entity.IsAlive) continue;
                
                // 跳过自己
                if (entity.EntityId == attacker.EntityId) continue;
                
                // 只考虑具有HealthComponent的实体
                if (!entity.HasComponent<HealthComponent>()) continue;
                
                var targetTransform = entity.GetComponent<TransformComponent>();
                if (targetTransform == null) continue;
                
                // 计算距离
                float distance = Vector3.Distance(attackerPosition, targetTransform.Position);
                
                // 检查是否在攻击范围内且比之前找到的目标更近
                if (distance <= attackRange && distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearestTargetId = entity.EntityId;
                }
            }

            return nearestTargetId;
        }

        /// <summary>
        /// 执行攻击。
        /// </summary>
        /// <param name="attacker">攻击者实体</param>
        /// <param name="targetId">目标实体ID</param>
        private void ExecuteAttack(IEntity attacker, int targetId)
        {
            var target = World.GetEntity(targetId);
            if (target == null) return;

            var autoAttack = attacker.GetComponent<AutoAttackComponent>();
            var attackerTransform = attacker.GetComponent<TransformComponent>();
            var targetTransform = target.GetComponent<TransformComponent>();
            var targetHealth = target.GetComponent<HealthComponent>();

            if (autoAttack == null || attackerTransform == null || 
                targetTransform == null || targetHealth == null) return;

            // 计算伤害
            float damage = autoAttack.Damage;

            // 应用伤害
            int actualDamage = targetHealth.TakeDamage((int)damage);

            // 如果伤害大于0，发送伤害事件
            if (actualDamage > 0)
            {
                // 发送伤害事件
                GameEvent.Send(RoguelikeEventDefined.OnRoguelikeDamageDealt, 
                    attacker.EntityId, targetId, actualDamage);

                // 检查目标是否死亡
                if (targetHealth.IsDead)
                {
                    // 添加死亡标记
                    target.AddComponent(MemoryPool.Acquire<DeadTag>());
                   
                    // 发送敌人死亡事件
                    GameEvent.Send(RoguelikeEventDefined.OnRoguelikeEnemyDead,
                        target.EntityId, attacker.EntityId);
                }
            }
        }

        /// <summary>
        /// 清理系统资源。
        /// </summary>
        public override void Cleanup()
        {
            _attackerEntities.Clear();
            base.Cleanup();
        }
    }
}
