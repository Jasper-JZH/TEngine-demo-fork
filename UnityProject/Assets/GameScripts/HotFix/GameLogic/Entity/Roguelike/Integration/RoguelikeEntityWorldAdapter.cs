using System;
using System.Collections.Generic;
using TEngine;
using GameLogic.Entity.Core.Systems;
using GameLogic.Entity.Roguelike.Systems;

namespace GameLogic.Entity.Roguelike.Integration
{
    /// <summary>
    /// Roguelike实体世界适配器。
    /// 负责EntityWorld与现有Roguelike系统的集成。
    /// </summary>
    public class RoguelikeEntityWorldAdapter : IDisposable
    {
        private EntityWorld _entityWorld;
        private RoguelikeEntityEventBridge _eventBridge;
        private bool _isInitialized;
        private bool _isDisposed;

        /// <summary>
        /// 实体世界实例。
        /// </summary>
        public EntityWorld EntityWorld => _entityWorld;

        /// <summary>
        /// 是否已初始化。
        /// </summary>
        public bool IsInitialized => _isInitialized;

        /// <summary>
        /// 初始化适配器。
        /// </summary>
        public void Initialize()
        {
            if (_isInitialized)
            {
                Log.Warning("[RoguelikeEntityWorldAdapter] 适配器已初始化，请先调用 Cleanup");
                return;
            }

            try
            {
                // 创建实体世界
                _entityWorld = new EntityWorld();
                _entityWorld.Initialize();

                // 创建事件桥接器
                _eventBridge = new RoguelikeEntityEventBridge();
                _eventBridge.Initialize(_entityWorld);  
                
                // 设置 EventBridge 到各个 Factory
                RoguelikeEntityFactory.SetEventBridge(_eventBridge);
                RoguelikeProjectileFactory.SetEventBridge(_eventBridge);

                // 注册所有核心系统
                RegisterCoreSystems();

                // 注册所有业务系统
                RegisterBusinessSystems();

                // 设置系统执行顺序
                ConfigureSystemExecutionOrder();

                // 初始化所有系统
                InitializeSystems();

                // 注入 EventBridge 到各个 System
                InjectEventBridgeToSystems();

                _isInitialized = true;
                Log.Info("[RoguelikeEntityWorldAdapter] 适配器初始化完成");
            }
            catch (Exception ex)
            {
                Log.Error($"[RoguelikeEntityWorldAdapter] 初始化失败: {ex.Message}");
                Cleanup();
                throw;
            }
        }

        /// <summary>
        /// 注册核心系统。
        /// </summary>
        private void RegisterCoreSystems()
        {
            if (_entityWorld == null)
            {
                Log.Error("[RoguelikeEntityWorldAdapter] EntityWorld未初始化，无法注册核心系统");
                return;
            }

            // [DIAGNOSTIC] 注册核心系统
            Log.Info("[DIAGNOSTIC] 开始注册核心系统...");
            _entityWorld.RegisterSystem<EntityCleanupSystem>();
            Log.Info($"[DIAGNOSTIC] 已注册系统: {nameof(EntityCleanupSystem)}");
            
            _entityWorld.RegisterSystem<TransformSyncSystem>();
            Log.Info($"[DIAGNOSTIC] 已注册系统: {nameof(TransformSyncSystem)}");
            
            _entityWorld.RegisterSystem<MoveSystem>();
            Log.Info($"[DIAGNOSTIC] 已注册系统: {nameof(MoveSystem)}");

            Log.Info("[RoguelikeEntityWorldAdapter] 核心系统注册完成");
        }

