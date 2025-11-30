using System;
using System.Collections.Generic;
using UnityEngine;
using TEngine;
using GameLogic.Entity;
using GameLogic.Entity.Roguelike.Components;

namespace GameLogic.Entity.Roguelike.Factory
{
    /// <summary>
    /// Roguelike工厂管理器。
    /// 管理所有Roguelike相关的工厂类，提供统一的工厂访问接口。
    /// 实现单例模式。
    /// </summary>
    public class RoguelikeFactoryManager
    {
        private EntityWorld _entityWorld;
        private Dictionary<Type, object> _factories;
        private bool _isInitialized;

        /// <summary>
        /// 实体世界实例。
        /// </summary>
        public EntityWorld EntityWorld => _entityWorld;

        /// <summary>
        /// 是否已初始化。
        /// </summary>
        public bool IsInitialized => _isInitialized;

        /// <summary>
        /// 初始化工厂管理器。
        /// </summary>
        /// <param name="entityWorld">实体世界</param>
        public void Initialize(EntityWorld entityWorld)
        {
            if (_isInitialized)
            {
                Log.Warning("[RoguelikeFactoryManager] 工厂管理器已初始化，请先调用 Cleanup");
                return;
            }

            if (entityWorld == null)
            {
                Log.Error("[RoguelikeFactoryManager] EntityWorld为空，无法初始化工厂管理器");
                return;
            }

            try
            {
                _entityWorld = entityWorld;
                _factories = new Dictionary<Type, object>();

                // 初始化所有工厂
                InitializeFactories();

                _isInitialized = true;
                Log.Info("[RoguelikeFactoryManager] 工厂管理器初始化完成");
            }
            catch (Exception ex)
            {
                Log.Error($"[RoguelikeFactoryManager] 初始化失败: {ex.Message}");
                CleanupInternal();
                throw;
            }
        }

        /// <summary>
        /// 初始化所有工厂。
        /// </summary>
        private void InitializeFactories()
        {
            // 注册静态工厂类（不需要实例化）
            _factories[typeof(RoguelikeEntityFactory)] = null;
            _factories[typeof(PickupEntityFactory)] = null;
            _factories[typeof(RoguelikeEnemyFactory)] = null;
            _factories[typeof(RoguelikeProjectileFactory)] = null;

            Log.Info("[RoguelikeFactoryManager] 所有工厂初始化完成");
        }

        /// <summary>
        /// 获取工厂实例。
        /// </summary>
        /// <typeparam name="T">工厂类型</typeparam>
        /// <returns>工厂实例</returns>
        public T GetFactory<T>() where T : class
        {
            if (!_isInitialized)
            {
                Log.Error("[RoguelikeFactoryManager] 工厂管理器未初始化");
                return null;
            }

            Type factoryType = typeof(T);
            
            if (_factories.ContainsKey(factoryType))
            {
                return _factories[factoryType] as T;
            }

            Log.Error($"[RoguelikeFactoryManager] 未找到工厂类型: {factoryType.Name}");
            return null;
        }

        /// <summary>
        /// 检查工厂是否存在。
        /// </summary>
        /// <typeparam name="T">工厂类型</typeparam>
        /// <returns>是否存在</returns>
        public bool HasFactory<T>() where T : class
        {
            if (!_isInitialized)
            {
                return false;
            }

            return _factories.ContainsKey(typeof(T));
        }

        /// <summary>
        /// 注册工厂。
        /// </summary>
        /// <typeparam name="T">工厂类型</typeparam>
        /// <param name="factory">工厂实例</param>
        public void RegisterFactory<T>(T factory) where T : class
        {
            if (!_isInitialized)
            {
                Log.Error("[RoguelikeFactoryManager] 工厂管理器未初始化");
                return;
            }

            Type factoryType = typeof(T);
            _factories[factoryType] = factory;

            Log.Info($"[RoguelikeFactoryManager] 注册工厂: {factoryType.Name}");
        }

        /// <summary>
        /// 注销工厂。
        /// </summary>
        /// <typeparam name="T">工厂类型</typeparam>
        public void UnregisterFactory<T>() where T : class
        {
            if (!_isInitialized)
            {
                return;
            }

            Type factoryType = typeof(T);
            
            if (_factories.ContainsKey(factoryType))
            {
                _factories.Remove(factoryType);
                Log.Info($"[RoguelikeFactoryManager] 注销工厂: {factoryType.Name}");
            }
        }

