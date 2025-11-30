using System.Collections.Generic;
using TEngine;
using UnityEngine;

namespace GameLogic.Entity.Roguelike
{
    /// <summary>
    /// Roguelike 敌人工厂。
    /// 专门用于创建敌人实体，与 RoguelikeEntityFactory 和 RoguelikeEnemyConfigMgr 集成。
    /// </summary>
    public static class RoguelikeEnemyFactory
    {
        /// <summary>
        /// 创建敌人实体。
        /// </summary>
        /// <param name="world">实体世界</param>
        /// <param name="configId">敌人配置ID</param>
        /// <param name="level">敌人等级</param>
        /// <param name="position">初始位置</param>
        /// <returns>敌人实体</returns>
        public static EntityBase CreateEnemy(EntityWorld world, int configId, int level, Vector3 position)
        {
            // 获取敌人配置
            var enemyConfig = GameLogic.Roguelike.Config.RoguelikeEnemyConfigMgr.Instance.GetEnemyConfig(configId);
            
            // 计算等级加成
            float levelMultiplier = 1f + (level - 1) * 0.1f; // 每级增加10%属性
            
            // 创建基础敌人实体
            var entity = RoguelikeEntityFactory.CreateEnemy(
                world, 
                configId, 
                position,
                enemyConfig.BaseHp * levelMultiplier,
                enemyConfig.BaseDamage * levelMultiplier,
                enemyConfig.BaseDamage * 0.2f * levelMultiplier, // 防御力为伤害的20%
                enemyConfig.MoveSpeed
            );

            // 设置等级信息
            var actorComponent = entity.GetComponent<RoguelikeActorComponent>();
            if (actorComponent != null)
            {
                actorComponent.Level = level;
            }

            // 创建并绑定 GameObject
            CreateAndBindGameObject(entity, enemyConfig, position);

            // 发送敌人生成事件
            GameEvent.Send(GameLogic.Roguelike.RoguelikeEventDefined.OnRoguelikeEnemySpawn, entity.EntityId);

            return entity;
        }

        /// <summary>
        /// 创建敌人实体（使用指定属性）。
        /// </summary>
        /// <param name="world">实体世界</param>
        /// <param name="configId">敌人配置ID</param>
        /// <param name="level">敌人等级</param>
        /// <param name="position">初始位置</param>
        /// <param name="maxHealth">最大生命值</param>
        /// <param name="attack">攻击力</param>
        /// <param name="defense">防御力</param>
        /// <param name="moveSpeed">移动速度</param>
        /// <returns>敌人实体</returns>
        public static EntityBase CreateEnemy(EntityWorld world, int configId, int level, Vector3 position,
            float maxHealth, float attack, float defense, float moveSpeed)
        {
            // 获取敌人配置
            var enemyConfig = GameLogic.Roguelike.Config.RoguelikeEnemyConfigMgr.Instance.GetEnemyConfig(configId);
            
            // 创建基础敌人实体
            var entity = RoguelikeEntityFactory.CreateEnemy(
                world, 
                configId, 
                position,
                maxHealth,
                attack,
                defense,
                moveSpeed
            );

            // 设置等级信息
            var actorComponent = entity.GetComponent<RoguelikeActorComponent>();
            if (actorComponent != null)
            {
                actorComponent.Level = level;
            }

            // 创建并绑定 GameObject
            CreateAndBindGameObject(entity, enemyConfig, position);

            // 发送敌人生成事件
            GameEvent.Send(GameLogic.Roguelike.RoguelikeEventDefined.OnRoguelikeEnemySpawn, entity.EntityId);

            return entity;
        }

        /// <summary>
        /// 创建精英敌人实体。
        /// </summary>
        /// <param name="world">实体世界</param>
        /// <param name="configId">敌人配置ID</param>
        /// <param name="level">敌人等级</param>
        /// <param name="position">初始位置</param>
        /// <returns>精英敌人实体</returns>
        public static EntityBase CreateEliteEnemy(EntityWorld world, int configId, int level, Vector3 position)
        {
            // 获取敌人配置
            var enemyConfig = GameLogic.Roguelike.Config.RoguelikeEnemyConfigMgr.Instance.GetEnemyConfig(configId);
            
            // 精英敌人属性加成
            float eliteMultiplier = 2f; // 精英敌人属性翻倍
            float levelMultiplier = 1f + (level - 1) * 0.15f; // 每级增加15%属性
            
            // 创建精英敌人实体
            var entity = CreateEnemy(
                world, 
                configId, 
                level,
                position,
                enemyConfig.BaseHp * eliteMultiplier * levelMultiplier,
                enemyConfig.BaseDamage * eliteMultiplier * levelMultiplier,
                enemyConfig.BaseDamage * 0.3f * eliteMultiplier * levelMultiplier, // 防御力为伤害的30%
                enemyConfig.MoveSpeed * 1.2f // 移动速度增加20%
            );

            // 标记为精英敌人
            var actorComponent = entity.GetComponent<RoguelikeActorComponent>();
            if (actorComponent != null)
            {
                // TODO: 【待补充精英敌人标记逻辑】
                // 可以通过添加特殊组件或修改现有组件来标记精英敌人
            }

            return entity;
        }

