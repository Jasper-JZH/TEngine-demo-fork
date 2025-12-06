using TEngine;
using GameLogic.Entity.Core;

namespace GameLogic.Entity
{
    /// <summary>
    /// 系统基类。
    /// 提供 ISystem 接口的默认实现。
    /// </summary>
    public abstract class SystemBase : ISystem
    {
        /// <summary>
        /// 所属的实体世界。
        /// </summary>
        protected EntityWorld World { get; private set; }

        /// <summary>
        /// 实体事件桥接器。
        /// </summary>
        protected IEntityEventBridge EventBridge { get; private set; }

        /// <summary>
        /// 系统优先级，数值越小越先执行。
        /// 默认为 0。
        /// </summary>
        public virtual int Priority => 0;

        /// <summary>
        /// 系统是否已启用。
        /// </summary>
        public bool IsEnabled { get; set; } = true;

        /// <summary>
        /// 初始化系统。
        /// </summary>
        /// <param name="world">所属的实体世界</param>
        public virtual void Initialize(EntityWorld world)
        {
            World = world;
            Log.Info($"[{GetType().Name}] 系统初始化完成");
        }

        /// <summary>
        /// 设置事件桥接器。
        /// </summary>
        /// <param name="eventBridge">事件桥接器实例</param>
        public virtual void SetEventBridge(IEntityEventBridge eventBridge)
        {
            EventBridge = eventBridge;
            Log.Info($"[{GetType().Name}] 事件桥接器设置完成");
        }

        /// <summary>
        /// 清理系统资源。
        /// </summary>
        public virtual void Cleanup()
        {
            World = null;
            EventBridge = null;
            Log.Info($"[{GetType().Name}] 系统清理完成");
        }
    }

    /// <summary>
    /// 可更新系统基类。
    /// </summary>
    public abstract class UpdateSystemBase : SystemBase, IUpdateSystem
    {
        /// <summary>
        /// 每帧更新。
        /// </summary>
        /// <param name="deltaTime">帧时间间隔</param>
        public abstract void Update(float deltaTime);
    }

    /// <summary>
    /// 固定更新系统基类。
    /// </summary>
    public abstract class FixedUpdateSystemBase : SystemBase, IFixedUpdateSystem
    {
        /// <summary>
        /// 固定时间步长更新。
        /// </summary>
        /// <param name="fixedDeltaTime">固定时间步长</param>
        public abstract void FixedUpdate(float fixedDeltaTime);
    }

    /// <summary>
    /// 延迟更新系统基类。
    /// </summary>
    public abstract class LateUpdateSystemBase : SystemBase, ILateUpdateSystem
    {
        /// <summary>
        /// 延迟更新。
        /// </summary>
        /// <param name="deltaTime">帧时间间隔</param>
        public abstract void LateUpdate(float deltaTime);
    }
}