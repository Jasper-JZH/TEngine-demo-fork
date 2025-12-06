using System.Collections.Generic;
using TEngine;
using GameLogic.Entity;
using GameLogic.Entity.Roguelike.Components;
using GameLogic.Entity.Roguelike.Integration;
using GameLogic.Roguelike;

namespace GameLogic.Entity.Roguelike.Systems
{
    /// <summary>
    /// 伤害系统。
    /// 统一处理伤害应用逻辑，消费 DamageComponent 并调用 HealthComponent.TakeDamage。
    /// 负责发送伤害相关事件和处理死亡逻辑。
    /// </summary>
    public class DamageSystem : UpdateSystemBase
    {
        private readonly List<IEntity> _entitiesWithDamage = new List<IEntity>();

        /// <summary>
        /// 系统优先级，数值越小越先执行。
        /// 伤害系统应该在攻击系统和投射物系统之后执行，设置为250。
        /// </summary>
        public override int Priority => 250;

        /// <summary>
        /// 初始化系统。
        /// </summary>
        /// <param name="world">实体世界</param>
        public override void Initialize(EntityWorld world)
        {
            base.Initialize(world);
            
            // 获取 EventBridge 实例
            // 注意：这里假设 EventBridge 已经在 RoguelikeEntityWorldAdapter 中创建
            // 我们可以通过其他方式获取 EventBridge 实例，比如通过单例或依赖注入
            // 暂时先注释掉，后续可以通过其他方式获取
            // _eventBridge = world.GetSystem<RoguelikeEntityEventBridge>();
            Log.Info($"[DIAGNOSTIC] DamageSystem初始化时EventBridge状态: {(EventBridge != null ? "已初始化" : "为空")}");
            if (EventBridge == null)
            {
                Log.Warning("[DIAGNOSTIC] EventBridge为空，将使用直接事件发送方式");
            }
        }

        /// <summary>
        /// 每帧更新。
        /// </summary>
        /// <param name="deltaTime">帧时间间隔</param>
        public override void Update(float deltaTime)
        {
            if (World == null) return;

            _entitiesWithDamage.Clear();

            // 获取所有具有 DamageComponent 的实体
            foreach (var entity in World.GetAllEntities())
            {
                if (!entity.IsAlive) continue;

                if (entity.HasComponent<DamageComponent>())
                {
                    _entitiesWithDamage.Add(entity);
                }
            }

            // 处理伤害
            foreach (var entity in _entitiesWithDamage)
            {
                ProcessDamage(entity);
            }
        }

        /// <summary>
        /// 处理实体上的伤害。
        /// </summary>
        /// <param name="entity">目标实体</param>
        private void ProcessDamage(IEntity entity)
        {
            var damageComponent = entity.GetComponent<DamageComponent>();
            if (damageComponent == null || damageComponent.IsProcessed) return;

            var healthComponent = entity.GetComponent<HealthComponent>();
            if (healthComponent == null)
            {
                // 目标没有生命值组件，清理伤害组件
                CleanupDamageComponent(entity, damageComponent);
                return;
            }

            // 如果目标已死亡，不再处理伤害
            if (healthComponent.IsDead)
            {
                CleanupDamageComponent(entity, damageComponent);
                return;
            }

            // 计算最终伤害
            float finalDamage = damageComponent.CalculateFinalDamage();

            // 应用伤害
            int actualDamage = healthComponent.TakeDamage((int)finalDamage);

            // 标记伤害已处理
            damageComponent.IsProcessed = true;

            // 如果实际造成了伤害，发送事件
            if (actualDamage > 0)
            {
                // 暂时保留直接发送事件的方式，后续可以通过 EventBridge 统一管理
                GameEvent.Send(RoguelikeEventDefined.OnRoguelikeDamageDealt,
                    damageComponent.SourceEntityId, entity.EntityId, actualDamage);

                // 如果是暴击，发送暴击事件
                if (damageComponent.IsCritical)
                {
                    GameEvent.Send(RoguelikeEventDefined.OnRoguelikeCriticalHit,
                        damageComponent.SourceEntityId, entity.EntityId, actualDamage);
                }

                // 检查目标是否死亡
                if (healthComponent.IsDead)
                {
                    HandleEntityDeath(entity, damageComponent.SourceEntityId);
                }
            }

            // 清理伤害组件
            CleanupDamageComponent(entity, damageComponent);
        }

        /// <summary>
        /// 处理实体死亡。
        /// </summary>
        /// <param name="entity">死亡的实体</param>
        /// <param name="killerEntityId">击杀者实体ID</param>
        private void HandleEntityDeath(IEntity entity, int killerEntityId)
        {
            // 添加死亡标记
            if (!entity.HasComponent<DeadTag>())
            {
                var deadTag = MemoryPool.Acquire<DeadTag>();
                entity.AddComponent(deadTag);
            }

            // 暂时保留直接发送事件的方式，后续可以通过 EventBridge 统一管理
            // 判断实体类型并发送相应事件
            // 检查是否是敌人（有 EnemyAIComponent）
            if (entity.HasComponent<EnemyAIComponent>())
            {
                // 发送敌人死亡事件
                GameEvent.Send(RoguelikeEventDefined.OnRoguelikeEnemyDead,
                    entity.EntityId, killerEntityId);

                // [DIAGNOSTIC] 发送战斗系统的敌人击杀事件
                Log.Info($"[DIAGNOSTIC] 准备发送事件: RoguelikeCombatEventDefined.OnEnemyKilled");
                GameEvent.Send(RoguelikeCombatEventDefined.OnEnemyKilled,
                    killerEntityId, entity.EntityId);
            }
            // 检查是否是玩家（有 PlayerInputComponent）
            else if (entity.HasComponent<PlayerInputComponent>())
            {
                // 发送玩家死亡事件
                GameEvent.Send(RoguelikeEventDefined.OnRoguelikePlayerDead);
            }

            Log.Debug($"[DamageSystem] 实体 {entity.EntityId} 被实体 {killerEntityId} 击杀");
        }

        /// <summary>
        /// 清理伤害组件。
        /// </summary>
        /// <param name="entity">实体</param>
        /// <param name="damageComponent">伤害组件</param>
        private void CleanupDamageComponent(IEntity entity, DamageComponent damageComponent)
        {
            // 从实体移除伤害组件
            var removed = entity.RemoveComponent<DamageComponent>();
            if (removed != null)
            {
                // 释放到内存池
                MemoryPool.Release(removed);
            }
        }

        /// <summary>
        /// 清理系统资源。
        /// </summary>
        public override void Cleanup()
        {
            _entitiesWithDamage.Clear();
            base.Cleanup();
        }
    }
}