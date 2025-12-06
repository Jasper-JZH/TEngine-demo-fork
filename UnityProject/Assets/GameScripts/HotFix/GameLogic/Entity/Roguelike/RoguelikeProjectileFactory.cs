using System.Collections.Generic;
using TEngine;
using UnityEngine;
using GameLogic.Entity.Roguelike.Components;
using GameLogic.Entity.Roguelike.Systems;
using GameLogic.Entity.Roguelike.Integration;

namespace GameLogic.Entity.Roguelike
{
    /// <summary>
    /// Roguelike 投射物工厂。
    /// 专门用于创建投射物实体，与 ObjectModule 集成实现 GameObject 的创建和管理。
    /// </summary>
    public static class RoguelikeProjectileFactory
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
        /// 投射物对象池名称。
        /// </summary>
        private const string PROJECTILE_POOL_NAME = "RoguelikeProjectile";

        /// <summary>
        /// 投射物配置缓存。
        /// </summary>
        private static Dictionary<int, RoguelikeProjectileConfigData> _projectileConfigs;

        /// <summary>
        /// 初始化投射物配置缓存。
        /// </summary>
        private static void EnsureProjectileConfigs()
        {
            if (_projectileConfigs != null) return;

            _projectileConfigs = new Dictionary<int, RoguelikeProjectileConfigData>
            {
                {
                    1, new RoguelikeProjectileConfigData
                    {
                        ProjectileId = 1,
                        ProjectileName = "普通子弹",
                        ProjectileType = ProjectileType.Linear,
                        Damage = 10f,
                        Speed = 15f,
                        Lifetime = 3f,
                        CollisionRadius = 0.5f,
                        PrefabPath = "Projectile/Projectile_Normal" // TODO: 【待补充投射物 Prefab 路径】
                    }
                },
                {
                    2, new RoguelikeProjectileConfigData
                    {
                        ProjectileId = 2,
                        ProjectileName = "追踪弹",
                        ProjectileType = ProjectileType.Homing,
                        Damage = 15f,
                        Speed = 10f,
                        Lifetime = 5f,
                        CollisionRadius = 0.5f,
                        HomingTurnSpeed = 180f,
                        PrefabPath = "Projectile/Projectile_Homing" // TODO: 【待补充投射物 Prefab 路径】
                    }
                },
                {
                    3, new RoguelikeProjectileConfigData
                    {
                        ProjectileId = 3,
                        ProjectileName = "穿透弹",
                        ProjectileType = ProjectileType.Linear,
                        Damage = 8f,
                        Speed = 20f,
                        Lifetime = 3f,
                        CollisionRadius = 0.5f,
                        IsPiercing = true,
                        MaxPierceCount = 3,
                        PrefabPath = "Projectile/Projectile_Piercing" // TODO: 【待补充投射物 Prefab 路径】
                    }
                }
            };
        }

        /// <summary>
        /// 创建投射物实体。
        /// </summary>
        /// <param name="world">实体世界</param>
        /// <param name="ownerId">发射者实体ID</param>
        /// <param name="configId">投射物配置ID</param>
        /// <param name="position">初始位置</param>
        /// <param name="direction">飞行方向</param>
        /// <returns>投射物实体</returns>
        public static EntityBase CreateProjectile(EntityWorld world, int ownerId, int configId, Vector3 position, Vector3 direction)
        {
            EnsureProjectileConfigs();
            
            if (!_projectileConfigs.TryGetValue(configId, out var config))
            {
                config = _projectileConfigs[1]; // 使用默认配置
            }

            return CreateProjectile(world, ownerId, config, position, direction);
        }