        #region 玩家实体创建方法

        /// <summary>
        /// 创建玩家实体。
        /// </summary>
        /// <param name="position">初始位置</param>
        /// <param name="maxHealth">最大生命值</param>
        /// <param name="attack">攻击力</param>
        /// <param name="defense">防御力</param>
        /// <param name="moveSpeed">移动速度</param>
        /// <returns>玩家实体</returns>
        public EntityBase CreatePlayer(Vector3 position, float maxHealth = 100f, 
            float attack = 10f, float defense = 5f, float moveSpeed = 5f)
        {
            if (!_isInitialized || _entityWorld == null)
            {
                Log.Error("[RoguelikeFactoryManager] 工厂管理器未初始化或EntityWorld为空");
                return null;
            }

            return RoguelikeEntityFactory.CreatePlayer(_entityWorld, position, maxHealth, attack, defense, moveSpeed);
        }

        #endregion

        #region 敌人实体创建方法

        /// <summary>
        /// 创建敌人实体。
        /// </summary>
        /// <param name="configId">配置ID</param>
        /// <param name="position">初始位置</param>
        /// <param name="maxHealth">最大生命值</param>
        /// <param name="attack">攻击力</param>
        /// <param name="defense">防御力</param>
        /// <param name="moveSpeed">移动速度</param>
        /// <returns>敌人实体</returns>
        public EntityBase CreateEnemy(int configId, Vector3 position, float maxHealth = 50f, 
            float attack = 5f, float defense = 2f, float moveSpeed = 3f)
        {
            if (!_isInitialized || _entityWorld == null)
            {
                Log.Error("[RoguelikeFactoryManager] 工厂管理器未初始化或EntityWorld为空");
                return null;
            }

            return RoguelikeEntityFactory.CreateEnemy(_entityWorld, configId, position, maxHealth, attack, defense, moveSpeed);
        }

        /// <summary>
        /// 使用敌人工厂创建敌人实体。
        /// </summary>
        /// <param name="configId">敌人配置ID</param>
        /// <param name="position">生成位置</param>
        /// <param name="playerLevel">玩家等级（用于难度调整）</param>
        /// <returns>敌人实体</returns>
        public EntityBase CreateEnemyWithFactory(int configId, Vector3 position, int playerLevel = 1)
        {
            if (!_isInitialized || _entityWorld == null)
            {
                Log.Error("[RoguelikeFactoryManager] 工厂管理器未初始化或EntityWorld为空");
                return null;
            }

            return RoguelikeEnemyFactory.CreateEnemy(_entityWorld, configId, playerLevel, position);
        }

        #endregion

        #region 投射物实体创建方法

        /// <summary>
        /// 创建投射物实体。
        /// </summary>
        /// <param name="ownerId">发射者实体ID</param>
        /// <param name="position">初始位置</param>
        /// <param name="direction">飞行方向</param>
        /// <param name="damage">伤害值</param>
        /// <param name="speed">飞行速度</param>
        /// <param name="lifetime">存活时间</param>
        /// <param name="type">投射物类型</param>
        /// <returns>投射物实体</returns>
        public EntityBase CreateProjectile(int ownerId, Vector3 position, Vector3 direction, 
            float damage, float speed = 15f, float lifetime = 3f, ProjectileType type = ProjectileType.Linear)
        {
            if (!_isInitialized || _entityWorld == null)
            {
                Log.Error("[RoguelikeFactoryManager] 工厂管理器未初始化或EntityWorld为空");
                return null;
            }

            return RoguelikeEntityFactory.CreateProjectile(_entityWorld, ownerId, position, direction, damage, speed, lifetime, type);
        }

