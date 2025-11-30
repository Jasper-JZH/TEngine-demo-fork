using System.Collections.Generic;
using UnityEngine;
using TEngine;
using GameLogic.Entity.Roguelike.Components;
using GameLogic.Entity;

namespace GameLogic.Entity.Core.Systems
{
    /// <summary>
    /// 敌人AI系统。
    /// 处理敌人的AI行为，包括目标检测、追踪和攻击。
    /// </summary>
    public class EnemyAISystem : UpdateSystemBase
    {
        private readonly List<IEntity> _enemyEntities = new List<IEntity>();
        
        /// <summary>
        /// 系统优先级，数值越小越先执行。
        /// 敌人AI系统应该在自动攻击系统之后、移动系统之前执行，默认设置为150。
        /// </summary>
        public override int Priority => 150;

        /// <summary>
        /// 每帧更新。
        /// </summary>
        /// <param name="deltaTime">帧时间间隔</param>
        public override void Update(float deltaTime)
        {
            if (World == null) return;
            
            _enemyEntities.Clear();

            // 获取所有具有EnemyAIComponent和TransformComponent的实体
            foreach (var entity in World.GetAllEntities())
            {
                if (!entity.IsAlive) continue;
                
                if (entity.HasComponent<EnemyAIComponent>() && 
                    entity.HasComponent<TransformComponent>())
                {
                    _enemyEntities.Add(entity);
                }
            }

            // 处理敌人AI
            foreach (var entity in _enemyEntities)
            {
                ProcessEnemyAI(entity, deltaTime);
            }
        }

        /// <summary>
        /// 处理敌人AI。
        /// </summary>
        /// <param name="entity">敌人实体</param>
        /// <param name="deltaTime">帧时间间隔</param>
        private void ProcessEnemyAI(IEntity entity, float deltaTime)
        {
            var enemyAI = entity.GetComponent<EnemyAIComponent>();
            var transform = entity.GetComponent<TransformComponent>();
            var moveComponent = entity.GetComponent<MoveComponent>();

            if (enemyAI == null || transform == null) return;

            // 获取当前状态
            int currentState = enemyAI.GetState();

            // 根据AI行为类型执行不同的逻辑
            switch (enemyAI.AIBehaviorType)
            {
                case 0: // 追踪型
                    ProcessTrackingBehavior(entity, enemyAI, transform, moveComponent);
                    break;
                case 1: // 巡逻型
                    ProcessPatrollingBehavior(entity, enemyAI, transform, moveComponent);
                    break;
                case 2: // 守卫型
                    ProcessGuardingBehavior(entity, enemyAI, transform, moveComponent);
                    break;
            }
        }

        /// <summary>
        /// 处理追踪型AI行为。
        /// </summary>
        /// <param name="entity">敌人实体</param>
        /// <param name="enemyAI">敌人AI组件</param>
        /// <param name="transform">变换组件</param>
        /// <param name="moveComponent">移动组件</param>
        private void ProcessTrackingBehavior(IEntity entity, EnemyAIComponent enemyAI,
            TransformComponent transform, MoveComponent moveComponent)
        {
            // 获取或寻找目标
            int targetId = enemyAI.GetTarget();
            if (targetId == 0 || !IsTargetValid(targetId))
            {
                targetId = FindNearestTarget(entity, enemyAI.DetectionRange);
                if (targetId != 0)
                {
                    enemyAI.SetTarget(targetId);
                }
            }

            // 如果有有效目标
            if (targetId != 0)
            {
                var target = World.GetEntity(targetId);
                var targetTransform = target.GetComponent<TransformComponent>();
                
                if (targetTransform != null)
                {
                    // 检查目标是否在攻击范围内
                    if (enemyAI.IsInAttackRange(targetTransform.Position, transform.Position))
                    {
                        // 设置攻击状态
                        enemyAI.SetState(2); // 攻击状态
                        
                        // 如果有移动组件，停止移动
                        if (moveComponent != null)
                        {
                            moveComponent.Velocity = Vector3.zero;
                            moveComponent.IsMoving = false;
                        }
                    }
                    else
                    {
                        // 设置追踪状态
                        enemyAI.SetState(1); // 追踪状态
                        
                        // 如果有移动组件，向目标移动
                        if (moveComponent != null && moveComponent.CanMove)
                        {
                            Vector3 direction = (targetTransform.Position - transform.Position).normalized;
                            moveComponent.MoveDirection = direction;
                            moveComponent.Velocity = direction * enemyAI.MoveSpeed;
                            moveComponent.IsMoving = true;
                        }
                    }
                }
            }
            else
            {
                // 没有目标，设置为空闲状态
                enemyAI.SetState(0); // 空闲状态
                
                // 如果有移动组件，停止移动
                if (moveComponent != null)
                {
                    moveComponent.Velocity = Vector3.zero;
                    moveComponent.IsMoving = false;
                }
            }
        }

