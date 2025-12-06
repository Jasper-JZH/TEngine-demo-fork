using System;
using UnityEngine;
using GameLogic.Entity;
using GameLogic.Entity.Roguelike;
using GameLogic.Entity.Roguelike.Components;
using GameLogic.Entity.Roguelike.Systems;
using TEngine;
using GameLogic.Entity.Core.Systems;

namespace GameLogic.Entity.Roguelike
{
    /// <summary>
    /// Roguelike 实体工厂。
    /// 提供创建各种 Roguelike 实体的便捷方法。
    /// </summary>
    public static class RoguelikeEntityFactory
    {
        private static GameLogic.Entity.Roguelike.Integration.RoguelikeEntityEventBridge _eventBridge;
        
        /// <summary>
        /// 设置 EventBridge 实例。
        /// </summary>
        /// <param name="eventBridge">EventBridge 实例</param>
        public static void SetEventBridge(GameLogic.Entity.Roguelike.Integration.RoguelikeEntityEventBridge eventBridge)
        {
            _eventBridge = eventBridge;
        }
        /// <summary>
        /// 玩家阵营ID。
        /// </summary>
        public const int PlayerFactionId = 1;

        /// <summary>
        /// 敌人阵营ID。
        /// </summary>
        public const int EnemyFactionId = 2;

        /// <summary>
        /// 创建玩家实体。
        /// </summary>
        /// <param name="world">实体世界</param>
        /// <param name="position">初始位置</param>
        /// <param name="maxHealth">最大生命值</param>
        /// <param name="attack">攻击力</param>
        /// <param name="defense">防御力</param>
        /// <param name="moveSpeed">移动速度</param>
        /// <returns>玩家实体</returns>
        public static EntityBase CreatePlayer(EntityWorld world, Vector3 position,
            float maxHealth = 100f, float attack = 10f, float defense = 5f, float moveSpeed = 5f)
        {
            var entity = world.CreateEntity();

            // 添加变换组件
            var transform = MemoryPool.Acquire<TransformComponent>();
            transform.Position = position;
            entity.AddComponent(transform);

            // 添加移动组件
            var move = MemoryPool.Acquire<MoveComponent>();
            move.Speed = moveSpeed;
            entity.AddComponent(move);

            // 添加生命值组件
            var health = MemoryPool.Acquire<HealthComponent>();
            health.MaxHp = (int)maxHealth;
            health.CurrentHp = (int)maxHealth;
            entity.AddComponent(health);

            // 添加战斗组件
            var combat = MemoryPool.Acquire<CombatComponent>();
            combat.BaseAttack = attack;
            combat.BaseDefense = defense;
            combat.AttackRange = 1.5f;
            combat.AttackInterval = 0.5f;
            entity.AddComponent(combat);

            // 添加属性组件（Core层）
            var stats = MemoryPool.Acquire<StatsComponent>();
            stats.Level = 1;
            stats.Attack = attack;
            stats.Defense = defense;
            stats.MoveSpeedMultiplier = 1f;
            stats.CurrentExp = 0;
            stats.ExpToNextLevel = 100;
            entity.AddComponent(stats);

            // 添加玩家属性配置引用组件（Roguelike层）
            var playerStatsConfig = MemoryPool.Acquire<PlayerStatsConfigRefComponent>();
            playerStatsConfig.Initialize(
                configId: 1, // 默认配置ID
                baseAttack: attack,
                baseDefense: defense,
                baseMoveSpeed: moveSpeed,
                growthRate: 0.1f, // 每级成长10%
                currentLevel: 1
            );
            entity.AddComponent(playerStatsConfig);

            // 添加 Roguelike 角色组件
            var actor = MemoryPool.Acquire<RoguelikeActorComponent>();
            actor.ActorType = RoguelikeActorType.Player;
            actor.FactionId = PlayerFactionId;
            actor.Level = 1;
            entity.AddComponent(actor);

            // 通过 EventBridge 发送实体创建事件
            _eventBridge?.OnEntityCreated(entity);

            return (EntityBase)entity;
        }