        /// <summary>
        /// 创建投射物实体（使用配置数据）。
        /// </summary>
        /// <param name="world">实体世界</param>
        /// <param name="ownerId">发射者实体ID</param>
        /// <param name="config">投射物配置</param>
        /// <param name="position">初始位置</param>
        /// <param name="direction">飞行方向</param>
        /// <returns>投射物实体</returns>
        public static EntityBase CreateProjectile(EntityWorld world, int ownerId, RoguelikeProjectileConfigData config, Vector3 position, Vector3 direction)
        {
            var entity = world.CreateEntity();

            // 添加变换组件
            var transformComponent = MemoryPool.Acquire<TransformComponent>();
            transformComponent.Position = position;
            if (direction.sqrMagnitude > 0.01f)
            {
                transformComponent.Rotation = Quaternion.LookRotation(direction);
            }
            entity.AddComponent(transformComponent);

            // 添加移动组件
            var moveComponent = MemoryPool.Acquire<MoveComponent>();
            moveComponent.Speed = config.Speed;
            moveComponent.Velocity = direction.normalized * config.Speed;
            entity.AddComponent(moveComponent);

            // 添加生命周期组件
            var lifetimeComponent = MemoryPool.Acquire<LifetimeComponent>();
            lifetimeComponent.SetLifetime(config.Lifetime);
            entity.AddComponent(lifetimeComponent);

            // 添加投射物组件
            var projectileComponent = MemoryPool.Acquire<ProjectileComponent>();
            projectileComponent.Type = config.ProjectileType;
            projectileComponent.OwnerId = ownerId;
            projectileComponent.Damage = config.Damage;
            projectileComponent.Speed = config.Speed;
            projectileComponent.Direction = direction.normalized;
            projectileComponent.CollisionRadius = config.CollisionRadius;
            projectileComponent.IsPiercing = config.IsPiercing;
            projectileComponent.MaxPierceCount = config.MaxPierceCount;
            projectileComponent.HomingTurnSpeed = config.HomingTurnSpeed;
            entity.AddComponent(projectileComponent);

            // 添加投射物配置引用组件
            var configRefComponent = MemoryPool.Acquire<ProjectileConfigRefComponent>();
            float maxDistance = config.Speed * config.Lifetime; // 根据速度和生命周期计算最大距离
            configRefComponent.Initialize(
                configId: config.ProjectileId,
                speed: config.Speed,
                maxDistance: maxDistance,
                collisionRadius: config.CollisionRadius,
                spawnPosition: position
            );
            entity.AddComponent(configRefComponent);

            // 添加 Roguelike 角色组件
            var actorComponent = MemoryPool.Acquire<RoguelikeActorComponent>();
            actorComponent.ActorType = RoguelikeActorType.Projectile;
            entity.AddComponent(actorComponent);

            // 继承发射者的阵营
            var owner = world.GetEntity(ownerId);
            if (owner != null)
            {
                var ownerActor = owner.GetComponent<RoguelikeActorComponent>();
                if (ownerActor != null)
                {
                    actorComponent.FactionId = ownerActor.FactionId;
                }
            }

            // 创建并绑定 GameObject
            CreateAndBindGameObject((EntityBase)entity, config, position);

            // 通过 EventBridge 发送投射物创建事件
            _eventBridge?.OnEntityCreated((EntityBase)entity);
            
            // 发送投射物发射事件
            GameEvent.Send(RoguelikeProjectileEventDefined.OnProjectileFired, entity.EntityId, ownerId);

            return (EntityBase)entity;
        }

        /// <summary>
        /// 创建追踪投射物实体。
        /// </summary>
        /// <param name="world">实体世界</param>
        /// <param name="ownerId">发射者实体ID</param>
        /// <param name="configId">投射物配置ID</param>
        /// <param name="position">初始位置</param>
        /// <param name="targetId">目标实体ID</param>
        /// <returns>追踪投射物实体</returns>
        public static EntityBase CreateHomingProjectile(EntityWorld world, int ownerId, int configId, Vector3 position, int targetId)
        {
            EnsureProjectileConfigs();
            
            if (!_projectileConfigs.TryGetValue(configId, out var config))
            {
                config = _projectileConfigs[2]; // 使用默认追踪弹配置
            }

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

            var entity = CreateProjectile(world, ownerId, config, position, direction);

            // 设置追踪参数
            var projectile = entity.GetComponent<ProjectileComponent>();
            if (projectile != null)
            {
                projectile.TargetId = targetId;
                projectile.Type = ProjectileType.Homing;
            }

            return entity;
        }

