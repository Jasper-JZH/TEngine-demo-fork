using System.Collections.Generic;
using UnityEngine;
using TEngine;
using GameLogic.Entity.Roguelike.Components;
using GameLogic.Entity.Roguelike.Integration;
using GameLogic.Roguelike;

namespace GameLogic.Entity.Roguelike.Systems
{
    /// <summary>
    /// 投射物系统。
    /// 处理投射物的移动、碰撞和伤害计算。
    /// </summary>
    public class ProjectileSystem : UpdateSystemBase
    {
        private readonly List<EntityBase> _projectileEntities = new List<EntityBase>();
        private RoguelikeEntityEventBridge _eventBridge;
        
        /// <summary>
        /// 系统优先级，数值越小越先执行。
        /// 投射物系统应该在移动系统之后、物理系统之前执行，默认设置为200。
        /// </summary>
        public override int Priority => 200;

        /// <summary>
        /// 初始化系统。
        /// </summary>
        /// <param name="world">实体世界</param>
        public override void Initialize(EntityWorld world)
        {
            base.Initialize(world);
            
            // 获取 EventBridge 实例
            // 注意：这里假设 EventBridge 已经在 RoguelikeEntityWorldAdapter 中创建
            // _eventBridge = world.GetSystem<RoguelikeEntityEventBridge>();
        }

        /// <summary>
        /// 每帧更新。
        /// </summary>
        /// <param name="deltaTime">帧时间间隔</param>
        public override void Update(float deltaTime)
        {
            if (World == null) return;
            
            _projectileEntities.Clear();

            // 获取所有具有ProjectileComponent和TransformComponent的实体
            foreach (var entity in World.GetAllEntities())
            {
                if (!entity.IsAlive) continue;
                
                if (entity.HasComponent<ProjectileComponent>() && 
                    entity.HasComponent<TransformComponent>())
                {
                    _projectileEntities.Add(entity as EntityBase);
                }
            }

            // 处理投射物
            foreach (var entity in _projectileEntities)
            {
                ProcessProjectile(entity, deltaTime);
            }
        }

        /// <summary>
        /// 处理投射物。
        /// </summary>
        /// <param name="entity">投射物实体</param>
        /// <param name="deltaTime">帧时间间隔</param>
        private void ProcessProjectile(EntityBase entity, float deltaTime)
        {
            var projectile = entity.GetComponent<ProjectileComponent>();
            var transform = entity.GetComponent<TransformComponent>();
            var moveComponent = entity.GetComponent<MoveComponent>();
            var configRef = entity.GetComponent<ProjectileConfigRefComponent>();

            if (projectile == null || transform == null) return;

            // 如果已经命中，不再处理
            if (projectile.HasHit) return;

            // 从配置引用组件同步参数到投射物组件（如果存在配置引用）
            if (configRef != null)
            {
                // 使用配置引用的参数覆盖投射物组件的参数
                projectile.Speed = configRef.Speed;
                projectile.CollisionRadius = configRef.CollisionRadius;
                
                // 更新移动组件的速度
                if (moveComponent != null)
                {
                    moveComponent.Speed = configRef.Speed;
                }
                
                // 检查是否超过最大距离
                if (configRef.UpdateDistance(transform.Position))
                {
                    // 超过最大距离，标记为已命中（将被销毁）
                    projectile.HasHit = true;
                    return;
                }
            }

            // 根据投射物类型处理不同的行为
            switch (projectile.Type)
            {
                case ProjectileType.Linear:
                    ProcessLinearProjectile(entity, projectile, transform, moveComponent, deltaTime);
                    break;
                case ProjectileType.Homing:
                    ProcessHomingProjectile(entity, projectile, transform, moveComponent, deltaTime);
                    break;
                case ProjectileType.Parabolic:
                    ProcessParabolicProjectile(entity, projectile, transform, moveComponent, deltaTime);
                    break;
                case ProjectileType.Spread:
                    ProcessSpreadProjectile(entity, projectile, transform, moveComponent, deltaTime);
                    break;
            }
        }

