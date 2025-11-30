using System.Collections.Generic;
using UnityEngine;
using TEngine;
using GameLogic.Entity;

namespace GameLogic.Entity.Core.Systems
{
    /// <summary>
    /// 变换同步系统。
    /// 负责将逻辑位置同步到Unity Transform，并支持从Mono Transform反向同步逻辑位置。
    /// </summary>
    public class TransformSyncSystem : UpdateSystemBase
    {
        private readonly List<IEntity> _transformEntities = new List<IEntity>();
        
        /// <summary>
        /// 系统优先级，数值越小越先执行。
        /// 变换同步系统应该在移动系统之后、渲染之前执行，默认设置为100。
        /// </summary>
        public override int Priority => 100;

        /// <summary>
        /// 每帧更新。
        /// </summary>
        /// <param name="deltaTime">帧时间间隔</param>
        public override void Update(float deltaTime)
        {
            if (World == null) return;
            
            _transformEntities.Clear();
            
            // 获取所有具有TransformComponent和RenderHandleComponent的实体
            foreach (var entity in World.GetAllEntities())
            {
                if (!entity.IsAlive) continue;
                
                if (entity.HasComponent<TransformComponent>() && entity.HasComponent<RenderHandleComponent>())
                {
                    // 如果有TransformDirtyTag，则优先处理
                    if (entity.HasComponent<TransformDirtyTag>())
                    {
                        _transformEntities.Insert(0, entity);
                    }
                    else
                    {
                        _transformEntities.Add(entity);
                    }
                }
            }
            
            // 同步变换
            foreach (var entity in _transformEntities)
            {
                SyncTransform(entity);
                
                // 如果有TransformDirtyTag，同步后移除
                if (entity.HasComponent<TransformDirtyTag>())
                {
                    entity.RemoveComponent<TransformDirtyTag>();
                }
            }
        }

        /// <summary>
        /// 同步实体的变换到Unity Transform。
        /// </summary>
        /// <param name="entity">要同步的实体</param>
        private void SyncTransform(IEntity entity)
        {
            var transformComponent = entity.GetComponent<TransformComponent>();
            var renderHandleComponent = entity.GetComponent<RenderHandleComponent>();
            
            if (transformComponent == null || renderHandleComponent == null) return;
            
            var unityTransform = renderHandleComponent.GetTransform();
            if (unityTransform == null) return;
            
            // 将逻辑位置同步到Unity Transform
            unityTransform.position = transformComponent.Position;
            unityTransform.rotation = transformComponent.Rotation;
            unityTransform.localScale = transformComponent.Scale;
            
            Log.Debug($"[TransformSyncSystem] 同步实体 ID: {entity.EntityId} 位置: {transformComponent.Position}");
        }

        /// <summary>
        /// 从Unity Transform反向同步逻辑位置（可选功能）。
        /// </summary>
        /// <param name="entity">要同步的实体</param>
        /// <param name="forceSync">是否强制同步，忽略TransformDirtyTag</param>
        public void SyncFromUnityTransform(IEntity entity, bool forceSync = false)
        {
            if (entity == null) return;
            
            var transformComponent = entity.GetComponent<TransformComponent>();
            var renderHandleComponent = entity.GetComponent<RenderHandleComponent>();
            
            if (transformComponent == null || renderHandleComponent == null) return;
            
            var unityTransform = renderHandleComponent.GetTransform();
            if (unityTransform == null) return;
            
            // 如果不是强制同步且没有TransformDirtyTag，则跳过
            if (!forceSync && !entity.HasComponent<TransformDirtyTag>())
            {
                return;
            }
            
            // 从Unity Transform同步到逻辑位置
            transformComponent.Position = unityTransform.position;
            transformComponent.Rotation = unityTransform.rotation;
            transformComponent.Scale = unityTransform.localScale;
            
            Log.Debug($"[TransformSyncSystem] 从Unity同步实体 ID: {entity.EntityId} 位置: {transformComponent.Position}");
        }

        /// <summary>
        /// 批量从Unity Transform反向同步逻辑位置。
        /// </summary>
        /// <param name="forceSync">是否强制同步，忽略TransformDirtyTag</param>
        public void BatchSyncFromUnityTransform(bool forceSync = false)
        {
            if (World == null) return;
            
            foreach (var entity in World.GetAllEntities())
            {
                if (!entity.IsAlive) continue;
                
                if (entity.HasComponent<TransformComponent>() && entity.HasComponent<RenderHandleComponent>())
                {
                    SyncFromUnityTransform(entity, forceSync);
                }
            }
        }
    }
}