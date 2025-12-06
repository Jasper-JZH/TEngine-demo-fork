using System;
using System.Collections.Generic;
using TEngine;

namespace GameLogic.Entity
{
    /// <summary>
    /// 实体世界。
    /// 负责管理实体和系统的生命周期与更新调度。
    /// </summary>
    public class EntityWorld : IDisposable
    {
        private int _nextEntityId = 1;
        private readonly Dictionary<int, IEntity> _entities = new Dictionary<int, IEntity>();
        private readonly List<ISystem> _systems = new List<ISystem>();
        private readonly List<IUpdateSystem> _updateSystems = new List<IUpdateSystem>();
        private readonly List<IFixedUpdateSystem> _fixedUpdateSystems = new List<IFixedUpdateSystem>();
        private readonly List<ILateUpdateSystem> _lateUpdateSystems = new List<ILateUpdateSystem>();
        
        private readonly List<int> _entitiesToRemove = new List<int>();
        private bool _isUpdating;
        private bool _isInitialized;

        /// <summary>
        /// 世界中的实体数量。
        /// </summary>
        public int EntityCount => _entities.Count;

        /// <summary>
        /// 世界中的系统数量。
        /// </summary>
        public int SystemCount => _systems.Count;

        /// <summary>
        /// 世界是否已初始化。
        /// </summary>
        public bool IsInitialized => _isInitialized;

        /// <summary>
        /// 初始化实体世界。
        /// </summary>
        public void Initialize()
        {
            if (_isInitialized)
            {
                Log.Warning("[EntityWorld] 已初始化，请先调用 Cleanup");
                return;
            }

            _nextEntityId = 1;
            _entities.Clear();
            _systems.Clear();
            _updateSystems.Clear();
            _fixedUpdateSystems.Clear();
            _lateUpdateSystems.Clear();
            _entitiesToRemove.Clear();
            _isUpdating = false;
            _isInitialized = true;

            Log.Info("[EntityWorld] 初始化完成");
        }

        #region 实体管理

        /// <summary>
        /// 创建实体。
        /// </summary>
        /// <param name="entityType">实体类型</param>
        /// <returns>创建的实体</returns>
        public IEntity CreateEntity(int entityType = 0)
        {
            if (!_isInitialized)
            {
                Log.Error("[EntityWorld] 未初始化，无法创建实体");
                return null;
            }

            var entity = MemoryPool.Acquire<EntityBase>();
            int entityId = _nextEntityId++;
            entity.Initialize(entityId, entityType);
            entity.OwnerWorld = this;

            _entities[entityId] = entity;

            Log.Debug($"[EntityWorld] 创建实体 ID: {entityId}, Type: {entityType}");
            return entity;
        }

        /// <summary>
        /// 获取实体。
        /// </summary>
        /// <param name="entityId">实体 ID</param>
        /// <returns>实体实例，如果不存在则返回 null</returns>
        public IEntity GetEntity(int entityId)
        {
            _entities.TryGetValue(entityId, out var entity);
            return entity;
        }

        /// <summary>
        /// 检查实体是否存在。
        /// </summary>
        /// <param name="entityId">实体 ID</param>
        /// <returns>是否存在</returns>
        public bool HasEntity(int entityId)
        {
            return _entities.ContainsKey(entityId);
        }

        /// <summary>
        /// 销毁实体。
        /// </summary>
        /// <param name="entityId">实体 ID</param>
        public void DestroyEntity(int entityId)
        {
            if (_isUpdating)
            {
                // 在更新过程中，延迟销毁
                if (!_entitiesToRemove.Contains(entityId))
                {
                    _entitiesToRemove.Add(entityId);
                }
                return;
            }

            DestroyEntityImmediate(entityId);
        }

        /// <summary>
        /// 立即销毁实体。
        /// </summary>
        /// <param name="entityId">实体 ID</param>
        private void DestroyEntityImmediate(int entityId)
        {
            if (_entities.TryGetValue(entityId, out var entity))
            {
                _entities.Remove(entityId);
                MemoryPool.Release(entity);
                Log.Debug($"[EntityWorld] 销毁实体 ID: {entityId}");
            }
        }