        /// <summary>
        /// 创建敌人实体。
        /// </summary>
        /// <param name="world">实体世界</param>
        /// <param name="configId">配置ID</param>
        /// <param name="position">初始位置</param>
        /// <param name="maxHealth">最大生命值</param>
        /// <param name="attack">攻击力</param>
        /// <param name="defense">防御力</param>
        /// <param name="moveSpeed">移动速度</param>
        /// <returns>敌人实体</returns>
        public static EntityBase CreateEnemy(EntityWorld world, int configId, Vector3 position,
            float maxHealth = 50f, float attack = 5f, float defense = 2f, float moveSpeed = 3f)
        {
            // 使用 RoguelikeEnemyFactory 创建敌人实体
            // 暂时直接创建敌人实体，等待RoguelikeEnemyFactory实现
            var enemyEntity = world.CreateEntity();

            // 添加变换组件
            var enemyTransform = MemoryPool.Acquire<TransformComponent>();
            enemyTransform.Position = position;
            enemyEntity.AddComponent(enemyTransform);

            // 添加移动组件
            var enemyMove = MemoryPool.Acquire<MoveComponent>();
            enemyMove.Speed = moveSpeed;
            enemyEntity.AddComponent(enemyMove);

            // 添加生命值组件
            var enemyHealth = MemoryPool.Acquire<HealthComponent>();
            enemyHealth.MaxHp = (int)maxHealth;
            enemyHealth.CurrentHp = (int)maxHealth;
            enemyEntity.AddComponent(enemyHealth);

            // 添加战斗组件
            var enemyCombat = MemoryPool.Acquire<CombatComponent>();
            enemyCombat.BaseAttack = attack;
            enemyCombat.BaseDefense = defense;
            enemyCombat.AttackRange = 1.0f;
            enemyCombat.AttackInterval = 1.0f;
            enemyEntity.AddComponent(enemyCombat);

            // 添加 Roguelike 角色组件
            var enemyActor = MemoryPool.Acquire<RoguelikeActorComponent>();
            enemyActor.ActorType = RoguelikeActorType.Enemy;
            enemyActor.ConfigId = configId;
            enemyActor.FactionId = EnemyFactionId;
            enemyEntity.AddComponent(enemyActor);

            // 通过 EventBridge 发送实体创建事件
            _eventBridge?.OnEntityCreated(enemyEntity);

            return (EntityBase)enemyEntity;
        }

        /// <summary>
        /// 创建投射物实体。
        /// </summary>
        /// <param name="world">实体世界</param>
        /// <param name="ownerId">发射者实体ID</param>
        /// <param name="position">初始位置</param>
        /// <param name="direction">飞行方向</param>
        /// <param name="damage">伤害值</param>
        /// <param name="speed">飞行速度</param>
        /// <param name="lifetime">存活时间</param>
        /// <param name="type">投射物类型</param>
        /// <returns>投射物实体</returns>
        public static EntityBase CreateProjectile(EntityWorld world, int ownerId, Vector3 position,
            Vector3 direction, float damage, float speed = 15f, float lifetime = 3f,
            ProjectileType type = ProjectileType.Linear)
        {
            // 暂时直接创建投射物实体，等待RoguelikeProjectileFactory实现
            var projectileEntity = world.CreateEntity();

            // 添加变换组件
            var projectileTransform = MemoryPool.Acquire<TransformComponent>();
            projectileTransform.Position = position;
            if (direction.sqrMagnitude > 0.01f)
            {
                projectileTransform.Rotation = Quaternion.LookRotation(direction);
            }
            projectileEntity.AddComponent(projectileTransform);

            // 添加移动组件
            var projectileMove = MemoryPool.Acquire<MoveComponent>();
            projectileMove.Speed = speed;
            projectileMove.Velocity = direction.normalized * speed;
            projectileEntity.AddComponent(projectileMove);

            // 添加生命周期组件
            var lifetimeComp = MemoryPool.Acquire<LifetimeComponent>();
            lifetimeComp.SetLifetime(lifetime);
            projectileEntity.AddComponent(lifetimeComp);

            // 添加投射物组件
            var projectile = MemoryPool.Acquire<ProjectileComponent>();
            projectile.Type = type;
            projectile.OwnerId = ownerId;
            projectile.Damage = damage;
            projectile.Speed = speed;
            projectile.Direction = direction.normalized;
            projectileEntity.AddComponent(projectile);

            // 添加投射物配置引用组件
            var configRefComponent = MemoryPool.Acquire<ProjectileConfigRefComponent>();
            float maxDistance = speed * lifetime; // 根据速度和生命周期计算最大距离
            configRefComponent.Initialize(
                configId: 0, // 默认配置ID
                speed: speed,
                maxDistance: maxDistance,
                collisionRadius: 0.5f, // 默认碰撞半径
                spawnPosition: position
            );
            projectileEntity.AddComponent(configRefComponent);

            // 添加 Roguelike 角色组件
            var projectileActor = MemoryPool.Acquire<RoguelikeActorComponent>();
            projectileActor.ActorType = RoguelikeActorType.Projectile;
            projectileEntity.AddComponent(projectileActor);

            // 继承发射者的阵营
            var owner = world.GetEntity(ownerId);
            if (owner != null)
            {
                var ownerActor = owner.GetComponent<RoguelikeActorComponent>();
                if (ownerActor != null)
                {
                    projectileActor.FactionId = ownerActor.FactionId;
                }
            }

            // 发送投射物发射事件
            GameEvent.Send(RoguelikeProjectileEventDefined.OnProjectileFired, projectileEntity.EntityId, ownerId);

            return (EntityBase)projectileEntity;
        }