        /// <summary>
        /// 处理巡逻型AI行为。
        /// </summary>
        /// <param name="entity">敌人实体</param>
        /// <param name="enemyAI">敌人AI组件</param>
        /// <param name="transform">变换组件</param>
        /// <param name="moveComponent">移动组件</param>
        private void ProcessPatrollingBehavior(IEntity entity, EnemyAIComponent enemyAI,
            TransformComponent transform, MoveComponent moveComponent)
        {
            // 巡逻型AI的实现在这里
            // 可以添加巡逻点、路径等逻辑
            
            // 简化实现：如果没有目标，随机移动
            int targetId = enemyAI.GetTarget();
            if (targetId == 0 || !IsTargetValid(targetId))
            {
                // 随机移动
                if (moveComponent != null && moveComponent.CanMove)
                {
                    // 如果没有移动方向或者已经到达目标，设置新的随机方向
                    if (!moveComponent.IsMoving || Vector3.Distance(transform.Position, moveComponent.TargetPosition) < 0.1f)
                    {
                        Vector3 randomDirection = new Vector3(
                            Random.Range(-1f, 1f),
                            0,
                            Random.Range(-1f, 1f)
                        ).normalized;
                        
                        Vector3 newPosition = transform.Position + randomDirection * 5f;
                        moveComponent.SetTarget(newPosition);
                        moveComponent.MoveDirection = randomDirection;
                        moveComponent.Velocity = randomDirection * enemyAI.MoveSpeed;
                        moveComponent.IsMoving = true;
                    }
                }
                
                enemyAI.SetState(0); // 空闲状态
            }
            else
            {
                // 有目标，使用追踪行为
                ProcessTrackingBehavior(entity, enemyAI, transform, moveComponent);
            }
        }

        /// <summary>
        /// 处理守卫型AI行为。
        /// </summary>
        /// <param name="entity">敌人实体</param>
        /// <param name="enemyAI">敌人AI组件</param>
        /// <param name="transform">变换组件</param>
        /// <param name="moveComponent">移动组件</param>
        private void ProcessGuardingBehavior(IEntity entity, EnemyAIComponent enemyAI,
            TransformComponent transform, MoveComponent moveComponent)
        {
            // 守卫型AI的实现在这里
            // 可以添加守卫点、警戒范围等逻辑
            
            // 简化实现：如果没有目标，保持在原地
            int targetId = enemyAI.GetTarget();
            if (targetId == 0 || !IsTargetValid(targetId))
            {
                // 停止移动
                if (moveComponent != null)
                {
                    moveComponent.Velocity = Vector3.zero;
                    moveComponent.IsMoving = false;
                }
                
                enemyAI.SetState(0); // 空闲状态
            }
            else
            {
                // 有目标，检查是否在检测范围内
                var target = World.GetEntity(targetId);
                var targetTransform = target.GetComponent<TransformComponent>();
                
                if (targetTransform != null && 
                    enemyAI.IsInDetectionRange(targetTransform.Position, transform.Position))
                {
                    // 在检测范围内，使用追踪行为
                    ProcessTrackingBehavior(entity, enemyAI, transform, moveComponent);
                }
                else
                {
                    // 不在检测范围内，清除目标
                    enemyAI.SetTarget(0);
                    
                    // 停止移动
                    if (moveComponent != null)
                    {
                        moveComponent.Velocity = Vector3.zero;
                        moveComponent.IsMoving = false;
                    }
                    
                    enemyAI.SetState(0); // 空闲状态
                }
            }
        }

        /// <summary>
        /// 检查目标是否有效。
        /// </summary>
        /// <param name="targetId">目标实体ID</param>
        /// <returns>目标是否有效</returns>
        private bool IsTargetValid(int targetId)
        {
            var target = World.GetEntity(targetId);
            return target != null && target.IsAlive && target.HasComponent<HealthComponent>();
        }

        /// <summary>
        /// 寻找最近的目标。
        /// </summary>
        /// <param name="entity">敌人实体</param>
        /// <param name="detectionRange">检测范围</param>
        /// <returns>目标实体ID，如果没有找到则返回0</returns>
        private int FindNearestTarget(IEntity entity, float detectionRange)
        {
            var enemyTransform = entity.GetComponent<TransformComponent>();
            if (enemyTransform == null) return 0;

            Vector3 enemyPosition = enemyTransform.Position;
            int nearestTargetId = 0;
            float nearestDistance = float.MaxValue;

            // 遍历所有实体，寻找最近的目标
            foreach (var targetEntity in World.GetAllEntities())
            {
                if (!targetEntity.IsAlive) continue;
                
                // 跳过自己
                if (targetEntity.EntityId == entity.EntityId) continue;
                
                // 只考虑具有HealthComponent的实体
                if (!targetEntity.HasComponent<HealthComponent>()) continue;
                
                var targetTransform = targetEntity.GetComponent<TransformComponent>();
                if (targetTransform == null) continue;
                
                // 计算距离
                float distance = Vector3.Distance(enemyPosition, targetTransform.Position);
                
                // 检查是否在检测范围内且比之前找到的目标更近
                if (distance <= detectionRange && distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearestTargetId = targetEntity.EntityId;
                }
            }

            return nearestTargetId;
        }

        /// <summary>
        /// 清理系统资源。
        /// </summary>
        public override void Cleanup()
        {
            _enemyEntities.Clear();
            base.Cleanup();
        }
    }
}
