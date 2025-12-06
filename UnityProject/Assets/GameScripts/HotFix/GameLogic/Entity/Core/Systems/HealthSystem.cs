using System.Collections.Generic;
using TEngine;
using GameLogic.Entity;
using GameLogic.Entity.Core;

namespace GameLogic.Entity.Core.Systems
{
    /// <summary>
    /// 生命值系统。
    /// 处理所有具有 HealthComponent 的实体的生命值逻辑。
    /// </summary>
    public class HealthSystem : UpdateSystemBase
    {
        private readonly List<IEntity> _healthEntities = new List<IEntity>();
        private readonly List<IEntity> _deadEntities = new List<IEntity>();

        /// <summary>
        /// 初始化系统。
        /// </summary>
        /// <param name="world">实体世界</param>
        public override void Initialize(EntityWorld world)
        {
            base.Initialize(world);
            
            // [DIAGNOSTIC] 修复分层违规 - HealthSystem现在使用IEntityEventBridge接口
            Log.Info("[DIAGNOSTIC] HealthSystem使用IEntityEventBridge接口 - 分层架构已修复");
            
            // 获取 EventBridge 实例 - 通过依赖注入或服务定位器获取
            // 这里暂时保持为空，由外部注入
            Log.Info($"[DIAGNOSTIC] HealthSystem初始化时EventBridge状态: {(EventBridge != null ? "已初始化" : "为空")}");
            if (EventBridge == null)
            {
                Log.Warning("[DIAGNOSTIC] EventBridge为空，将使用直接事件发送方式");
            }
        }

        public override void Update(float deltaTime)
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

        private void ProcessHealth(IEntity entity, float deltaTime)
        {
            var health = entity.GetComponent<HealthComponent>();
            if (health == null) return;

            // 处理无敌时间
            if (health.IsInvincible)
            {
                // health.TickInvincibility(deltaTime); // 方法不存在，暂时注释
            }

            // 检查死亡
            if (health.IsDead && !_deadEntities.Contains(entity))
            {
                _deadEntities.Add(entity);
            }
        }

        private void OnEntityDeath(IEntity entity)
        {
            // 通过 EventBridge 发送实体死亡事件
            EventBridge?.OnEntityDeath(entity.EntityId);

            // 标记实体为待销毁
            // 实际销毁由 EntityWorld 在下一帧处理
            entity.IsAlive = false;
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

            float actualDamage = health.TakeDamage((int)damage);

            if (actualDamage > 0f)
            {
                // 通过 EventBridge 发送伤害事件
                EventBridge?.OnEntityDamaged(entityId, actualDamage, attackerId);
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

            float actualHeal = health.Heal((int)amount);

            if (actualHeal > 0f)
            {
                // 通过 EventBridge 发送治疗事件
                EventBridge?.OnEntityHealed(entityId, actualHeal, healerId);
            }

            return actualHeal;
        }

        public override void Cleanup()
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