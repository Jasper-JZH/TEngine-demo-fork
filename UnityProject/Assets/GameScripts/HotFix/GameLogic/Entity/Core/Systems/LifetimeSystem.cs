using System.Collections.Generic;
using TEngine;
using GameLogic.Entity;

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
            // 发送实体过期事件
            GameEvent.Send(EntityEventDefined.OnEntityDestroyed, entity.EntityId);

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