        /// <summary>
        /// 处理直线型投射物。
        /// </summary>
        /// <param name="entity">投射物实体</param>
        /// <param name="projectile">投射物组件</param>
        /// <param name="transform">变换组件</param>
        /// <param name="moveComponent">移动组件</param>
        /// <param name="deltaTime">帧时间间隔</param>
        private void ProcessLinearProjectile(EntityBase entity, ProjectileComponent projectile, 
            TransformComponent transform, MoveComponent moveComponent, float deltaTime)
        {
            // 设置移动方向和速度
            if (moveComponent != null && moveComponent.CanMove)
            {
                moveComponent.MoveDirection = projectile.Direction;
                moveComponent.Velocity = projectile.Direction * projectile.Speed;
                moveComponent.IsMoving = true;
            }

            // 检测碰撞
            CheckCollision(entity, projectile, transform);
        }

        /// <summary>
        /// 处理追踪型投射物。
        /// </summary>
        /// <param name="entity">投射物实体</param>
        /// <param name="projectile">投射物组件</param>
        /// <param name="transform">变换组件</param>
        /// <param name="moveComponent">移动组件</param>
        /// <param name="deltaTime">帧时间间隔</param>
        private void ProcessHomingProjectile(EntityBase entity, ProjectileComponent projectile, 
            TransformComponent transform, MoveComponent moveComponent, float deltaTime)
        {
            // 获取目标
            var target = World.GetEntity(projectile.TargetId);
            if (target == null || !target.IsAlive)
            {
                // 目标无效，标记为已命中
                projectile.HasHit = true;
                return;
            }

            var targetTransform = target.GetComponent<TransformComponent>();
            if (targetTransform == null)
            {
                // 目标没有变换组件，标记为已命中
                projectile.HasHit = true;
                return;
            }

            // 计算朝向目标的方向
            Vector3 directionToTarget = (targetTransform.Position - transform.Position).normalized;

            // 计算转向
            float turnAngle = projectile.HomingTurnSpeed * deltaTime;
            Vector3 newDirection = Vector3.RotateTowards(
                projectile.Direction,
                directionToTarget,
                turnAngle * Mathf.Deg2Rad,
                float.MaxValue
            ).normalized;

            // 更新投射物方向
            projectile.Direction = newDirection;

            // 设置移动方向和速度
            if (moveComponent != null && moveComponent.CanMove)
            {
                moveComponent.MoveDirection = newDirection;
                moveComponent.Velocity = newDirection * projectile.Speed;
                moveComponent.IsMoving = true;
            }

            // 检测碰撞
            CheckCollision(entity, projectile, transform);
        }

        /// <summary>
        /// 处理抛物线型投射物。
        /// </summary>
        /// <param name="entity">投射物实体</param>
        /// <param name="projectile">投射物组件</param>
        /// <param name="transform">变换组件</param>
        /// <param name="moveComponent">移动组件</param>
        /// <param name="deltaTime">帧时间间隔</param>
        private void ProcessParabolicProjectile(EntityBase entity, ProjectileComponent projectile, 
            TransformComponent transform, MoveComponent moveComponent, float deltaTime)
        {
            // 抛物线投射物的实现
            // 这里简化处理，实际实现可能需要记录初始位置、目标位置和发射时间等
            
            // 设置移动方向和速度
            if (moveComponent != null && moveComponent.CanMove)
            {
                moveComponent.MoveDirection = projectile.Direction;
                moveComponent.Velocity = projectile.Direction * projectile.Speed;
                moveComponent.IsMoving = true;
            }

            // 检测碰撞
            CheckCollision(entity, projectile, transform);
        }

        /// <summary>
        /// 处理范围扩散型投射物。
        /// </summary>
        /// <param name="entity">投射物实体</param>
        /// <param name="projectile">投射物组件</param>
        /// <param name="transform">变换组件</param>
        /// <param name="moveComponent">移动组件</param>
        /// <param name="deltaTime">帧时间间隔</param>
        private void ProcessSpreadProjectile(EntityBase entity, ProjectileComponent projectile, 
            TransformComponent transform, MoveComponent moveComponent, float deltaTime)
        {
            // 范围扩散型投射物的实现
            // 这里简化处理，实际实现可能需要根据时间或距离扩散
            
            // 设置移动方向和速度
            if (moveComponent != null && moveComponent.CanMove)
            {
                moveComponent.MoveDirection = projectile.Direction;
                moveComponent.Velocity = projectile.Direction * projectile.Speed;
                moveComponent.IsMoving = true;
            }

            // 检测碰撞
            CheckCollision(entity, projectile, transform);
        }