        /// <summary>
        /// 注册业务系统。
        /// </summary>
        private void RegisterBusinessSystems()
        {
            if (_entityWorld == null)
            {
                Log.Error("[RoguelikeEntityWorldAdapter] EntityWorld未初始化，无法注册业务系统");
                return;
            }

            // [DIAGNOSTIC] 注册业务系统
            Log.Info("[DIAGNOSTIC] 开始注册业务系统...");
            _entityWorld.RegisterSystem<PlayerInputSystem>();
            Log.Info($"[DIAGNOSTIC] 已注册系统: {nameof(PlayerInputSystem)}");
            
            _entityWorld.RegisterSystem<AutoAttackSystem>();
            Log.Info($"[DIAGNOSTIC] 已注册系统: {nameof(AutoAttackSystem)}");
            
            _entityWorld.RegisterSystem<EnemyAISystem>();
            Log.Info($"[DIAGNOSTIC] 已注册系统: {nameof(EnemyAISystem)}");
            
            _entityWorld.RegisterSystem<ProjectileSystem>();
            Log.Info($"[DIAGNOSTIC] 已注册系统: {nameof(ProjectileSystem)}");

            Log.Info("[RoguelikeEntityWorldAdapter] 业务系统注册完成");
        }

        /// <summary>
        /// 配置系统执行顺序。
        /// </summary>
        private void ConfigureSystemExecutionOrder()
        {
            if (_entityWorld == null)
            {
                Log.Error("[RoguelikeEntityWorldAdapter] EntityWorld未初始化，无法配置系统执行顺序");
                return;
            }

            // 设置系统优先级
            SystemOrderConfig.SetSystemPriorityInPhase<PlayerInputSystem>(
                SystemExecutionPhase.Input);

            SystemOrderConfig.SetSystemPriorityInPhase<MoveSystem>(
                SystemExecutionPhase.LogicUpdate, 10);

            SystemOrderConfig.SetSystemPriorityInPhase<EnemyAISystem>(
                SystemExecutionPhase.LogicUpdate, 20);

            SystemOrderConfig.SetSystemPriorityInPhase<AutoAttackSystem>(
                SystemExecutionPhase.LogicUpdate, 30);

            SystemOrderConfig.SetSystemPriorityInPhase<ProjectileSystem>(
                SystemExecutionPhase.LogicUpdate, 40);

            SystemOrderConfig.SetSystemPriorityInPhase<TransformSyncSystem>(
                SystemExecutionPhase.TransformSync);

            SystemOrderConfig.SetSystemPriorityInPhase<EntityCleanupSystem>(
                SystemExecutionPhase.Cleanup);

            Log.Info("[RoguelikeEntityWorldAdapter] 系统执行顺序配置完成");
        }

        /// <summary>
        /// 初始化所有系统。
        /// </summary>
        private void InitializeSystems()
        {
            if (_entityWorld == null)
            {
                Log.Error("[RoguelikeEntityWorldAdapter] EntityWorld未初始化，无法初始化系统");
                return;
            }

            // 系统在注册时已经通过EntityWorld自动初始化
            // 这里可以添加额外的初始化逻辑

            Log.Info("[RoguelikeEntityWorldAdapter] 系统初始化完成");
        }

