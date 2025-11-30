namespace GameLogic.Entity
{
    /// <summary>
    /// 系统接口。
    /// 系统负责处理具有特定组件组合的实体的业务逻辑。
    /// </summary>
    public interface ISystem
    {
        /// <summary>
        /// 系统优先级，数值越小越先执行。
        /// </summary>
        int Priority { get; }

        /// <summary>
        /// 系统是否已启用。
        /// </summary>
        bool IsEnabled { get; set; }

        /// <summary>
        /// 初始化系统。
        /// </summary>
        /// <param name="world">所属的实体世界</param>
        void Initialize(EntityWorld world);

        /// <summary>
        /// 清理系统资源。
        /// </summary>
        void Cleanup();
    }

    /// <summary>
    /// 可更新系统接口。
    /// 实现此接口的系统将在每帧被调用 Update 方法。
    /// </summary>
    public interface IUpdateSystem : ISystem
    {
        /// <summary>
        /// 每帧更新。
        /// </summary>
        /// <param name="deltaTime">帧时间间隔</param>
        void Update(float deltaTime);
    }

    /// <summary>
    /// 固定更新系统接口。
    /// 实现此接口的系统将在固定时间步长被调用 FixedUpdate 方法。
    /// </summary>
    public interface IFixedUpdateSystem : ISystem
    {
        /// <summary>
        /// 固定时间步长更新。
        /// </summary>
        /// <param name="fixedDeltaTime">固定时间步长</param>
        void FixedUpdate(float fixedDeltaTime);
    }

    /// <summary>
    /// 延迟更新系统接口。
    /// 实现此接口的系统将在所有 Update 系统执行完毕后被调用。
    /// </summary>
    public interface ILateUpdateSystem : ISystem
    {
        /// <summary>
        /// 延迟更新。
        /// </summary>
        /// <param name="deltaTime">帧时间间隔</param>
        void LateUpdate(float deltaTime);
    }
}