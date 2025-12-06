using System.Collections.Generic;
using TEngine;
using GameLogic.Entity;
using GameLogic.Entity.Core;

namespace GameLogic.Entity.Core.Systems
{
    /// <summary>
    /// 生命周期系统。
    /// 处理所有具有 LifetimeComponent 的实体的存活时间逻辑。
    /// </summary>
    public class LifetimeSystem : UpdateSystemBase
    {
        private readonly List<IEntity> _lifetimeEntities = new List<IEntity>();
        private readonly List<IEntity> _expiredEntities = new List<IEntity>();

        /// <summary>
        /// 初始化系统。
        /// </summary>
        /// <param name="world">实体世界</param>
        public override void Initialize(EntityWorld world)
        {
            base.Initialize(world);
            
            // [DIAGNOSTIC] 修复分层违规 - LifetimeSystem现在使用IEntityEventBridge接口
            Log.Info("[DIAGNOSTIC] LifetimeSystem使用IEntityEventBridge接口 - 分层架构已修复");
            
            // 获取 EventBridge 实例 - 通过依赖注入或服务定位器获取
            // 这里暂时保持为空，由外部注入
            Log.Info($"[DIAGNOSTIC] LifetimeSystem初始化时EventBridge状态: {(EventBridge != null ? "已初始化" : "为空")}");
            if (EventBridge == null)
            {
                Log.Warning("[DIAGNOSTIC] EventBridge为空，将使用直接事件发送方式");
            }
        }

        public override void Update(float deltaTime)
        {
            _lifetimeEntities.Clear();
            _expiredEntities.Clear();

            // 获取所有具有生命周期组件的实体
            var allEntities = World.GetAllEntities();
            foreach (var entity in allEntities)
            {
                if (entity.HasComponent<LifetimeComponent>())
                {
                    _lifetimeEntities.Add(entity);
                }
            }

            // 处理生命周期
            foreach (var entity in _lifetimeEntities)
            {
                ProcessLifetime(entity, deltaTime);
            }

            // 销毁过期实体
            foreach (var entity in _expiredEntities)
            {
                OnEntityExpired(entity);
            }
        }

        private void ProcessLifetime(IEntity entity, float deltaTime)
        {
            var lifetime = entity.GetComponent<LifetimeComponent>();
            if (lifetime == null) return;

            bool expired = lifetime.Tick(deltaTime);
            if (expired && !_expiredEntities.Contains(entity))
            {
                _expiredEntities.Add(entity);
            }
        }

        private void OnEntityExpired(IEntity entity)
        {
            // 通过 EventBridge 发送实体过期事件
            EventBridge?.OnEntityDestroyed(entity);

            // 标记实体为待销毁
            entity.IsAlive = false;
        }

        public override void Cleanup()
        {
            _lifetimeEntities.Clear();
            _expiredEntities.Clear();
        }
    }
}