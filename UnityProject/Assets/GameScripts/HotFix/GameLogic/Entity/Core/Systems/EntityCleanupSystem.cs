using System.Collections.Generic;
using TEngine;

namespace GameLogic.Entity.Core.Systems
{
    /// <summary>
    /// 实体清理系统。
    /// 负责清理死亡或过期的实体，回收组件和实体到内存池。
    /// </summary>
    public class EntityCleanupSystem : UpdateSystemBase
    {
        private readonly List<int> _entitiesToCleanup = new List<int>();
        
        /// <summary>
        /// 系统优先级，数值越小越先执行。
        /// 清理系统应该在大多数系统之后执行，默认设置为1000。
        /// </summary>
        public override int Priority => 1000;

        /// <summary>
        /// 每帧更新。
        /// </summary>
        /// <param name="deltaTime">帧时间间隔</param>
        public override void Update(float deltaTime)
        {
            if (World == null) return;
            
            _entitiesToCleanup.Clear();
            
            // 查找所有需要清理的实体
            foreach (var entity in World.GetAllEntities())
            {
                if (!entity.IsAlive) continue;
                
                // 检查是否带有死亡标记
                if (entity.HasComponent<DeadTag>())
                {
                    _entitiesToCleanup.Add(entity.EntityId);
                    continue;
                }
                
                // 检查生命周期组件是否已过期
                if (entity.TryGetComponent<LifetimeComponent>(out var lifetimeComponent))
                {
                    if (lifetimeComponent.IsExpired)
                    {
                        _entitiesToCleanup.Add(entity.EntityId);
                    }
                }
            }
            
            // 清理找到的实体
            foreach (var entityId in _entitiesToCleanup)
            {
                CleanupEntity(entityId);
            }
        }

        /// <summary>
        /// 清理指定实体。
        /// </summary>
        /// <param name="entityId">实体ID</param>
        private void CleanupEntity(int entityId)
        {
            var entity = World.GetEntity(entityId);
            if (entity == null) return;
            
            // 通知业务层（如需要写入统计数据）
            NotifyEntityCleanup(entity);
            
            // 从EntityWorld中移除实体
            World.DestroyEntity(entityId);
            
            Log.Debug($"[EntityCleanupSystem] 清理实体 ID: {entityId}");
        }

        /// <summary>
        /// 通知业务层实体已被清理。
        /// </summary>
        /// <param name="entity">被清理的实体</param>
        private void NotifyEntityCleanup(IEntity entity)
        {
            // 这里可以发送事件通知业务层，例如用于统计数据
            // GameEvent.Send(EntityEventDefined.OnEntityCleanup, entity.EntityId, entity.EntityType);
            
            // 如果实体有统计组件，可以记录相关数据
            if (entity.TryGetComponent<StatsComponent>(out var statsComponent))
            {
                // 可以在这里处理统计数据，例如记录等级、击杀数等
                Log.Debug($"[EntityCleanupSystem] 实体统计数据 - ID: {entity.EntityId}, 等级: {statsComponent.Level}");
            }
        }
    }
}