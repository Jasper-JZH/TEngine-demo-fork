using System.Collections.Generic;
using TEngine;
using UnityEngine;

namespace GameLogic.Entity.Roguelike
{
    /// <summary>
    /// Roguelike 投射物系统。
    /// 处理投射物的移动、碰撞检测和伤害逻辑。
    /// </summary>
    public class RoguelikeProjectileSystem : SystemBase
    {
        private readonly List<EntityBase> _projectiles = new List<EntityBase>();
        private readonly List<EntityBase> _toDestroy = new List<EntityBase>();
        private RoguelikeCombatSystem _combatSystem;

        public override void OnInit()
        {
            _combatSystem = World.GetSystem<RoguelikeCombatSystem>();
        }

        public override void OnUpdate(float deltaTime)
        {
            _projectiles.Clear();
            _toDestroy.Clear();

            // 获取所有投射物
            var allEntities = World.GetAllEntities();
            foreach (var entity in allEntities)
            {
                if (entity.HasComponent<ProjectileComponent>())
                {
                    _projectiles.Add(entity);
                }
            }

            // 处理每个投射物
            foreach (var projectile in _projectiles)
            {
                ProcessProjectile(projectile, deltaTime);
            }

            // 销毁需要销毁的投射物
            foreach (var projectile in _toDestroy)
            {
                projectile.MarkForDestroy();
            }
        }

        private void ProcessProjectile(EntityBase projectile, float deltaTime)
        {
            var projComp = projectile.GetComponent<ProjectileComponent>();
            var transform = projectile.GetComponent<TransformComponent>();
            var move = projectile.GetComponent<MoveComponent>();

            if (projComp == null || transform == null) return;

            // 根据投射物类型处理移动
            switch (projComp.Type)
            {
                case ProjectileType.Linear:
                    ProcessLinearMovement(projectile, projComp, transform, move, deltaTime);
                    break;
                case ProjectileType.Homing:
                    ProcessHomingMovement(projectile, projComp, transform, move, deltaTime);
                    break;
                default:
                    ProcessLinearMovement(projectile, projComp, transform, move, deltaTime);
                    break;
            }

            // 碰撞检测
            CheckCollisions(projectile, projComp, transform);
        }

        private void ProcessLinearMovement(EntityBase projectile, ProjectileComponent projComp, 
            TransformComponent transform, MoveComponent move, float deltaTime)
        {
            if (move != null)
            {
                // 使用 MoveComponent 的速度
                move.Velocity = projComp.Direction * projComp.Speed;
            }
            else
            {
                // 直接更新位置
                transform.Position += projComp.Direction * projComp.Speed * deltaTime;
                if (transform.UnityTransform != null)
                {
                    transform.UnityTransform.position = transform.Position;
                }
            }
        }

        private void ProcessHomingMovement(EntityBase projectile, ProjectileComponent projComp,
            TransformComponent transform, MoveComponent move, float deltaTime)
        {
            // 获取目标位置
            var target = World.GetEntity(projComp.TargetId);
            if (target == null)
            {
                // 目标不存在，转为直线飞行
                ProcessLinearMovement(projectile, projComp, transform, move, deltaTime);
                return;
            }

            var targetTransform = target.GetComponent<TransformComponent>();
            if (targetTransform == null)
            {
                ProcessLinearMovement(projectile, projComp, transform, move, deltaTime);
                return;
            }

            // 计算朝向目标的方向
            Vector3 toTarget = (targetTransform.Position - transform.Position).normalized;
            
            // 平滑转向
            float turnAmount = projComp.HomingTurnSpeed * deltaTime;
            projComp.Direction = Vector3.RotateTowards(projComp.Direction, toTarget, 
                turnAmount * Mathf.Deg2Rad, 0f).normalized;

            // 应用移动
            if (move != null)
            {
                move.Velocity = projComp.Direction * projComp.Speed;
            }
            else
            {
                transform.Position += projComp.Direction * projComp.Speed * deltaTime;
                if (transform.UnityTransform != null)
                {
                    transform.UnityTransform.position = transform.Position;
                }
            }

            // 更新朝向
            if (projComp.Direction.sqrMagnitude > 0.01f)
            {
                transform.Rotation = Quaternion.LookRotation(projComp.Direction);
                if (transform.UnityTransform != null)
                {
                    transform.UnityTransform.rotation = transform.Rotation;
                }
            }
        }

        private void CheckCollisions(EntityBase projectile, ProjectileComponent projComp, TransformComponent transform)
        {
            if (projComp.HasHit && !projComp.CanPierce)
            {
                return;
            }

            var allEntities = World.GetAllEntities();
            foreach (var other in allEntities)
            {
                if (other.EntityId == projectile.EntityId) continue;
                if (other.EntityId == projComp.OwnerId) continue; // 不碰撞发射者

                // 检查是否为敌对目标
                if (_combatSystem != null && !_combatSystem.AreHostile(projComp.OwnerId, other.EntityId))
                {
                    continue;
                }

                var otherTransform = other.GetComponent<TransformComponent>();
                var otherHealth = other.GetComponent<HealthComponent>();

                if (otherTransform == null || otherHealth == null) continue;

                // 简单的球形碰撞检测
                float distance = Vector3.Distance(transform.Position, otherTransform.Position);
                if (distance <= projComp.CollisionRadius + 0.5f) // 0.5f 为目标的默认碰撞半径
                {
                    OnProjectileHit(projectile, projComp, other, otherHealth);

                    if (!projComp.CanPierce)
                    {
                        _toDestroy.Add(projectile);
                        return;
                    }
                }
            }
        }

        private void OnProjectileHit(EntityBase projectile, ProjectileComponent projComp, 
            EntityBase target, HealthComponent targetHealth)
        {
            projComp.HasHit = true;

            // 造成伤害
            float actualDamage = targetHealth.TakeDamage(projComp.Damage);

            // 发送命中事件
            GameEvent.Send(RoguelikeProjectileEventDefined.OnProjectileHit, 
                projectile.EntityId, target.EntityId, actualDamage);

            if (projComp.IsPiercing)
            {
                projComp.RecordPierce();
            }

            // 检查目标是否死亡
            if (targetHealth.IsDead)
            {
                GameEvent.Send(RoguelikeCombatEventDefined.OnEnemyKilled, projComp.OwnerId, target.EntityId);
            }
        }

        public override void OnDestroy()
        {
            _projectiles.Clear();
            _toDestroy.Clear();
            _combatSystem = null;
        }
    }

    /// <summary>
    /// Roguelike 投射物事件定义。
    /// </summary>
    public static class RoguelikeProjectileEventDefined
    {
        /// <summary>
        /// 投射物命中事件。参数：projectileId (int), targetId (int), damage (float)
        /// </summary>
        public static readonly int OnProjectileHit = RuntimeId.ToRuntimeId("RoguelikeProjectileEventDefined.OnProjectileHit");

        /// <summary>
        /// 投射物发射事件。参数：projectileId (int), ownerId (int)
        /// </summary>
        public static readonly int OnProjectileFired = RuntimeId.ToRuntimeId("RoguelikeProjectileEventDefined.OnProjectileFired");
    }
}