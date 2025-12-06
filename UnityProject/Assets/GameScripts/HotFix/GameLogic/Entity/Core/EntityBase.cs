using System;
using System.Collections.Generic;
using TEngine;

namespace GameLogic.Entity
{
    /// <summary>
    /// 实体基类。
    /// 提供 IEntity 接口的默认实现。
    /// </summary>
    public class EntityBase : IEntity
    {
        private int _entityId;
        private int _entityType;
        private bool _isAlive;
        private EntityWorld _ownerWorld;
        private readonly Dictionary<Type, IComponent> _components = new Dictionary<Type, IComponent>();

        /// <summary>
        /// 实体唯一标识符。
        /// </summary>
        public int EntityId => _entityId;

        /// <summary>
        /// 实体类型标识。
        /// </summary>
        public int EntityType
        {
            get => _entityType;
            set => _entityType = value;
        }

        /// <summary>
        /// 实体是否存活。
        /// </summary>
        public bool IsAlive
        {
            get => _isAlive;
            set => _isAlive = value;
        }

        /// <summary>
        /// 实体所属的世界。
        /// </summary>
        public EntityWorld OwnerWorld
        {
            get => _ownerWorld;
            set => _ownerWorld = value;
        }

        /// <summary>
        /// 初始化实体。
        /// </summary>
        /// <param name="entityId">实体 ID</param>
        /// <param name="entityType">实体类型</param>
        public void Initialize(int entityId, int entityType)
        {
            _entityId = entityId;
            _entityType = entityType;
            _isAlive = true;
        }

        /// <summary>
        /// 添加组件。
        /// </summary>
        /// <typeparam name="T">组件类型</typeparam>
        /// <param name="component">组件实例</param>
        public void AddComponent<T>(T component) where T : class, IComponent
        {
            if (component == null)
            {
                Log.Error($"[EntityBase] 尝试添加空组件到实体 {_entityId}");
                return;
            }

            Type componentType = typeof(T);
            if (_components.ContainsKey(componentType))
            {
                Log.Warning($"[EntityBase] 实体 {_entityId} 已存在组件 {componentType.Name}，将被替换");
                // 释放旧组件到内存池
                var oldComponent = _components[componentType];
                MemoryPool.Release(oldComponent);
            }

            component.EntityId = _entityId;
            _components[componentType] = component;
        }

        /// <summary>
        /// 获取组件。
        /// </summary>
        /// <typeparam name="T">组件类型</typeparam>
        /// <returns>组件实例，如果不存在则返回 null</returns>
        public T GetComponent<T>() where T : class, IComponent
        {
            Type componentType = typeof(T);
            if (_components.TryGetValue(componentType, out var component))
            {
                return component as T;
            }
            return null;
        }

        /// <summary>
        /// 尝试获取组件。
        /// </summary>
        /// <typeparam name="T">组件类型</typeparam>
        /// <param name="component">输出的组件实例</param>
        /// <returns>是否成功获取</returns>
        public bool TryGetComponent<T>(out T component) where T : class, IComponent
        {
            Type componentType = typeof(T);
            if (_components.TryGetValue(componentType, out var comp))
            {
                component = comp as T;
                return component != null;
            }
            component = null;
            return false;
        }

        /// <summary>
        /// 检查是否拥有指定类型的组件。
        /// </summary>
        /// <typeparam name="T">组件类型</typeparam>
        /// <returns>是否拥有该组件</returns>
        public bool HasComponent<T>() where T : class, IComponent
        {
            return _components.ContainsKey(typeof(T));
        }

        /// <summary>
        /// 移除组件。
        /// </summary>
        /// <typeparam name="T">组件类型</typeparam>
        /// <returns>被移除的组件，如果不存在则返回 null</returns>
        public T RemoveComponent<T>() where T : class, IComponent
        {
            Type componentType = typeof(T);
            if (_components.TryGetValue(componentType, out var component))
            {
                _components.Remove(componentType);
                
                return component as T;
            }
            return null;
        }

        /// <summary>
        /// 获取所有组件。
        /// </summary>
        /// <returns>组件集合</returns>
        public IEnumerable<IComponent> GetAllComponents()
        {
            return _components.Values;
        }

        /// <summary>
        /// 清理实体数据，用于内存池回收。
        /// </summary>
        public void Clear()
        {
            // 释放所有组件到内存池
            foreach (var component in _components.Values)
            {
                MemoryPool.Release(component);
            }
            _components.Clear();

            _entityId = 0;
            _entityType = 0;
            _isAlive = false;
            _ownerWorld = null;
            
        }
    }
}