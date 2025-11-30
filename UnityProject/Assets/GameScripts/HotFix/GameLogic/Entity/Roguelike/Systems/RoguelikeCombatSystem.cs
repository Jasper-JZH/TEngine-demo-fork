using System.Collections.Generic;
using TEngine;
using UnityEngine;
using GameLogic.Entity;
using GameLogic.Entity.Roguelike.Components;

namespace GameLogic.Entity.Roguelike.Systems
{
    /// <summary>
    /// Roguelike 战斗系统。
    /// 处理战斗相关逻辑，包括攻击冷却、伤害计算等。
    /// </summary>
    public class RoguelikeCombatSystem : UpdateSystemBase
    {
        private readonly List<EntityBase> _combatEntities = new List<EntityBase>();

        public override void Initialize(EntityWorld world)
        {
            base.Initialize(world);
            // 初始化
        }

        public override void Update(float deltaTime)
        {
            _combatEntities.Clear();

            // 获取所有具有战斗组件的实体
            var allEntities = World.GetAllEntities();
            foreach (var entity in allEntities)
            {
                if (entity.HasComponent<CombatComponent>())
                {
                    _combatEntities.Add(entity as EntityBase);
                }
            }

            // 更新战斗冷却
            foreach (var entity in _combatEntities)
            {
                var combat = entity.GetComponent<CombatComponent>();
                combat?.UpdateCooldown(deltaTime);
            }
        }

        /// <summary>
        /// 执行攻击。
        /// </summary>
        /// <param name="attackerId">攻击者实体ID</param>
        /// <param name="targetId">目标实体ID</param>
        /// <returns>是否成功执行攻击</returns>
        public bool PerformAttack(int attackerId, int targetId)
        {
            var attacker = World.GetEntity(attackerId);
            var target = World.GetEntity(targetId);

            if (attacker == null || target == null) return false;

            var attackerCombat = attacker.GetComponent<CombatComponent>();
            var targetHealth = target.GetComponent<HealthComponent>();
            var targetCombat = target.GetComponent<CombatComponent>();

            if (attackerCombat == null || targetHealth == null) return false;
            if (!attackerCombat.CanAttack) return false;

            // 检查攻击范围
            var attackerTransform = attacker.GetComponent<TransformComponent>();
            var targetTransform = target.GetComponent<TransformComponent>();

            if (attackerTransform != null && targetTransform != null)
            {
                float distance = Vector3.Distance(attackerTransform.Position, targetTransform.Position);
                if (distance > attackerCombat.AttackRange)
                {
                    return false;
                }
            }

            // 计算伤害
            float targetDefense = targetCombat?.FinalDefense ?? 0f;
            float damage = attackerCombat.CalculateDamage(targetDefense, out bool isCritical);

            // 执行攻击
            attackerCombat.DoAttack();

            // 造成伤害
            int actualDamage = targetHealth.TakeDamage((int)damage);

            // 发送攻击事件
            GameEvent.Send(RoguelikeCombatEventDefined.OnAttackPerformed, attackerId, targetId, actualDamage, isCritical);

            if (targetHealth.IsDead)
            {
                GameEvent.Send(RoguelikeCombatEventDefined.OnEnemyKilled, attackerId, targetId);
            }

            return true;
        }

        /// <summary>
        /// 检查两个实体是否为敌对关系。
        /// </summary>
        /// <param name="entityA">实体A的ID</param>
        /// <param name="entityB">实体B的ID</param>
        /// <returns>是否敌对</returns>
        public bool AreHostile(int entityA, int entityB)
        {
            var a = World.GetEntity(entityA);
            var b = World.GetEntity(entityB);

            if (a == null || b == null) return false;

            var actorA = a.GetComponent<RoguelikeActorComponent>();
            var actorB = b.GetComponent<RoguelikeActorComponent>();

            if (actorA == null || actorB == null) return false;

            // 不同阵营为敌对
            return actorA.FactionId != actorB.FactionId;
        }

        /// <summary>
        /// 获取范围内的敌对实体。
        /// </summary>
        /// <param name="entityId">中心实体ID</param>
        /// <param name="range">范围</param>
        /// <returns>敌对实体列表</returns>
        public List<EntityBase> GetHostilesInRange(int entityId, float range)
        {
            var result = new List<EntityBase>();
            var entity = World.GetEntity(entityId);

            if (entity == null) return result;

            var transform = entity.GetComponent<TransformComponent>();
            if (transform == null) return result;

            var allEntities = World.GetAllEntities();
            foreach (var other in allEntities)
            {
                if (other.EntityId == entityId) continue;
                if (!AreHostile(entityId, other.EntityId)) continue;

                var otherTransform = other.GetComponent<TransformComponent>();
                if (otherTransform == null) continue;

                float distance = Vector3.Distance(transform.Position, otherTransform.Position);
                if (distance <= range)
                {
                    result.Add(other as EntityBase);
                }
            }

            return result;
        }

        /// <summary>
        /// 获取最近的敌对实体。
        /// </summary>
        /// <param name="entityId">中心实体ID</param>
        /// <param name="maxRange">最大范围</param>
        /// <returns>最近的敌对实体，如果没有则返回null</returns>
        public EntityBase GetNearestHostile(int entityId, float maxRange = float.MaxValue)
        {
            var entity = World.GetEntity(entityId);
            if (entity == null) return null;

            var transform = entity.GetComponent<TransformComponent>();
            if (transform == null) return null;

            EntityBase nearest = null;
            float nearestDistance = maxRange;

            var allEntities = World.GetAllEntities();
            foreach (var other in allEntities)
            {
                if (other.EntityId == entityId) continue;
                if (!AreHostile(entityId, other.EntityId)) continue;

                var otherTransform = other.GetComponent<TransformComponent>();
                if (otherTransform == null) continue;

                float distance = Vector3.Distance(transform.Position, otherTransform.Position);
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearest = other as EntityBase;
                }
            }

            return nearest;
        }

        public override void Cleanup()
        {
            _combatEntities.Clear();
            base.Cleanup();
        }
    }

    /// <summary>
    /// Roguelike 战斗事件定义。
    /// </summary>
    public static class RoguelikeCombatEventDefined
    {
        /// <summary>
        /// 攻击执行事件。参数：attackerId (int), targetId (int), damage (float), isCritical (bool)
        /// </summary>
        public static readonly int OnAttackPerformed = RuntimeId.ToRuntimeId("RoguelikeCombatEventDefined.OnAttackPerformed");

        /// <summary>
        /// 敌人被击杀事件。参数：killerId (int), victimId (int)
        /// </summary>
        public static readonly int OnEnemyKilled = RuntimeId.ToRuntimeId("RoguelikeCombatEventDefined.OnEnemyKilled");
    }
}