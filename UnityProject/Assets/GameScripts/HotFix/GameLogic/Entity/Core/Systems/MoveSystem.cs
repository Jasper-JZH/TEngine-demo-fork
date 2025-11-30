using System.Collections.Generic;
using TEngine;
using UnityEngine;
using GameLogic.Entity;

namespace GameLogic.Entity.Core.Systems
{
    /// <summary>
    /// 移动系统。
    /// 处理所有具有 TransformComponent 和 MoveComponent 的实体的移动逻辑。
    /// </summary>
    public class MoveSystem : UpdateSystemBase
    {
        private readonly List<IEntity> _movableEntities = new List<IEntity>();
        
        /// <summary>
        /// 系统优先级，数值越小越先执行。
        /// 移动系统应该在变换同步系统之前执行，默认设置为50。
        /// </summary>
        public override int Priority => 50;

        /// <summary>
        /// 每帧更新。
        /// </summary>
        /// <param name="deltaTime">帧时间间隔</param>
        public override void Update(float deltaTime)
        {
            if (World == null) return;
            
            _movableEntities.Clear();

            // 获取所有具有移动组件的实体
            foreach (var entity in World.GetAllEntities())
            {
                if (!entity.IsAlive) continue;
                
                if (entity.HasComponent<TransformComponent>() && entity.HasComponent<MoveComponent>())
                {
                    _movableEntities.Add(entity);
                }
            }

            // 处理移动
            foreach (var entity in _movableEntities)
            {
                ProcessMovement(entity, deltaTime);
            }
        }

        private void ProcessMovement(IEntity entity, float deltaTime)
        {
            var transform = entity.GetComponent<TransformComponent>();
            var move = entity.GetComponent<MoveComponent>();

            if (transform == null || move == null) return;

            // 计算移动
            Vector3 velocity = move.Velocity;
            float speed = move.Speed;

            // 如果有目标位置，计算朝向目标的移动
            if (move.HasTarget)
            {
                Vector3 direction = (move.TargetPosition - transform.Position).normalized;
                velocity = direction * speed;

                // 检查是否到达目标
                float distance = Vector3.Distance(transform.Position, move.TargetPosition);
                if (distance < 0.1f)
                {
                    transform.Position = move.TargetPosition;
                    move.ClearTarget();
                    velocity = Vector3.zero;
                }
            }

            // 应用移动
            if (velocity.sqrMagnitude > 0.001f)
            {
                Vector3 newPosition = transform.Position + velocity * deltaTime;
                transform.Position = newPosition;

                // 更新朝向
                if (move.FaceMovementDirection && velocity.sqrMagnitude > 0.01f)
                {
                    transform.Rotation = Quaternion.LookRotation(velocity.normalized);
                }
                
                // 移动后自动标记需要同步变换
                // TransformSyncSystem会在后续处理这些变换
            }
        }

        /// <summary>
        /// 清理系统资源。
        /// </summary>
        public override void Cleanup()
        {
            _movableEntities.Clear();
            base.Cleanup();
        }
    }
}