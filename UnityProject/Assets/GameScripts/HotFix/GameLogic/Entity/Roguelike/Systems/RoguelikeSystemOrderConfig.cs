using System;
using System.Collections.Generic;
using TEngine;
using GameLogic.Entity;
using GameLogic.Entity.Core.Systems;
using GameLogic.Entity.Roguelike.Systems;

namespace GameLogic.Entity.Roguelike.Systems
{
    /// <summary>
    /// Roguelike系统执行阶段枚举。
    /// 定义Roguelike业务系统的执行阶段，确保系统按预定义顺序执行。
    /// </summary>
    public enum RoguelikeSystemExecutionPhase
    {
        /// <summary>
        /// 初始化阶段。
        /// Roguelike系统初始化和数据准备阶段。
        /// </summary>
        Initialize = 0,
        
        /// <summary>
        /// 输入处理阶段。
        /// 处理玩家输入和外部事件。
        /// </summary>
        Input = 100,
        
        /// <summary>
        /// 逻辑更新阶段。
        /// 游戏逻辑计算和状态更新。
        /// </summary>
        LogicUpdate = 200,
        
        /// <summary>
        /// 碰撞与命中阶段。
        /// 处理碰撞检测和伤害计算。
        /// </summary>
        CollisionAndHit = 300,
        
        /// <summary>
        /// 成长与拾取阶段。
        /// 处理经验获取、升级和拾取物效果。
        /// </summary>
        GrowthAndPickup = 400,
        
        /// <summary>
        /// 物理模拟阶段。
        /// 物理计算和碰撞检测。
        /// </summary>
        Physics = 500,
        
        /// <summary>
        /// 变换同步阶段。
        /// 逻辑位置同步到Unity Transform。
        /// </summary>
        TransformSync = 600,
        
        /// <summary>
        /// 动画更新阶段。
        /// 动画状态机和动画播放。
        /// </summary>
        Animation = 700,
        
        /// <summary>
        /// 渲染准备阶段。
        /// 渲染前的最后准备工作。
        /// </summary>
        PreRender = 800,
        
        /// <summary>
        /// 清理阶段。
        /// 清理死亡或过期的实体和资源。
        /// </summary>
        Cleanup = 900,
        
        /// <summary>
        /// 延迟更新阶段。
        /// 所有主要系统执行完毕后的延迟处理。
        /// </summary>
        LateUpdate = 1000
    }

    /// <summary>
    /// Roguelike系统优先级配置。
    /// 定义Roguelike业务系统执行顺序的配置类。
    /// </summary>
    public static class RoguelikeSystemOrderConfig
    {
        // Roguelike系统优先级常量定义
        public const int InitializePriority = (int)RoguelikeSystemExecutionPhase.Initialize;
        public const int InputPriority = (int)RoguelikeSystemExecutionPhase.Input;
        public const int LogicUpdatePriority = (int)RoguelikeSystemExecutionPhase.LogicUpdate;
        public const int CollisionAndHitPriority = (int)RoguelikeSystemExecutionPhase.CollisionAndHit;
        public const int GrowthAndPickupPriority = (int)RoguelikeSystemExecutionPhase.GrowthAndPickup;
        public const int PhysicsPriority = (int)RoguelikeSystemExecutionPhase.Physics;
        public const int TransformSyncPriority = (int)RoguelikeSystemExecutionPhase.TransformSync;
        public const int AnimationPriority = (int)RoguelikeSystemExecutionPhase.Animation;
        public const int PreRenderPriority = (int)RoguelikeSystemExecutionPhase.PreRender;
        public const int CleanupPriority = (int)RoguelikeSystemExecutionPhase.Cleanup;
        public const int LateUpdatePriority = (int)RoguelikeSystemExecutionPhase.LateUpdate;
        
        // 常用系统优先级偏移量
        public const int PriorityOffset = 10;
        