        /// <summary>
        /// 创建追踪投射物实体。
        /// </summary>
        /// <param name="world">实体世界</param>
        /// <param name="ownerId">发射者实体ID</param>
        /// <param name="targetId">目标实体ID</param>
        /// <param name="position">初始位置</param>
        /// <param name="damage">伤害值</param>
        /// <param name="speed">飞行速度</param>
        /// <param name="lifetime">存活时间</param>
        /// <param name="turnSpeed">转向速度（度/秒）</param>
        /// <returns>追踪投射物实体</returns>
        public static EntityBase CreateHomingProjectile(EntityWorld world, int ownerId, int targetId,
            Vector3 position, float damage, float speed = 10f, float lifetime = 5f, float turnSpeed = 180f)
        {
            var target = world.GetEntity(targetId);
            Vector3 direction = Vector3.forward;

            if (target != null)
            {
                var targetTransform = target.GetComponent<TransformComponent>();
                if (targetTransform != null)
                {
                    direction = (targetTransform.Position - position).normalized;
                }
            }

            var entity = CreateProjectile(world, ownerId, position, direction, damage, speed, lifetime, ProjectileType.Homing);

            // 设置追踪参数
            var projectile = entity.GetComponent<ProjectileComponent>();
            if (projectile != null)
            {
                projectile.TargetId = targetId;
                projectile.HomingTurnSpeed = turnSpeed;
            }

            return entity;
        }

        /// <summary>
        /// 创建穿透投射物实体。
        /// </summary>
        /// <param name="world">实体世界</param>
        /// <param name="ownerId">发射者实体ID</param>
        /// <param name="position">初始位置</param>
        /// <param name="direction">飞行方向</param>
        /// <param name="damage">伤害值</param>
        /// <param name="maxPierceCount">最大穿透次数</param>
        /// <param name="speed">飞行速度</param>
        /// <param name="lifetime">存活时间</param>
        /// <returns>穿透投射物实体</returns>
        public static EntityBase CreatePiercingProjectile(EntityWorld world, int ownerId, Vector3 position,
            Vector3 direction, float damage, int maxPierceCount = 3, float speed = 15f, float lifetime = 3f)
        {
            var entity = CreateProjectile(world, ownerId, position, direction, damage, speed, lifetime);

            // 设置穿透参数
            var projectile = entity.GetComponent<ProjectileComponent>();
            if (projectile != null)
            {
                projectile.IsPiercing = true;
                projectile.MaxPierceCount = maxPierceCount;
            }

            return entity;
        }

        /// <summary>
        /// 绑定 Unity GameObject 到实体。
        /// </summary>
        /// <param name="entity">实体</param>
        /// <param name="gameObject">Unity GameObject</param>
        public static void BindGameObject(EntityBase entity, GameObject gameObject)
        {
            if (entity == null || gameObject == null) return;

            var transform = entity.GetComponent<TransformComponent>();
            if (transform != null)
            {
                // TransformComponent没有UnityTransform属性，暂时注释
                // transform.UnityTransform = gameObject.transform;
                transform.Position = gameObject.transform.position;
                transform.Rotation = gameObject.transform.rotation;
                transform.Scale = gameObject.transform.localScale;
            }
        }
    }
}