        /// <summary>
        /// 注入 EventBridge 到各个 System。
        /// </summary>
        private void InjectEventBridgeToSystems()
        {
            if (_entityWorld == null || _eventBridge == null)
            {
                Log.Error("[RoguelikeEntityWorldAdapter] EntityWorld或EventBridge为空，无法注入依赖");
                return;
            }

            try
            {
                // 获取所有已注册的系统
                var allSystems = _entityWorld.GetAllSystems();
                int injectedCount = 0;

                foreach (var system in allSystems)
                {
                    if (system is GameLogic.Entity.SystemBase systemBase)
                    {
                        // 注入 EventBridge
                        systemBase.SetEventBridge(_eventBridge);
                        injectedCount++;
                        Log.Debug($"[RoguelikeEntityWorldAdapter] 已向系统 {system.GetType().Name} 注入 EventBridge");
                    }
                }

                Log.Info($"[RoguelikeEntityWorldAdapter] EventBridge依赖注入完成，共注入到 {injectedCount} 个系统");
            }
            catch (Exception ex)
            {
                Log.Error($"[RoguelikeEntityWorldAdapter] EventBridge依赖注入失败: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// 更新实体世界。
        /// </summary>
        /// <param name="deltaTime">帧时间间隔</param>
        public void Update(float deltaTime)
        {
            if (!_isInitialized || _entityWorld == null)
            {
                return;
            }

            try
            {
                _entityWorld.Update(deltaTime);
            }
            catch (Exception ex)
            {
                Log.Error($"[RoguelikeEntityWorldAdapter] 更新失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 固定时间步长更新。
        /// </summary>
        /// <param name="fixedDeltaTime">固定时间步长</param>
        public void FixedUpdate(float fixedDeltaTime)
        {
            if (!_isInitialized || _entityWorld == null)
            {
                return;
            }

            try
            {
                _entityWorld.FixedUpdate(fixedDeltaTime);
            }
            catch (Exception ex)
            {
                Log.Error($"[RoguelikeEntityWorldAdapter] 固定更新失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 延迟更新。
        /// </summary>
        /// <param name="deltaTime">帧时间间隔</param>
        public void LateUpdate(float deltaTime)
        {
            if (!_isInitialized || _entityWorld == null)
            {
                return;
            }

            try
            {
                _entityWorld.LateUpdate(deltaTime);
            }
            catch (Exception ex)
            {
                Log.Error($"[RoguelikeEntityWorldAdapter] 延迟更新失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 获取系统。
        /// </summary>
        /// <typeparam name="T">系统类型</typeparam>
        /// <returns>系统实例，如果不存在则返回 null</returns>
        public T GetSystem<T>() where T : class, ISystem
        {
            if (!_isInitialized || _entityWorld == null)
            {
                return null;
            }

            return _entityWorld.GetSystem<T>();
        }

        /// <summary>
        /// 创建实体。
        /// </summary>
        /// <param name="entityType">实体类型</param>
        /// <returns>创建的实体</returns>
        public IEntity CreateEntity(int entityType = 0)
        {
            if (!_isInitialized || _entityWorld == null)
            {
                Log.Error("[RoguelikeEntityWorldAdapter] 适配器未初始化，无法创建实体");
                return null;
            }

            return _entityWorld.CreateEntity(entityType);
        }

        /// <summary>
        /// 获取实体。
        /// </summary>
        /// <param name="entityId">实体 ID</param>
        /// <returns>实体实例，如果不存在则返回 null</returns>
        public IEntity GetEntity(int entityId)
        {
            if (!_isInitialized || _entityWorld == null)
            {
                return null;
            }

            return _entityWorld.GetEntity(entityId);
        }

        /// <summary>
        /// 销毁实体。
        /// </summary>
        /// <param name="entityId">实体 ID</param>
        public void DestroyEntity(int entityId)
        {
            if (!_isInitialized || _entityWorld == null)
            {
                return;
            }

            _entityWorld.DestroyEntity(entityId);
        }

        /// <summary>
        /// 获取所有实体。
        /// </summary>
        /// <returns>实体集合</returns>
        public IEnumerable<IEntity> GetAllEntities()
        {
            if (!_isInitialized || _entityWorld == null)
            {
                return new List<IEntity>();
            }

            return _entityWorld.GetAllEntities();
        }

        /// <summary>
        /// 清理适配器。
        /// </summary>
        public void Cleanup()
        {
            if (!_isInitialized)
            {
                return;
            }

            try
            {
                // 清理事件桥接器
                _eventBridge?.Cleanup();
                _eventBridge = null;

                // 清理实体世界
                _entityWorld?.Cleanup();
                _entityWorld = null;

                _isInitialized = false;
                Log.Info("[RoguelikeEntityWorldAdapter] 适配器清理完成");
            }
            catch (Exception ex)
            {
                Log.Error($"[RoguelikeEntityWorldAdapter] 清理失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 释放资源。
        /// </summary>
        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            Cleanup();
            _isDisposed = true;
        }
    }
}