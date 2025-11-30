using System;
using System.Collections.Generic;
using UnityEngine;
using TEngine;
using GameLogic.Entity;
using GameLogic.Entity.Roguelike.Factory;
using GameLogic.Entity.Roguelike.Integration;
using GameLogic.Entity.Roguelike.Components;

namespace GameLogic.Entity.Roguelike.Integration
{
    /// <summary>
    /// Roguelike实体集成管理器。
    /// 管理Entity模块与现有Roguelike系统的集成，提供统一的集成接口。
    /// 协调适配器和事件桥接器的工作，实现单例模式。
    /// </summary>
    public class RoguelikeEntityIntegrationManager : Singleton<RoguelikeEntityIntegrationManager>
    {
        private RoguelikeEntityWorldAdapter _entityWorldAdapter;
        private RoguelikeEntityEventBridge _eventBridge;
        private RoguelikeFactoryManager _factoryManager;
        private bool _isInitialized;
        private bool _isIntegrationEnabled;

        /// <summary>
        /// 实体世界适配器。
        /// </summary>
        public RoguelikeEntityWorldAdapter EntityWorldAdapter => _entityWorldAdapter;

        /// <summary>
        /// 事件桥接器。
        /// </summary>
        public RoguelikeEntityEventBridge EventBridge => _eventBridge;

        /// <summary>
        /// 工厂管理器。
        /// </summary>
        public RoguelikeFactoryManager FactoryManager => _factoryManager;

        /// <summary>
        /// 是否已初始化。
        /// </summary>
        public bool IsInitialized => _isInitialized;

        /// <summary>
        /// 是否启用集成。
        /// </summary>
        public bool IsIntegrationEnabled => _isIntegrationEnabled;

        /// <summary>
        /// 初始化集成管理器。
        /// </summary>
        /// <param name="enableIntegration">是否启用集成</param>
        public void Initialize(bool enableIntegration = true)
        {
            if (_isInitialized)
            {
                Log.Warning("[RoguelikeEntityIntegrationManager] 集成管理器已初始化，请先调用 Cleanup");
                return;
            }

            try
            {
                _isIntegrationEnabled = enableIntegration;

                if (enableIntegration)
                {
                    InitializeIntegration();
                }

                _isInitialized = true;
                Log.Info($"[RoguelikeEntityIntegrationManager] 集成管理器初始化完成，集成状态: {enableIntegration}");
            }
            catch (Exception ex)
            {
                Log.Error($"[RoguelikeEntityIntegrationManager] 初始化失败: {ex.Message}");
                Cleanup();
                throw;
            }
        }

        /// <summary>
        /// 初始化集成组件。
        /// </summary>
        private void InitializeIntegration()
        {
            // 创建并初始化实体世界适配器
            _entityWorldAdapter = new RoguelikeEntityWorldAdapter();
            _entityWorldAdapter.Initialize();

            // 创建并初始化事件桥接器
            _eventBridge = new RoguelikeEntityEventBridge();
            _eventBridge.Initialize(_entityWorldAdapter.EntityWorld);

            // 创建并初始化工厂管理器
            _factoryManager = new RoguelikeFactoryManager();
            _factoryManager.Initialize(_entityWorldAdapter.EntityWorld);

            Log.Info("[RoguelikeEntityIntegrationManager] 集成组件初始化完成");
        }

        /// <summary>
        /// 启用集成。
        /// </summary>
        public void EnableIntegration()
        {
            if (_isInitialized && !_isIntegrationEnabled)
            {
                try
                {
                    InitializeIntegration();
                    _isIntegrationEnabled = true;
                    Log.Info("[RoguelikeEntityIntegrationManager] 集成已启用");
                }
                catch (Exception ex)
                {
                    Log.Error($"[RoguelikeEntityIntegrationManager] 启用集成失败: {ex.Message}");
                }
            }
            else if (!_isInitialized)
            {
                Log.Warning("[RoguelikeEntityIntegrationManager] 集成管理器未初始化，无法启用集成");
            }
        }

