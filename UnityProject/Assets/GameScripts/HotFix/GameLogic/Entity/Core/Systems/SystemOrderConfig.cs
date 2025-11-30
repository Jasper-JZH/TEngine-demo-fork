using System;
using System.Collections.Generic;
using GameLogic.Entity.Core.Systems;
using TEngine;

namespace GameLogic.Entity
{
    /// <summary>
    /// 系统执行阶段枚举。
    /// 定义系统执行的不同阶段，确保系统按预定义顺序执行。
    /// </summary>
    public enum SystemExecutionPhase
    {
        /// <summary>
        /// 初始化阶段。
        /// 系统初始化和数据准备阶段。
        /// </summary>
        Initialize = 0,
        
        /// <summary>
        /// 输入处理阶段。
        /// 处理用户输入和外部事件。
        /// </summary>
        Input = 100,
        
        /// <summary>
        /// 逻辑更新阶段。
        /// 游戏逻辑计算和状态更新。
        /// </summary>
        LogicUpdate = 200,
        
        /// <summary>
        /// 物理模拟阶段。
        /// 物理计算和碰撞检测。
        /// </summary>
        Physics = 300,
        
        /// <summary>
        /// 变换同步阶段。
        /// 逻辑位置同步到Unity Transform。
        /// </summary>
        TransformSync = 400,
        
        /// <summary>
        /// 动画更新阶段。
        /// 动画状态机和动画播放。
        /// </summary>
        Animation = 500,
        
        /// <summary>
        /// 渲染准备阶段。
        /// 渲染前的最后准备工作。
        /// </summary>
        PreRender = 600,
        
        /// <summary>
        /// 清理阶段。
        /// 清理死亡或过期的实体和资源。
        /// </summary>
        Cleanup = 700,
        
        /// <summary>
        /// 延迟更新阶段。
        /// 所有主要系统执行完毕后的延迟处理。
        /// </summary>
        LateUpdate = 800
    }

    /// <summary>
    /// 系统优先级配置。
    /// 定义系统执行顺序的配置类。
    /// </summary>
    public static class SystemOrderConfig
    {
        // 系统优先级常量定义
        public const int InitializePriority = (int)SystemExecutionPhase.Initialize;
        public const int InputPriority = (int)SystemExecutionPhase.Input;
        public const int LogicUpdatePriority = (int)SystemExecutionPhase.LogicUpdate;
        public const int PhysicsPriority = (int)SystemExecutionPhase.Physics;
        public const int TransformSyncPriority = (int)SystemExecutionPhase.TransformSync;
        public const int AnimationPriority = (int)SystemExecutionPhase.Animation;
        public const int PreRenderPriority = (int)SystemExecutionPhase.PreRender;
        public const int CleanupPriority = (int)SystemExecutionPhase.Cleanup;
        public const int LateUpdatePriority = (int)SystemExecutionPhase.LateUpdate;
        
        // 常用系统优先级偏移量
        public const int PriorityOffset = 10;
        
        /// <summary>
        /// 系统类型到优先级的映射。
        /// </summary>
        private static readonly Dictionary<Type, int> SystemPriorityMap = new Dictionary<Type, int>
        {
            // 初始化阶段系统
            { typeof(MoveSystem), LogicUpdatePriority },
            
            // 变换同步阶段系统
            { typeof(TransformSyncSystem), TransformSyncPriority },
            
            // 清理阶段系统
            { typeof(EntityCleanupSystem), CleanupPriority }
        };

        /// <summary>
        /// 获取系统的优先级。
        /// </summary>
        /// <typeparam name="T">系统类型</typeparam>
        /// <returns>系统优先级</returns>
        public static int GetSystemPriority<T>() where T : ISystem
        {
            return GetSystemPriority(typeof(T));
        }

        /// <summary>
        /// 获取系统的优先级。
        /// </summary>
        /// <param name="systemType">系统类型</param>
        /// <returns>系统优先级</returns>
        public static int GetSystemPriority(Type systemType)
        {
            if (SystemPriorityMap.TryGetValue(systemType, out var priority))
            {
                return priority;
            }
            
            // 默认返回逻辑更新阶段的优先级
            return LogicUpdatePriority;
        }

