using System;
using System.Collections.Generic;
using TEngine;

namespace GameLogic.Entity
{
    /// <summary>
    /// 实体接口。
    /// 实体是组件的容器，本身不包含业务逻辑。
    /// </summary>
    public interface IEntity : IMemory
    {
        /// <summary>
        /// 实体唯一标识符。
        /// </summary>
        int EntityId { get; }

        /// <summary>
        /// 实体类型标识。
        /// </summary>
        int EntityType { get; set; }

        /// <summary>
        /// 实体是否存活。
        /// </summary>
        bool IsAlive { get; set; }

        /// <summary>
        /// 实体所属的世界。
        /// </summary>
        EntityWorld OwnerWorld { get; set; }

        /// <summary>
        /// 添加组件。
        /// </summary>
        /// <typeparam name="T">组件类型</typeparam>
        /// <param name="component">组件实例</param>
        void AddComponent<T>(T component) where T : class, IComponent;

        /// <summary>
        /// 获取组件。
        /// </summary>
        /// <typeparam name="T">组件类型</typeparam>
        /// <returns>组件实例，如果不存在则返回 null</returns>
        T GetComponent<T>() where T : class, IComponent;

        /// <summary>
        /// 尝试获取组件。
        /// </summary>
        /// <typeparam name="T">组件类型</typeparam>
        /// <param name="component">输出的组件实例</param>
        /// <returns>是否成功获取</returns>
        bool TryGetComponent<T>(out T component) where T : class, IComponent;

        /// <summary>
        /// 检查是否拥有指定类型的组件。
        /// </summary>
        /// <typeparam name="T">组件类型</typeparam>
        /// <returns>是否拥有该组件</returns>
        bool HasComponent<T>() where T : class, IComponent;

        /// <summary>
        /// 移除组件。
        /// </summary>
        /// <typeparam name="T">组件类型</typeparam>
        /// <returns>被移除的组件，如果不存在则返回 null</returns>
        T RemoveComponent<T>() where T : class, IComponent;

        /// <summary>
        /// 获取所有组件。
        /// </summary>
        /// <returns>组件集合</returns>
        IEnumerable<IComponent> GetAllComponents();

        /// <summary>
        /// 初始化实体。
        /// </summary>
        /// <param name="entityId">实体 ID</param>
        /// <param name="entityType">实体类型</param>
        void Initialize(int entityId, int entityType);
    }
}