        /// <summary>
        /// 获取所有实体。
        /// </summary>
        /// <returns>实体集合</returns>
        public IEnumerable<IEntity> GetAllEntities()
        {
            return _entities.Values;
        }

        /// <summary>
        /// 遍历具有指定组件的实体。
        /// </summary>
        /// <typeparam name="T">组件类型</typeparam>
        /// <param name="action">对每个实体执行的操作</param>
        public void ForEach<T>(Action<IEntity, T> action) where T : class, IComponent
        {
            foreach (var entity in _entities.Values)
            {
                if (!entity.IsAlive) continue;
                if (entity.TryGetComponent<T>(out var component))
                {
                    action(entity, component);
                }
            }
        }

        /// <summary>
        /// 遍历具有两个指定组件的实体。
        /// </summary>
        /// <typeparam name="T1">组件类型1</typeparam>
        /// <typeparam name="T2">组件类型2</typeparam>
        /// <param name="action">对每个实体执行的操作</param>
        public void ForEach<T1, T2>(Action<IEntity, T1, T2> action) 
            where T1 : class, IComponent 
            where T2 : class, IComponent
        {
            foreach (var entity in _entities.Values)
            {
                if (!entity.IsAlive) continue;
                if (entity.TryGetComponent<T1>(out var comp1) && 
                    entity.TryGetComponent<T2>(out var comp2))
                {
                    action(entity, comp1, comp2);
                }
            }
        }

        /// <summary>
        /// 遍历具有三个指定组件的实体。
        /// </summary>
        /// <typeparam name="T1">组件类型1</typeparam>
        /// <typeparam name="T2">组件类型2</typeparam>
        /// <typeparam name="T3">组件类型3</typeparam>
        /// <param name="action">对每个实体执行的操作</param>
        public void ForEach<T1, T2, T3>(Action<IEntity, T1, T2, T3> action) 
            where T1 : class, IComponent 
            where T2 : class, IComponent
            where T3 : class, IComponent
        {
            foreach (var entity in _entities.Values)
            {
                if (!entity.IsAlive) continue;
                if (entity.TryGetComponent<T1>(out var comp1) && 
                    entity.TryGetComponent<T2>(out var comp2) &&
                    entity.TryGetComponent<T3>(out var comp3))
                {
                    action(entity, comp1, comp2, comp3);
                }
            }
        }

        #endregion

        #region 系统管理

        /// <summary>
        /// 注册系统。
        /// </summary>
        /// <typeparam name="T">系统类型</typeparam>
        /// <returns>注册的系统实例</returns>
        public T RegisterSystem<T>() where T : class, ISystem, new()
        {
            if (!_isInitialized)
            {
                Log.Error("[EntityWorld] 未初始化，无法注册系统");
                return null;
            }

            var system = new T();
            RegisterSystemInternal(system);
            return system;
        }

        /// <summary>
        /// 注册系统实例。
        /// </summary>
        /// <param name="system">系统实例</param>
        public void RegisterSystem(ISystem system)
        {
            if (!_isInitialized)
            {
                Log.Error("[EntityWorld] 未初始化，无法注册系统");
                return;
            }

            if (system == null)
            {
                Log.Error("[EntityWorld] 尝试注册空系统");
                return;
            }

            RegisterSystemInternal(system);
        }

        /// <summary>
        /// 内部注册系统。
        /// </summary>
        /// <param name="system">系统实例</param>
        private void RegisterSystemInternal(ISystem system)
        {
            _systems.Add(system);

            // 按优先级排序
            _systems.Sort((a, b) => a.Priority.CompareTo(b.Priority));

            // 分类到对应的更新列表
            if (system is IUpdateSystem updateSystem)
            {
                _updateSystems.Add(updateSystem);
                _updateSystems.Sort((a, b) => a.Priority.CompareTo(b.Priority));
            }

            if (system is IFixedUpdateSystem fixedUpdateSystem)
            {
                _fixedUpdateSystems.Add(fixedUpdateSystem);
                _fixedUpdateSystems.Sort((a, b) => a.Priority.CompareTo(b.Priority));
            }

            if (system is ILateUpdateSystem lateUpdateSystem)
            {
                _lateUpdateSystems.Add(lateUpdateSystem);
                _lateUpdateSystems.Sort((a, b) => a.Priority.CompareTo(b.Priority));
            }

            // 初始化系统
            system.Initialize(this);

            Log.Info($"[EntityWorld] 注册系统: {system.GetType().Name}, Priority: {system.Priority}");
        }