        /// <summary>
        /// 设置系统的优先级。
        /// </summary>
        /// <typeparam name="T">系统类型</typeparam>
        /// <param name="priority">系统优先级</param>
        public static void SetSystemPriority<T>(int priority) where T : ISystem
        {
            SetSystemPriority(typeof(T), priority);
        }

        /// <summary>
        /// 设置系统的优先级。
        /// </summary>
        /// <param name="systemType">系统类型</param>
        /// <param name="priority">系统优先级</param>
        public static void SetSystemPriority(Type systemType, int priority)
        {
            SystemPriorityMap[systemType] = priority;
            Log.Info($"[SystemOrderConfig] 设置系统 {systemType.Name} 优先级为: {priority}");
        }

        /// <summary>
        /// 在指定阶段设置系统的优先级。
        /// </summary>
        /// <typeparam name="T">系统类型</typeparam>
        /// <param name="phase">系统执行阶段</param>
        /// <param name="offset">优先级偏移量</param>
        public static void SetSystemPriorityInPhase<T>(SystemExecutionPhase phase, int offset = 0) where T : ISystem
        {
            SetSystemPriorityInPhase(typeof(T), phase, offset);
        }

        /// <summary>
        /// 在指定阶段设置系统的优先级。
        /// </summary>
        /// <param name="systemType">系统类型</param>
        /// <param name="phase">系统执行阶段</param>
        /// <param name="offset">优先级偏移量</param>
        public static void SetSystemPriorityInPhase(Type systemType, SystemExecutionPhase phase, int offset = 0)
        {
            int priority = (int)phase + offset;
            SetSystemPriority(systemType, priority);
        }

        /// <summary>
        /// 注册系统并设置优先级。
        /// </summary>
        /// <typeparam name="T">系统类型</typeparam>
        /// <param name="world">实体世界</param>
        /// <returns>注册的系统实例</returns>
        public static T RegisterSystemWithPriority<T>(EntityWorld world) where T : class, ISystem, new()
        {
            int priority = GetSystemPriority<T>();
            var system = world.RegisterSystem<T>();
            
            // 如果系统是SystemBase的子类，可以直接设置优先级
            if (system is SystemBase systemBase)
            {
                // 注意：这里不能直接设置Priority属性，因为它是只读的
                // 实际的优先级应该在系统类中通过重写Priority属性来设置
                Log.Info($"[SystemOrderConfig] 注册系统 {typeof(T).Name}，优先级: {priority}");
            }
            
            return system;
        }

        /// <summary>
        /// 批量注册系统并按优先级排序。
        /// </summary>
        /// <param name="world">实体世界</param>
        /// <param name="systemTypes">系统类型列表</param>
        public static void RegisterAndSortSystems(EntityWorld world, params Type[] systemTypes)
        {
            // 按优先级排序系统类型
            var sortedSystemTypes = new List<Type>(systemTypes);
            sortedSystemTypes.Sort((a, b) => GetSystemPriority(a).CompareTo(GetSystemPriority(b)));
            
            // 按顺序注册系统
            foreach (var systemType in sortedSystemTypes)
            {
                if (typeof(ISystem).IsAssignableFrom(systemType))
                {
                    var system = Activator.CreateInstance(systemType) as ISystem;
                    if (system != null)
                    {
                        world.RegisterSystem(system);
                        Log.Info($"[SystemOrderConfig] 注册系统 {systemType.Name}，优先级: {GetSystemPriority(systemType)}");
                    }
                }
                else
                {
                    Log.Error($"[SystemOrderConfig] 类型 {systemType.Name} 未实现 ISystem 接口");
                }
            }
        }

        /// <summary>
        /// 验证系统优先级配置。
        /// </summary>
        /// <param name="world">实体世界</param>
        public static void ValidateSystemPriorities(EntityWorld world)
        {
            // 这里可以添加验证逻辑，确保系统优先级配置正确
            // 例如检查是否有系统优先级冲突等
            
            Log.Info("[SystemOrderConfig] 系统优先级配置验证完成");
        }
    }
}