        /// <summary>
        /// 检测碰撞。
        /// </summary>
        /// <param name="entity">投射物实体</param>
        /// <param name="projectile">投射物组件</param>
        /// <param name="transform">变换组件</param>
        private void CheckCollision(EntityBase entity, ProjectileComponent projectile, TransformComponent transform)
        {
            // 获取发射者
            var owner = World.GetEntity(projectile.OwnerId);
            if (owner == null) return;

            // 遍历所有实体，检测碰撞
            foreach (var targetEntity in World.GetAllEntities())
            {
                if (!targetEntity.IsAlive) continue;
                
                // 跳过自己和发射者
                if (targetEntity.EntityId == entity.EntityId || 
                    targetEntity.EntityId == projectile.OwnerId) continue;
                
                // 只考虑具有HealthComponent的实体
                if (!targetEntity.HasComponent<HealthComponent>()) continue;
                
                var targetTransform = targetEntity.GetComponent<TransformComponent>();
                if (targetTransform == null) continue;
                
                // 计算距离
                float distance = Vector3.Distance(transform.Position, targetTransform.Position);
                
                // 检查是否在碰撞半径内
                if (distance <= projectile.CollisionRadius)
                {
                    // 处理命中
                    ProcessHit(entity, projectile, targetEntity as EntityBase);
                    
                    // 如果不能穿透，标记为已命中
                    if (!projectile.CanPierce)
                    {
                        projectile.HasHit = true;
                        break;
                    }
                    else
                    {
                        // 记录一次穿透
                        projectile.RecordPierce();
                    }
                }
            }
        }

        /// <summary>
        /// 处理命中。
        /// 构建 DamageComponent 挂载到目标实体上，由 DamageSystem 统一处理伤害应用。
        /// </summary>
        /// <param name="projectileEntity">投射物实体</param>
        /// <param name="projectile">投射物组件</param>
        /// <param name="targetEntity">目标实体</param>
        private void ProcessHit(EntityBase projectileEntity, ProjectileComponent projectile, EntityBase targetEntity)
        {
            var targetHealth = targetEntity.GetComponent<HealthComponent>();
            if (targetHealth == null) return;

            // 如果目标已死亡，不再构建伤害
            if (targetHealth.IsDead) return;

            // 构建 DamageComponent 挂载到目标实体
            // 如果目标已有未处理的 DamageComponent，先移除旧的
            if (targetEntity.HasComponent<DamageComponent>())
            {
                var oldDamage = targetEntity.RemoveComponent<DamageComponent>();
                if (oldDamage != null)
                {
                    MemoryPool.Release(oldDamage);
                }
            }

            var damageComponent = MemoryPool.Acquire<DamageComponent>();
            damageComponent.Initialize(
                sourceEntityId: projectile.OwnerId,
                targetEntityId: targetEntity.EntityId,
                damageValue: projectile.Damage,
                damageType: 0, // 物理伤害
                isCritical: false,
                criticalMultiplier: 2f
            );
            targetEntity.AddComponent(damageComponent);

            // 通过 EventBridge 发送投射物命中事件
            _eventBridge?.OnProjectileHit(projectileEntity.EntityId, targetEntity.EntityId, projectile.Damage);

            // 发送攻击执行事件
            GameEvent.Send(RoguelikeCombatEventDefined.OnAttackPerformed,
                projectile.OwnerId, targetEntity.EntityId, (int)projectile.Damage, false);
        }

        /// <summary>
        /// 清理系统资源。
        /// </summary>
        public override void Cleanup()
        {
            _projectileEntities.Clear();
            base.Cleanup();
        }
    }
}