        /// <summary>
        /// 创建追踪投射物实体。
        /// </summary>
        /// <param name="ownerId">发射者实体ID</param>
        /// <param name="targetId">目标实体ID</param>
        /// <param name="position">初始位置</param>
        /// <param name="damage">伤害值</param>
        /// <param name="speed">飞行速度</param>
        /// <param name="lifetime">存活时间</param>
        /// <param name="turnSpeed">转向速度（度/秒）</param>
        /// <returns>追踪投射物实体</returns>
        public EntityBase CreateHomingProjectile(int ownerId, int targetId, Vector3 position, 
            float damage, float speed = 10f, float lifetime = 5f, float turnSpeed = 180f)
        {
            if (!_isInitialized || _entityWorld == null)
            {
                Log.Error("[RoguelikeFactoryManager] 工厂管理器未初始化或EntityWorld为空");
                return null;
            }

            return RoguelikeEntityFactory.CreateHomingProjectile(_entityWorld, ownerId, targetId, position, damage, speed, lifetime, turnSpeed);
        }

        /// <summary>
        /// 创建穿透投射物实体。
        /// </summary>
        /// <param name="ownerId">发射者实体ID</param>
        /// <param name="position">初始位置</param>
        /// <param name="direction">飞行方向</param>
        /// <param name="damage">伤害值</param>
        /// <param name="maxPierceCount">最大穿透次数</param>
        /// <param name="speed">飞行速度</param>
        /// <param name="lifetime">存活时间</param>
        /// <returns>穿透投射物实体</returns>
        public EntityBase CreatePiercingProjectile(int ownerId, Vector3 position, Vector3 direction, 
            float damage, int maxPierceCount = 3, float speed = 15f, float lifetime = 3f)
        {
            if (!_isInitialized || _entityWorld == null)
            {
                Log.Error("[RoguelikeFactoryManager] 工厂管理器未初始化或EntityWorld为空");
                return null;
            }

            return RoguelikeEntityFactory.CreatePiercingProjectile(_entityWorld, ownerId, position, direction, damage, maxPierceCount, speed, lifetime);
        }

        #endregion

        #region 拾取物实体创建方法

        /// <summary>
        /// 创建拾取物实体。
        /// </summary>
        /// <param name="pickupType">拾取物类型</param>
        /// <param name="value">数值</param>
        /// <param name="position">位置</param>
        /// <param name="pickupRange">拾取范围</param>
        /// <param name="autoPickup">是否自动拾取</param>
        /// <param name="lifetime">生命周期</param>
        /// <returns>拾取物实体</returns>
        public EntityBase CreatePickup(PickupComponent.PickupType pickupType, float value, Vector3 position, 
            float pickupRange = -1f, bool autoPickup = false, float lifetime = -1f)
        {
            if (!_isInitialized || _entityWorld == null)
            {
                Log.Error("[RoguelikeFactoryManager] 工厂管理器未初始化或EntityWorld为空");
                return null;
            }

            return PickupEntityFactory.CreatePickup(_entityWorld, pickupType, value, position, pickupRange, autoPickup, lifetime);
        }

        /// <summary>
        /// 创建经验拾取物。
        /// </summary>
        /// <param name="expValue">经验值</param>
        /// <param name="position">位置</param>
        /// <param name="pickupRange">拾取范围</param>
        /// <param name="autoPickup">是否自动拾取</param>
        /// <returns>经验拾取物实体</returns>
        public EntityBase CreateExperiencePickup(int expValue, Vector3 position, 
            float pickupRange = -1f, bool autoPickup = false)
        {
            if (!_isInitialized || _entityWorld == null)
            {
                Log.Error("[RoguelikeFactoryManager] 工厂管理器未初始化或EntityWorld为空");
                return null;
            }

            return PickupEntityFactory.CreateExperiencePickup(_entityWorld, expValue, position, pickupRange, autoPickup);
        }

        /// <summary>
        /// 创建金币拾取物。
        /// </summary>
        /// <param name="goldValue">金币值</param>
        /// <param name="position">位置</param>
        /// <param name="pickupRange">拾取范围</param>
        /// <param name="autoPickup">是否自动拾取</param>
        /// <returns>金币拾取物实体</returns>
        public EntityBase CreateGoldPickup(int goldValue, Vector3 position, 
            float pickupRange = -1f, bool autoPickup = false)
        {
            if (!_isInitialized || _entityWorld == null)
            {
                Log.Error("[RoguelikeFactoryManager] 工厂管理器未初始化或EntityWorld为空");
                return null;
            }

            return PickupEntityFactory.CreateGoldPickup(_entityWorld, goldValue, position, pickupRange, autoPickup);
        }