        /// <summary>
        /// 创建穿透投射物实体。
        /// </summary>
        /// <param name="world">实体世界</param>
        /// <param name="ownerId">发射者实体ID</param>
        /// <param name="configId">投射物配置ID</param>
        /// <param name="position">初始位置</param>
        /// <param name="direction">飞行方向</param>
        /// <param name="maxPierceCount">最大穿透次数</param>
        /// <returns>穿透投射物实体</returns>
        public static EntityBase CreatePiercingProjectile(EntityWorld world, int ownerId, int configId, Vector3 position, Vector3 direction, int maxPierceCount = 3)
        {
            EnsureProjectileConfigs();
            
            if (!_projectileConfigs.TryGetValue(configId, out var config))
            {
                config = _projectileConfigs[3]; // 使用默认穿透弹配置
            }

            // 创建穿透投射物配置的副本并修改穿透次数
            var piercingConfig = new RoguelikeProjectileConfigData
            {
                ProjectileId = config.ProjectileId,
                ProjectileName = config.ProjectileName,
                ProjectileType = config.ProjectileType,
                Damage = config.Damage,
                Speed = config.Speed,
                Lifetime = config.Lifetime,
                CollisionRadius = config.CollisionRadius,
                IsPiercing = true,
                MaxPierceCount = maxPierceCount,
                HomingTurnSpeed = config.HomingTurnSpeed,
                PrefabPath = config.PrefabPath
            };

            var entity = CreateProjectile(world, ownerId, piercingConfig, position, direction);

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
        /// 创建并绑定 GameObject 到实体。
        /// </summary>
        /// <param name="entity">实体</param>
        /// <param name="config">投射物配置</param>
        /// <param name="position">初始位置</param>
        private static void CreateAndBindGameObject(EntityBase entity, RoguelikeProjectileConfigData config, Vector3 position)
        {
            try
            {
                // 使用 ResourceModule 加载 Prefab
                var resourceModule = GameModule.Resource;
                if (resourceModule != null && !string.IsNullOrEmpty(config.PrefabPath))
                {
                    // 尝试从对象池获取
                    var gameObject = resourceModule.LoadGameObject(config.PrefabPath);
                    
                    if (gameObject != null)
                    {
                        // 设置位置
                        gameObject.transform.position = position;
                        
                        // 绑定到实体
                        RoguelikeEntityFactory.BindGameObject(entity, gameObject);
                        
                        // 添加到对象池管理
                        // TODO: 【待补充对象池管理逻辑】
                    }
                    else
                    {
                        Log.Warning($"Failed to load projectile prefab: {config.PrefabPath}");
                    }
                }
            }
            catch (System.Exception ex)
            {
                Log.Error($"Error creating projectile GameObject: {ex.Message}");
            }
        }

        /// <summary>
        /// 获取投射物配置。
        /// </summary>
        /// <param name="configId">配置ID</param>
        /// <returns>投射物配置</returns>
        public static RoguelikeProjectileConfigData GetProjectileConfig(int configId)
        {
            EnsureProjectileConfigs();
            return _projectileConfigs.TryGetValue(configId, out var config) ? config : _projectileConfigs[1];
        }

        /// <summary>
        /// 获取所有投射物配置。
        /// </summary>
        /// <returns>投射物配置列表</returns>
        public static IEnumerable<RoguelikeProjectileConfigData> GetAllProjectileConfigs()
        {
            EnsureProjectileConfigs();
            return _projectileConfigs.Values;
        }
    }

    /// <summary>
    /// Roguelike 投射物配置数据结构（MVP 简化版）。
    /// 后续由 Luban 生成的配置类替代。
    /// </summary>
    public class RoguelikeProjectileConfigData
    {
        /// <summary>
        /// 投射物 ID。
        /// </summary>
        public int ProjectileId { get; set; }

        /// <summary>
        /// 投射物名称。
        /// </summary>
        public string ProjectileName { get; set; }

        /// <summary>
        /// 投射物类型。
        /// </summary>
        public ProjectileType ProjectileType { get; set; } = ProjectileType.Linear;

        /// <summary>
        /// 伤害值。
        /// </summary>
        public float Damage { get; set; }

        /// <summary>
        /// 飞行速度。
        /// </summary>
        public float Speed { get; set; } = 10f;

        /// <summary>
        /// 存活时间。
        /// </summary>
        public float Lifetime { get; set; } = 3f;

        /// <summary>
        /// 碰撞半径。
        /// </summary>
        public float CollisionRadius { get; set; } = 0.5f;

        /// <summary>
        /// 是否可穿透。
        /// </summary>
        public bool IsPiercing { get; set; }

        /// <summary>
        /// 最大穿透次数。
        /// </summary>
        public int MaxPierceCount { get; set; } = 1;

        /// <summary>
        /// 追踪转向速度（度/秒）。
        /// </summary>
        public float HomingTurnSpeed { get; set; } = 180f;

        /// <summary>
        /// Prefab 资源路径。
        /// </summary>
        public string PrefabPath { get; set; }
    }
}