        /// <summary>
        /// 创建Boss敌人实体。
        /// </summary>
        /// <param name="world">实体世界</param>
        /// <param name="configId">敌人配置ID</param>
        /// <param name="level">敌人等级</param>
        /// <param name="position">初始位置</param>
        /// <returns>Boss敌人实体</returns>
        public static EntityBase CreateBossEnemy(EntityWorld world, int configId, int level, Vector3 position)
        {
            // 获取敌人配置
            var enemyConfig = GameLogic.Roguelike.Config.RoguelikeEnemyConfigMgr.Instance.GetEnemyConfig(configId);
            
            // Boss敌人属性加成
            float bossMultiplier = 5f; // Boss敌人属性翻5倍
            float levelMultiplier = 1f + (level - 1) * 0.2f; // 每级增加20%属性
            
            // 创建Boss敌人实体
            var entity = CreateEnemy(
                world, 
                configId, 
                level,
                position,
                enemyConfig.BaseHp * bossMultiplier * levelMultiplier,
                enemyConfig.BaseDamage * bossMultiplier * levelMultiplier,
                enemyConfig.BaseDamage * 0.5f * bossMultiplier * levelMultiplier, // 防御力为伤害的50%
                enemyConfig.MoveSpeed * 0.8f // 移动速度降低20%（Boss通常移动较慢）
            );

            // 标记为Boss敌人
            var actorComponent = entity.GetComponent<RoguelikeActorComponent>();
            if (actorComponent != null)
            {
                // TODO: 【待补充Boss敌人标记逻辑】
                // 可以通过添加特殊组件或修改现有组件来标记Boss敌人
            }

            return entity;
        }

        /// <summary>
        /// 批量创建敌人实体。
        /// </summary>
        /// <param name="world">实体世界</param>
        /// <param name="enemyConfigs">敌人配置列表（配置ID和位置）</param>
        /// <param name="level">敌人等级</param>
        /// <returns>敌人实体列表</returns>
        public static List<EntityBase> CreateEnemies(EntityWorld world, List<(int configId, Vector3 position)> enemyConfigs, int level)
        {
            var enemies = new List<EntityBase>();
            
            foreach (var (configId, position) in enemyConfigs)
            {
                var enemy = CreateEnemy(world, configId, level, position);
                if (enemy != null)
                {
                    enemies.Add(enemy);
                }
            }
            
            return enemies;
        }

        /// <summary>
        /// 创建并绑定 GameObject 到实体。
        /// </summary>
        /// <param name="entity">实体</param>
        /// <param name="config">敌人配置</param>
        /// <param name="position">初始位置</param>
        private static void CreateAndBindGameObject(EntityBase entity, GameLogic.Roguelike.Config.RoguelikeEnemyConfigData config, Vector3 position)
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
                        Log.Warning($"Failed to load enemy prefab: {config.PrefabPath}");
                    }
                }
            }
            catch (System.Exception ex)
            {
                Log.Error($"Error creating enemy GameObject: {ex.Message}");
            }
        }

        /// <summary>
        /// 获取敌人配置。
        /// </summary>
        /// <param name="configId">配置ID</param>
        /// <returns>敌人配置</returns>
        public static GameLogic.Roguelike.Config.RoguelikeEnemyConfigData GetEnemyConfig(int configId)
        {
            return GameLogic.Roguelike.Config.RoguelikeEnemyConfigMgr.Instance.GetEnemyConfig(configId);
        }

        /// <summary>
        /// 获取所有敌人配置。
        /// </summary>
        /// <returns>敌人配置列表</returns>
        public static IEnumerable<GameLogic.Roguelike.Config.RoguelikeEnemyConfigData> GetAllEnemyConfigs()
        {
            return GameLogic.Roguelike.Config.RoguelikeEnemyConfigMgr.Instance.GetAllEnemies();
        }
    }
}