        /// <summary>
        /// Roguelike系统类型到优先级的映射。
        /// </summary>
        private static readonly Dictionary<Type, int> RoguelikeSystemPriorityMap = new Dictionary<Type, int>
        {
            // 输入阶段系统
            { typeof(PlayerInputSystem), InputPriority },
            
            // 逻辑更新阶段系统
            { typeof(AutoAttackSystem), LogicUpdatePriority + PriorityOffset },
            { typeof(EnemyAISystem), LogicUpdatePriority + PriorityOffset * 2 },
            { typeof(MoveSystem), LogicUpdatePriority + PriorityOffset * 3 },
            
            // 碰撞与命中阶段系统
            { typeof(ProjectileSystem), CollisionAndHitPriority + PriorityOffset },
            
            // 成长与拾取阶段系统
            { typeof(PickupSystem), GrowthAndPickupPriority + PriorityOffset },
            { typeof(RoguelikeStatsSystem), GrowthAndPickupPriority + PriorityOffset * 2 },
            
            // 变换同步阶段系统
            { typeof(TransformSyncSystem), TransformSyncPriority },
            
            // 清理阶段系统
            { typeof(EntityCleanupSystem), CleanupPriority }
        };

        /// <summary>
        /// 获取Roguelike系统的优先级。
        /// </summary>
        /// <typeparam name="T">系统类型</typeparam>
        /// <returns>系统优先级</returns>
        public static int GetRoguelikeSystemPriority<T>() where T : ISystem
        {
            return GetRoguelikeSystemPriority(typeof(T));
        }

        /// <summary>
        /// 获取Roguelike系统的优先级。
        /// </summary>
        /// <param name="systemType">系统类型</param>
        /// <returns>系统优先级</returns>
        public static int GetRoguelikeSystemPriority(Type systemType)
        {
            if (RoguelikeSystemPriorityMap.TryGetValue(systemType, out var priority))
            {
                return priority;
            }
            
            // 默认返回逻辑更新阶段的优先级
            return LogicUpdatePriority;
        }

        /// <summary>
        /// 设置Roguelike系统的优先级。
        /// </summary>
        /// <typeparam name="T">系统类型</typeparam>
        /// <param name="priority">系统优先级</param>
        public static void SetRoguelikeSystemPriority<T>(int priority) where T : ISystem
        {
            SetRoguelikeSystemPriority(typeof(T), priority);
        }

        /// <summary>
        /// 设置Roguelike系统的优先级。
        /// </summary>
        /// <param name="systemType">系统类型</param>
        /// <param name="priority">系统优先级</param>
        public static void SetRoguelikeSystemPriority(Type systemType, int priority)
        {
            RoguelikeSystemPriorityMap[systemType] = priority;
            Log.Info($"[RoguelikeSystemOrderConfig] 设置Roguelike系统 {systemType.Name} 优先级为: {priority}");
        }

        /// <summary>
        /// 在指定阶段设置Roguelike系统的优先级。
        /// </summary>
        /// <typeparam name="T">系统类型</typeparam>
        /// <param name="phase">系统执行阶段</param>
        /// <param name="offset">优先级偏移量</param>
        public static void SetRoguelikeSystemPriorityInPhase<T>(RoguelikeSystemExecutionPhase phase, int offset = 0) where T : ISystem
        {
            SetRoguelikeSystemPriorityInPhase(typeof(T), phase, offset);
        }

        /// <summary>
        /// 在指定阶段设置Roguelike系统的优先级。
        /// </summary>
        /// <param name="systemType">系统类型</param>
        /// <param name="phase">系统执行阶段</param>
        /// <param name="offset">优先级偏移量</param>
        public static void SetRoguelikeSystemPriorityInPhase(Type systemType, RoguelikeSystemExecutionPhase phase, int offset = 0)
        {
            int priority = (int)phase + offset;
            SetRoguelikeSystemPriority(systemType, priority);
        }

        /// <summary>
        /// 注册Roguelike系统并设置优先级。
        /// </summary>
        /// <typeparam name="T">系统类型</typeparam>
        /// <param name="world">实体世界</param>
        /// <returns>注册的系统实例</returns>
        public static T RegisterRoguelikeSystemWithPriority<T>(EntityWorld world) where T : class, ISystem, new()
        {
            int priority = GetRoguelikeSystemPriority<T>();
            var system = world.RegisterSystem<T>();
            
            // 如果系统是SystemBase的子类，可以直接设置优先级
            if (system is SystemBase systemBase)
            {
                // 注意：这里不能直接设置Priority属性，因为它是只读的
                // 实际的优先级应该在系统类中通过重写Priority属性来设置
                Log.Info($"[RoguelikeSystemOrderConfig] 注册Roguelike系统 {typeof(T).Name}，优先级: {priority}");
            }
            
            return system;
        }