        /// <summary>
        /// 获取系统。
        /// </summary>
        /// <typeparam name="T">系统类型</typeparam>
        /// <returns>系统实例，如果不存在则返回 null</returns>
        public T GetSystem<T>() where T : class, ISystem
        {
            foreach (var system in _systems)
            {
                if (system is T typedSystem)
                {
                    return typedSystem;
                }
            }
            return null;
        }

        /// <summary>
        /// 获取所有系统。
        /// </summary>
        /// <returns>系统集合</returns>
        public IEnumerable<ISystem> GetAllSystems()
        {
            return _systems;
        }

        #endregion

        #region 更新调度

        /// <summary>
        /// 每帧更新。
        /// </summary>
        /// <param name="deltaTime">帧时间间隔</param>
        public void Update(float deltaTime)
        {
            if (!_isInitialized) return;

            _isUpdating = true;

            // 执行所有 Update 系统
            foreach (var system in _updateSystems)
            {
                if (system.IsEnabled)
                {
                    system.Update(deltaTime);
                }
            }

            _isUpdating = false;

            // 处理延迟销毁的实体
            ProcessPendingDestroys();
        }

        /// <summary>
        /// 固定时间步长更新。
        /// </summary>
        /// <param name="fixedDeltaTime">固定时间步长</param>
        public void FixedUpdate(float fixedDeltaTime)
        {
            if (!_isInitialized) return;

            _isUpdating = true;

            // 执行所有 FixedUpdate 系统
            foreach (var system in _fixedUpdateSystems)
            {
                if (system.IsEnabled)
                {
                    system.FixedUpdate(fixedDeltaTime);
                }
            }

            _isUpdating = false;

            // 处理延迟销毁的实体
            ProcessPendingDestroys();
        }

        /// <summary>
        /// 延迟更新。
        /// </summary>
        /// <param name="deltaTime">帧时间间隔</param>
        public void LateUpdate(float deltaTime)
        {
            if (!_isInitialized) return;

            _isUpdating = true;

            // 执行所有 LateUpdate 系统
            foreach (var system in _lateUpdateSystems)
            {
                if (system.IsEnabled)
                {
                    system.LateUpdate(deltaTime);
                }
            }

            _isUpdating = false;

            // 处理延迟销毁的实体
            ProcessPendingDestroys();
        }

        /// <summary>
        /// 处理待销毁的实体。
        /// </summary>
        private void ProcessPendingDestroys()
        {
            if (_entitiesToRemove.Count > 0)
            {
                foreach (var entityId in _entitiesToRemove)
                {
                    DestroyEntityImmediate(entityId);
                }
                _entitiesToRemove.Clear();
            }
        }

        #endregion

        #region 清理

        /// <summary>
        /// 清理实体世界。
        /// </summary>
        public void Cleanup()
        {
            if (!_isInitialized) return;

            Log.Info("[EntityWorld] 开始清理");

            Log.Info("[EntityWorld] 开始清理");

            // 清理所有系统
            foreach (var system in _systems)
            {
                system.Cleanup();
            }
            _systems.Clear();
            _updateSystems.Clear();
            _fixedUpdateSystems.Clear();
            _lateUpdateSystems.Clear();

            // 清理所有实体
            foreach (var entity in _entities.Values)
            {
                MemoryPool.Release(entity);
            }
            _entities.Clear();
            _entitiesToRemove.Clear();

            _nextEntityId = 1;
            _isUpdating = false;
            _isInitialized = false;

            Log.Info("[EntityWorld] 清理完成");
        }

        /// <summary>
        /// 释放资源。
        /// </summary>
        public void Dispose()
        {
            Cleanup();
        }

        #endregion
    }
}