        /// <summary>
        /// 禁用集成。
        /// </summary>
        public void DisableIntegration()
        {
            if (_isInitialized && _isIntegrationEnabled)
            {
                try
                {
                    CleanupIntegration();
                    _isIntegrationEnabled = false;
                    Log.Info("[RoguelikeEntityIntegrationManager] 集成已禁用");
                }
                catch (Exception ex)
                {
                    Log.Error($"[RoguelikeEntityIntegrationManager] 禁用集成失败: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// 更新集成管理器。
        /// </summary>
        /// <param name="deltaTime">帧时间间隔</param>
        public void Update(float deltaTime)
        {
            if (!_isInitialized || !_isIntegrationEnabled)
            {
                return;
            }

            try
            {
                // 更新实体世界适配器
                _entityWorldAdapter?.Update(deltaTime);
            }
            catch (Exception ex)
            {
                Log.Error($"[RoguelikeEntityIntegrationManager] 更新失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 固定时间步长更新。
        /// </summary>
        /// <param name="fixedDeltaTime">固定时间步长</param>
        public void FixedUpdate(float fixedDeltaTime)
        {
            if (!_isInitialized || !_isIntegrationEnabled)
            {
                return;
            }

            try
            {
                // 固定更新实体世界适配器
                _entityWorldAdapter?.FixedUpdate(fixedDeltaTime);
            }
            catch (Exception ex)
            {
                Log.Error($"[RoguelikeEntityIntegrationManager] 固定更新失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 延迟更新。
        /// </summary>
        /// <param name="deltaTime">帧时间间隔</param>
        public void LateUpdate(float deltaTime)
        {
            if (!_isInitialized || !_isIntegrationEnabled)
            {
                return;
            }

            try
            {
                // 延迟更新实体世界适配器
                _entityWorldAdapter?.LateUpdate(deltaTime);
            }
            catch (Exception ex)
            {
                Log.Error($"[RoguelikeEntityIntegrationManager] 延迟更新失败: {ex.Message}");
            }
        }

        #region 实体创建便捷方法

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
            if (!_isInitialized || !_isIntegrationEnabled || _factoryManager == null)
            {
                Log.Error("[RoguelikeEntityIntegrationManager] 集成未启用或工厂管理器未初始化");
                return null;
            }

            var entity = _factoryManager.CreatePlayer(position, maxHealth, attack, defense, moveSpeed);
            
            // 通知事件桥接器
            _eventBridge?.OnEntityCreated(entity);

            return entity;
        }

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
            if (!_isInitialized || !_isIntegrationEnabled || _factoryManager == null)
            {
                Log.Error("[RoguelikeEntityIntegrationManager] 集成未启用或工厂管理器未初始化");
                return null;
            }

            var entity = _factoryManager.CreateEnemy(configId, position, maxHealth, attack, defense, moveSpeed);
            
            // 通知事件桥接器
            _eventBridge?.OnEntityCreated(entity);

            return entity;
        }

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
            if (!_isInitialized || !_isIntegrationEnabled || _factoryManager == null)
            {
                Log.Error("[RoguelikeEntityIntegrationManager] 集成未启用或工厂管理器未初始化");
                return null;
            }

            var entity = _factoryManager.CreateProjectile(ownerId, position, direction, damage, speed, lifetime, type);
            
            // 通知事件桥接器
            _eventBridge?.OnEntityCreated(entity);

            return entity;
        }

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
            if (!_isInitialized || !_isIntegrationEnabled || _factoryManager == null)
            {
                Log.Error("[RoguelikeEntityIntegrationManager] 集成未启用或工厂管理器未初始化");
                return null;
            }

            var entity = _factoryManager.CreatePickup(pickupType, value, position, pickupRange, autoPickup, lifetime);
            
            // 通知事件桥接器
            _eventBridge?.OnEntityCreated(entity);

            return entity;
        }

        #endregion

        #region 事件发送便捷方法

        /// <summary>
        /// 发送实体伤害事件。
        /// </summary>
        /// <param name="sourceEntityId">源实体ID</param>
        /// <param name="targetEntityId">目标实体ID</param>
        /// <param name="damage">伤害值</param>
        public void SendEntityDamageEvent(int sourceEntityId, int targetEntityId, float damage)
        {
            if (!_isInitialized || !_isIntegrationEnabled || _eventBridge == null)
            {
                return;
            }

            _eventBridge.OnEntityDamage(sourceEntityId, targetEntityId, damage);
        }

        /// <summary>
        /// 发送实体治疗事件。
        /// </summary>
        /// <param name="entityId">实体ID</param>
        /// <param name="healAmount">治疗量</param>
        public void SendEntityHealEvent(int entityId, int healAmount)
        {
            if (!_isInitialized || !_isIntegrationEnabled || _eventBridge == null)
            {
                return;
            }

            _eventBridge.OnEntityHeal(entityId, healAmount);
        }

        /// <summary>
        /// 发送投射物命中事件。
        /// </summary>
        /// <param name="projectileEntityId">投射物实体ID</param>
        /// <param name="targetEntityId">目标实体ID</param>
        /// <param name="damage">伤害值</param>
        public void SendProjectileHitEvent(int projectileEntityId, int targetEntityId, float damage)
        {
            if (!_isInitialized || !_isIntegrationEnabled || _eventBridge == null)
            {
                return;
            }

            _eventBridge.OnProjectileHit(projectileEntityId, targetEntityId, damage);
        }

        /// <summary>
        /// 发送玩家血量变化事件。
        /// </summary>
        /// <param name="entityId">玩家实体ID</param>
        /// <param name="currentHp">当前血量</param>
        /// <param name="maxHp">最大血量</param>
        public void SendPlayerHealthChangedEvent(int entityId, int currentHp, int maxHp)
        {
            if (!_isInitialized || !_isIntegrationEnabled || _eventBridge == null)
            {
                return;
            }

            _eventBridge.OnPlayerHealthChanged(entityId, currentHp, maxHp);
        }

        #endregion

        #region 系统获取便捷方法

        /// <summary>
        /// 获取系统。
        /// </summary>
        /// <typeparam name="T">系统类型</typeparam>
        /// <returns>系统实例，如果不存在则返回 null</returns>
        public T GetSystem<T>() where T : class, ISystem
        {
            if (!_isInitialized || !_isIntegrationEnabled || _entityWorldAdapter == null)
            {
                return null;
            }

            return _entityWorldAdapter.GetSystem<T>();
        }

        /// <summary>
        /// 获取实体。
        /// </summary>
        /// <param name="entityId">实体 ID</param>
        /// <returns>实体实例，如果不存在则返回 null</returns>
        public IEntity GetEntity(int entityId)
        {
            if (!_isInitialized || !_isIntegrationEnabled || _entityWorldAdapter == null)
            {
                return null;
            }

            return _entityWorldAdapter.GetEntity(entityId);
        }

        /// <summary>
        /// 销毁实体。
        /// </summary>
        /// <param name="entityId">实体 ID</param>
        public void DestroyEntity(int entityId)
        {
            if (!_isInitialized || !_isIntegrationEnabled || _entityWorldAdapter == null)
            {
                return;
            }

            // 获取实体
            var entity = _entityWorldAdapter.GetEntity(entityId);
            if (entity != null)
            {
                // 通知事件桥接器
                _eventBridge?.OnEntityDestroyed(entity);
            }

            // 销毁实体
            _entityWorldAdapter.DestroyEntity(entityId);
        }

        /// <summary>
        /// 绑定 Unity GameObject 到实体。
        /// </summary>
        /// <param name="entity">实体</param>
        /// <param name="gameObject">Unity GameObject</param>
        public void BindGameObjectToEntity(EntityBase entity, GameObject gameObject)
        {
            if (!_isInitialized || !_isIntegrationEnabled || _factoryManager == null)
            {
                Log.Error("[RoguelikeEntityIntegrationManager] 集成未启用或工厂管理器未初始化");
                return;
            }

            _factoryManager.BindGameObjectToEntity(entity, gameObject);
        }

        #endregion

        #region 统计和调试方法

        /// <summary>
        /// 获取集成统计信息。
        /// </summary>
        /// <returns>统计信息字典</returns>
        public Dictionary<string, object> GetIntegrationStats()
        {
            var stats = new Dictionary<string, object>
            {
                ["IsInitialized"] = _isInitialized,
                ["IsIntegrationEnabled"] = _isIntegrationEnabled
            };

            if (_isInitialized && _isIntegrationEnabled)
            {
                if (_entityWorldAdapter?.EntityWorld != null)
                {
                    stats["EntityCount"] = _entityWorldAdapter.EntityWorld.EntityCount;
                    stats["SystemCount"] = _entityWorldAdapter.EntityWorld.SystemCount;
                }

                stats["HasEntityWorldAdapter"] = _entityWorldAdapter != null;
                stats["HasEventBridge"] = _eventBridge != null;
                stats["HasFactoryManager"] = _factoryManager != null;
            }

            return stats;
        }

        /// <summary>
        /// 输出集成状态信息。
        /// </summary>
        public void LogIntegrationStatus()
        {
            var stats = GetIntegrationStats();
            
            Log.Info("[RoguelikeEntityIntegrationManager] 集成状态信息:");
            foreach (var kvp in stats)
            {
                Log.Info($"  {kvp.Key}: {kvp.Value}");
            }
        }

        #endregion

        /// <summary>
        /// 清理集成组件。
        /// </summary>
        private void CleanupIntegration()
        {
            try
            {
                // 清理工厂管理器
                _factoryManager?.Cleanup();
                _factoryManager = null;

                // 清理事件桥接器
                _eventBridge?.Cleanup();
                _eventBridge = null;

                // 清理实体世界适配器
                _entityWorldAdapter?.Cleanup();
                _entityWorldAdapter = null;

                Log.Info("[RoguelikeEntityIntegrationManager] 集成组件清理完成");
            }
            catch (Exception ex)
            {
                Log.Error($"[RoguelikeEntityIntegrationManager] 清理集成组件失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 清理集成管理器。
        /// </summary>
        public void Cleanup()
        {
            if (!_isInitialized)
            {
                return;
            }

            try
            {
                if (_isIntegrationEnabled)
                {
                    CleanupIntegration();
                }

                _isInitialized = false;
                Log.Info("[RoguelikeEntityIntegrationManager] 集成管理器清理完成");
            }
            catch (Exception ex)
            {
                Log.Error($"[RoguelikeEntityIntegrationManager] 清理失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 释放资源。
        /// </summary>
        protected override void OnRelease()
        {
            Cleanup();
            base.OnRelease();
        }
    }
}