        /// <summary>
        /// 创建治疗拾取物。
        /// </summary>
        /// <param name="healAmount">治疗量</param>
        /// <param name="position">位置</param>
        /// <param name="pickupRange">拾取范围</param>
        /// <param name="autoPickup">是否自动拾取</param>
        /// <returns>治疗拾取物实体</returns>
        public EntityBase CreateHealthPickup(float healAmount, Vector3 position, 
            float pickupRange = -1f, bool autoPickup = false)
        {
            if (!_isInitialized || _entityWorld == null)
            {
                Log.Error("[RoguelikeFactoryManager] 工厂管理器未初始化或EntityWorld为空");
                return null;
            }

            return PickupEntityFactory.CreateHealthPickup(_entityWorld, healAmount, position, pickupRange, autoPickup);
        }

        /// <summary>
        /// 根据敌人配置创建拾取物。
        /// </summary>
        /// <param name="enemyPosition">敌人位置</param>
        /// <param name="enemyLevel">敌人等级</param>
        /// <param name="dropChance">掉落概率（0-1）</param>
        /// <returns>拾取物实体，如果没有掉落则返回null</returns>
        public EntityBase CreatePickupFromEnemy(Vector3 enemyPosition, int enemyLevel = 1, float dropChance = 0.5f)
        {
            if (!_isInitialized || _entityWorld == null)
            {
                Log.Error("[RoguelikeFactoryManager] 工厂管理器未初始化或EntityWorld为空");
                return null;
            }

            return PickupEntityFactory.CreatePickupFromEnemy(_entityWorld, enemyPosition, enemyLevel, dropChance);
        }

        #endregion

        #region GameObject创建方法

        /// <summary>
        /// 创建拾取物GameObject并绑定到实体。
        /// </summary>
        /// <param name="entity">拾取物实体</param>
        /// <param name="pickupType">拾取物类型</param>
        /// <param name="parent">父Transform</param>
        /// <returns>创建的GameObject</returns>
        public GameObject CreatePickupGameObject(EntityBase entity, PickupComponent.PickupType pickupType, Transform parent = null)
        {
            return PickupEntityFactory.CreatePickupGameObject(entity, pickupType, parent);
        }

        /// <summary>
        /// 绑定 Unity GameObject 到实体。
        /// </summary>
        /// <param name="entity">实体</param>
        /// <param name="gameObject">Unity GameObject</param>
        public void BindGameObjectToEntity(EntityBase entity, GameObject gameObject)
        {
            RoguelikeEntityFactory.BindGameObject(entity, gameObject);
        }

        #endregion

        #region 批量创建方法

        /// <summary>
        /// 批量创建拾取物。
        /// </summary>
        /// <param name="pickupConfigs">拾取物配置数组</param>
        /// <returns>创建的拾取物实体数组</returns>
        public EntityBase[] CreatePickups(PickupConfig[] pickupConfigs)
        {
            if (!_isInitialized || _entityWorld == null)
            {
                Log.Error("[RoguelikeFactoryManager] 工厂管理器未初始化或EntityWorld为空");
                return new EntityBase[0];
            }

            return PickupEntityFactory.CreatePickups(_entityWorld, pickupConfigs);
        }

        #endregion

        /// <summary>
        /// 释放资源。
        /// </summary>
        /// <summary>
        /// 释放资源。
        /// </summary>
        public void Cleanup()
        {
            CleanupInternal();
        }

        /// <summary>
        /// 内部清理方法。
        /// </summary>
        private void CleanupInternal()
        {
            if (!_isInitialized)
            {
                return;
            }

            try
            {
                // 清理所有工厂
                if (_factories != null)
                {
                    _factories.Clear();
                    _factories = null;
                }

                _entityWorld = null;
                _isInitialized = false;

                Log.Info("[RoguelikeFactoryManager] 工厂管理器清理完成");
            }
            catch (Exception ex)
            {
                Log.Error($"[RoguelikeFactoryManager] 清理失败: {ex.Message}");
            }
        }
    }
}