using System.Collections.Generic;
using TEngine;

namespace GameLogic.Entity
{
    /// <summary>
    /// 生命周期系统。
    /// 处理所有具有 LifetimeComponent 的实体的存活时间逻辑。
    /// </summary>
    public class LifetimeSystem : SystemBase
    {
        private readonly List<EntityBase> _lifetimeEntities = new List<EntityBase>();
        private readonly List<EntityBase> _expiredEntities = new List<EntityBase>();

        public override void OnInit()
        {
            // 初始化
        }

        public override void OnUpdate(float deltaTime)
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

        private void ProcessLifetime(EntityBase entity, float deltaTime)
        {
            var lifetime = entity.GetComponent<LifetimeComponent>();
            if (lifetime == null) return;

            bool expired = lifetime.Tick(deltaTime);
            if (expired && !_expiredEntities.Contains(entity))
            {
                _expiredEntities.Add(entity);
            }
        }

        private void OnEntityExpired(EntityBase entity)
        {
            // 发送实体过期事件
            GameEvent.Send(EntityEventDefined.OnEntityDestroyed, entity.EntityId);

            // 标记实体为待销毁
            entity.MarkForDestroy();
        }

        public override void OnDestroy()
        {
            _lifetimeEntities.Clear();
            _expiredEntities.Clear();
        }
    }
}