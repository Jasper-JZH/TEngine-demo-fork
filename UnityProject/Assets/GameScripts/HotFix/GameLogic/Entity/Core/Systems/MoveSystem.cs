using System.Collections.Generic;
using UnityEngine;

namespace GameLogic.Entity
{
    /// <summary>
    /// 移动系统。
    /// 处理所有具有 TransformComponent 和 MoveComponent 的实体的移动逻辑。
    /// </summary>
    public class MoveSystem : SystemBase
    {
        private readonly List<EntityBase> _movableEntities = new List<EntityBase>();

        public override void OnInit()
        {
            // 初始化时可以进行一些设置
        }

        public override void OnUpdate(float deltaTime)
        {
            _movableEntities.Clear();

            // 获取所有具有移动组件的实体
            var allEntities = World.GetAllEntities();
            foreach (var entity in allEntities)
            {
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

        private void ProcessMovement(EntityBase entity, float deltaTime)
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
            }

            // 同步到 Unity Transform
            if (transform.UnityTransform != null)
            {
                transform.UnityTransform.position = transform.Position;
                transform.UnityTransform.rotation = transform.Rotation;
            }
        }

        public override void OnDestroy()
        {
            _movableEntities.Clear();
        }
    }
}