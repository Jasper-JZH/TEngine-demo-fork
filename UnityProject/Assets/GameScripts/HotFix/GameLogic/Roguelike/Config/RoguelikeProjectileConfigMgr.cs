using System.Collections.Generic;
using GameLogic;
using GameLogic.Entity.Roguelike;

namespace GameLogic.Roguelike.Config
{
    /// <summary>
    /// Roguelike 投射物配置管理器。
    /// 遵循项目规范，封装对投射物配置的访问。
    /// </summary>
    public class RoguelikeProjectileConfigMgr : Singleton<RoguelikeProjectileConfigMgr>
    {
        // TODO: 【待补充 Luban 配置表 TbRoguelikeProjectile】
        // 当 Luban 配置表生成后，取消下方注释并实现真实访问逻辑。
        // private TbRoguelikeProjectile TbRoguelikeProjectile => ConfigLoader.Instance.Tables.TbRoguelikeProjectile;

        private Dictionary<int, RoguelikeProjectileConfigData> _defaultProjectiles;

        /// <summary>
        /// 初始化默认投射物配置（MVP 阶段使用）。
        /// </summary>
        private void EnsureDefaultProjectiles()
        {
            if (_defaultProjectiles != null) return;

            _defaultProjectiles = new Dictionary<int, RoguelikeProjectileConfigData>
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
                },
                {
                    4, new RoguelikeProjectileConfigData
                    {
                        ProjectileId = 4,
                        ProjectileName = "散射弹",
                        ProjectileType = ProjectileType.Spread,
                        Damage = 6f,
                        Speed = 12f,
                        Lifetime = 2.5f,
                        CollisionRadius = 0.4f,
                        SpreadAngle = 30f,
                        SpreadCount = 5,
                        PrefabPath = "Projectile/Projectile_Spread" // TODO: 【待补充投射物 Prefab 路径】
                    }
                },
                {
                    5, new RoguelikeProjectileConfigData
                    {
                        ProjectileId = 5,
                        ProjectileName = "抛物弹",
                        ProjectileType = ProjectileType.Parabolic,
                        Damage = 20f,
                        Speed = 8f,
                        Lifetime = 4f,
                        CollisionRadius = 0.6f,
                        Gravity = 9.8f,
                        PrefabPath = "Projectile/Projectile_Parabolic" // TODO: 【待补充投射物 Prefab 路径】
                    }
                }
            };
        }

        /// <summary>
        /// 获取指定投射物配置。
        /// </summary>
        /// <param name="projectileId">投射物 ID</param>
        /// <returns>投射物配置</returns>
        public RoguelikeProjectileConfigData GetProjectileConfig(int projectileId)
        {
            // TODO: 【待补充 Luban 配置表 TbRoguelikeProjectile】
            // return TbRoguelikeProjectile.Get(projectileId);

            EnsureDefaultProjectiles();
            return _defaultProjectiles.TryGetValue(projectileId, out var config) ? config : GetDefaultProjectile();
        }

        /// <summary>
        /// 获取默认投射物配置（用于 Demo 测试）。
        /// </summary>
        /// <returns>默认投射物配置</returns>
        public RoguelikeProjectileConfigData GetDefaultProjectile()
        {
            EnsureDefaultProjectiles();
            return _defaultProjectiles[1];
        }

        /// <summary>
        /// 获取所有投射物配置。
        /// </summary>
        /// <returns>投射物配置列表</returns>
        public IEnumerable<RoguelikeProjectileConfigData> GetAllProjectiles()
        {
            EnsureDefaultProjectiles();
            return _defaultProjectiles.Values;
        }

        /// <summary>
        /// 根据类型获取投射物配置列表。
        /// </summary>
        /// <param name="projectileType">投射物类型</param>
        /// <returns>指定类型的投射物配置列表</returns>
        public IEnumerable<RoguelikeProjectileConfigData> GetProjectilesByType(ProjectileType projectileType)
        {
            EnsureDefaultProjectiles();
            foreach (var config in _defaultProjectiles.Values)
            {
                if (config.ProjectileType == projectileType)
                {
                    yield return config;
                }
            }
        }

        /// <summary>
        /// 获取随机投射物配置。
        /// </summary>
        /// <param name="excludeTypes">要排除的投射物类型</param>
        /// <returns>随机投射物配置</returns>
        public RoguelikeProjectileConfigData GetRandomProjectile(params ProjectileType[] excludeTypes)
        {
            EnsureDefaultProjectiles();
            
            var availableConfigs = new List<RoguelikeProjectileConfigData>();
            foreach (var config in _defaultProjectiles.Values)
            {
                bool shouldExclude = false;
                foreach (var excludeType in excludeTypes)
                {
                    if (config.ProjectileType == excludeType)
                    {
                        shouldExclude = true;
                        break;
                    }
                }
                
                if (!shouldExclude)
                {
                    availableConfigs.Add(config);
                }
            }
            
            if (availableConfigs.Count == 0)
            {
                return GetDefaultProjectile();
            }
            
            int randomIndex = UnityEngine.Random.Range(0, availableConfigs.Count);
            return availableConfigs[randomIndex];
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
        /// 散射角度（度）。
        /// </summary>
        public float SpreadAngle { get; set; } = 30f;

        /// <summary>
        /// 散射数量。
        /// </summary>
        public int SpreadCount { get; set; } = 3;

        /// <summary>
        /// 重力（用于抛物线投射物）。
        /// </summary>
        public float Gravity { get; set; } = 9.8f;

        /// <summary>
        /// Prefab 资源路径。
        /// </summary>
        public string PrefabPath { get; set; }
    }
}