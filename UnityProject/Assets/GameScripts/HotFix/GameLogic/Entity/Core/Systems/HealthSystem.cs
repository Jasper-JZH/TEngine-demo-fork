using System.Collections.Generic;
using TEngine;

namespace GameLogic.Entity
{
    /// <summary>
    /// 生命值系统。
    /// 处理所有具有 HealthComponent 的实体的生命值逻辑。
    /// </summary>
    public class HealthSystem : SystemBase
    {
        private readonly List<EntityBase> _healthEntities = new List<EntityBase>();
        private readonly List<EntityBase> _deadEntities = new List<EntityBase>();

        public override void OnInit()
        {
            // 初始化
        }

        public override void OnUpdate(float deltaTime)
        {
            _healthEntities.Clear();
            _deadEntities.Clear();

            // 获取所有具有生命值组件的实体
            var allEntities = World.GetAllEntities();
            foreach (var entity in allEntities)
            {
                if (entity.HasComponent<HealthComponent>())
                {
                    _healthEntities.Add(entity);
                }
            }

            // 处理生命值逻辑
            foreach (var entity in _healthEntities)
            {
                ProcessHealth(entity, deltaTime);
            }

            // 处理死亡实体
            foreach (var entity in _deadEntities)
            {
                OnEntityDeath(entity);
            }
        }

        private void ProcessHealth(EntityBase entity, float deltaTime)
        {
            var health = entity.GetComponent<HealthComponent>();
            if (health == null) return;

            // 处理无敌时间
            if (health.IsInvincible)
            {
                health.TickInvincibility(deltaTime);
            }

            // 检查死亡
            if (health.IsDead && !_deadEntities.Contains(entity))
            {
                _deadEntities.Add(entity);
            }
        }

        private void OnEntityDeath(EntityBase entity)
        {
            // 发送实体死亡事件
            GameEvent.Send(EntityEventDefined.OnEntityDeath, entity.EntityId);

            // 标记实体为待销毁
            // 实际销毁由 EntityWorld 在下一帧处理
            entity.MarkForDestroy();
        }

        /// <summary>
        /// 对实体造成伤害。
        /// </summary>
        /// <param name="entityId">实体ID</param>
        /// <param name="damage">伤害值</param>
        /// <param name="attackerId">攻击者ID（可选）</param>
        /// <returns>实际造成的伤害</returns>
        public float DealDamage(int entityId, float damage, int attackerId = 0)
        {
            var entity = World.GetEntity(entityId);
            if (entity == null) return 0f;

            var health = entity.GetComponent<HealthComponent>();
            if (health == null) return 0f;

            float actualDamage = health.TakeDamage(damage);

            if (actualDamage > 0f)
            {
                // 发送伤害事件
                GameEvent.Send(EntityEventDefined.OnEntityDamaged, entityId, actualDamage, attackerId);
            }

            return actualDamage;
        }

        /// <summary>
        /// 治疗实体。
        /// </summary>
        /// <param name="entityId">实体ID</param>
        /// <param name="amount">治疗量</param>
        /// <param name="healerId">治疗者ID（可选）</param>
        /// <returns>实际治疗量</returns>
        public float Heal(int entityId, float amount, int healerId = 0)
        {
            var entity = World.GetEntity(entityId);
            if (entity == null) return 0f;

            var health = entity.GetComponent<HealthComponent>();
            if (health == null) return 0f;

            float actualHeal = health.Heal(amount);

            if (actualHeal > 0f)
            {
                // 发送治疗事件
                GameEvent.Send(EntityEventDefined.OnEntityHealed, entityId, actualHeal, healerId);
            }

            return actualHeal;
        }

        public override void OnDestroy()
        {
            _healthEntities.Clear();
            _deadEntities.Clear();
        }
    }

    /// <summary>
    /// 实体系统事件定义。
    /// </summary>
    public static class EntityEventDefined
    {
        /// <summary>
        /// 实体死亡事件。参数：entityId (int)
        /// </summary>
        public static readonly int OnEntityDeath = RuntimeId.ToRuntimeId("EntityEventDefined.OnEntityDeath");

        /// <summary>
        /// 实体受伤事件。参数：entityId (int), damage (float), attackerId (int)
        /// </summary>
        public static readonly int OnEntityDamaged = RuntimeId.ToRuntimeId("EntityEventDefined.OnEntityDamaged");

        /// <summary>
        /// 实体治疗事件。参数：entityId (int), healAmount (float), healerId (int)
        /// </summary>
        public static readonly int OnEntityHealed = RuntimeId.ToRuntimeId("EntityEventDefined.OnEntityHealed");

        /// <summary>
        /// 实体创建事件。参数：entityId (int)
        /// </summary>
        public static readonly int OnEntityCreated = RuntimeId.ToRuntimeId("EntityEventDefined.OnEntityCreated");

        /// <summary>
        /// 实体销毁事件。参数：entityId (int)
        /// </summary>
        public static readonly int OnEntityDestroyed = RuntimeId.ToRuntimeId("EntityEventDefined.OnEntityDestroyed");
    }
}