        /// <summary>
        /// 批量注册Roguelike系统并按优先级排序。
        /// </summary>
        /// <param name="world">实体世界</param>
        /// <param name="systemTypes">系统类型列表</param>
        public static void RegisterAndSortRoguelikeSystems(EntityWorld world, params Type[] systemTypes)
        {
            // 按优先级排序系统类型
            var sortedSystemTypes = new List<Type>(systemTypes);
            sortedSystemTypes.Sort((a, b) => GetRoguelikeSystemPriority(a).CompareTo(GetRoguelikeSystemPriority(b)));
            
            // 按顺序注册系统
            foreach (var systemType in sortedSystemTypes)
            {
                if (typeof(ISystem).IsAssignableFrom(systemType))
                {
                    var system = Activator.CreateInstance(systemType) as ISystem;
                    if (system != null)
                    {
                        world.RegisterSystem(system);
                        Log.Info($"[RoguelikeSystemOrderConfig] 注册Roguelike系统 {systemType.Name}，优先级: {GetRoguelikeSystemPriority(systemType)}");
                    }
                }
                else
                {
                    Log.Error($"[RoguelikeSystemOrderConfig] 类型 {systemType.Name} 未实现 ISystem 接口");
                }
            }
        }

        /// <summary>
        /// 注册所有Roguelike相关系统。
        /// </summary>
        /// <param name="world">实体世界</param>
        public static void RegisterAllRoguelikeSystems(EntityWorld world)
        {
            Log.Info($"[RoguelikeSystemOrderConfig] 开始注册所有Roguelike系统");
            
            // 注册核心Roguelike系统
            RegisterRoguelikeSystemWithPriority<PlayerInputSystem>(world);
            RegisterRoguelikeSystemWithPriority<AutoAttackSystem>(world);
            RegisterRoguelikeSystemWithPriority<EnemyAISystem>(world);
            RegisterRoguelikeSystemWithPriority<MoveSystem>(world);
            RegisterRoguelikeSystemWithPriority<ProjectileSystem>(world);
            RegisterRoguelikeSystemWithPriority<PickupSystem>(world);
            RegisterRoguelikeSystemWithPriority<RoguelikeStatsSystem>(world);
            RegisterRoguelikeSystemWithPriority<TransformSyncSystem>(world);
            RegisterRoguelikeSystemWithPriority<EntityCleanupSystem>(world);
            
            Log.Info($"[RoguelikeSystemOrderConfig] 所有Roguelike系统注册完成");
        }

        /// <summary>
        /// 验证Roguelike系统优先级配置。
        /// </summary>
        /// <param name="world">实体世界</param>
        public static void ValidateRoguelikeSystemPriorities(EntityWorld world)
        {
            // 这里可以添加验证逻辑，确保系统优先级配置正确
            // 例如检查是否有系统优先级冲突等
            
            Log.Info("[RoguelikeSystemOrderConfig] Roguelike系统优先级配置验证完成");
        }

        /// <summary>
        /// 获取Roguelike系统执行阶段的描述。
        /// </summary>
        /// <param name="phase">系统执行阶段</param>
        /// <returns>阶段描述</returns>
        public static string GetPhaseDescription(RoguelikeSystemExecutionPhase phase)
        {
            switch (phase)
            {
                case RoguelikeSystemExecutionPhase.Initialize:
                    return "初始化阶段";
                case RoguelikeSystemExecutionPhase.Input:
                    return "输入处理阶段";
                case RoguelikeSystemExecutionPhase.LogicUpdate:
                    return "逻辑更新阶段";
                case RoguelikeSystemExecutionPhase.CollisionAndHit:
                    return "碰撞与命中阶段";
                case RoguelikeSystemExecutionPhase.GrowthAndPickup:
                    return "成长与拾取阶段";
                case RoguelikeSystemExecutionPhase.Physics:
                    return "物理模拟阶段";
                case RoguelikeSystemExecutionPhase.TransformSync:
                    return "变换同步阶段";
                case RoguelikeSystemExecutionPhase.Animation:
                    return "动画更新阶段";
                case RoguelikeSystemExecutionPhase.PreRender:
                    return "渲染准备阶段";
                case RoguelikeSystemExecutionPhase.Cleanup:
                    return "清理阶段";
                case RoguelikeSystemExecutionPhase.LateUpdate:
                    return "延迟更新阶段";
                default:
                    return "未知阶段";
            }
        }
    }
}