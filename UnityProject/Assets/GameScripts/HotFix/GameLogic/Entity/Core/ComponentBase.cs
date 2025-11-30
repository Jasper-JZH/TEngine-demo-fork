namespace GameLogic.Entity
{
    /// <summary>
    /// 组件基类。
    /// 提供 IComponent 接口的默认实现。
    /// </summary>
    public abstract class ComponentBase : IComponent
    {
        /// <summary>
        /// 组件所属的实体 ID。
        /// </summary>
        public int EntityId { get; set; }

        /// <summary>
        /// 组件是否已启用。
        /// </summary>
        public bool IsEnabled { get; set; } = true;

        /// <summary>
        /// 清理组件数据，用于内存池回收。
        /// 子类应重写此方法以清理自身数据。
        /// </summary>
        public virtual void Clear()
        {
            EntityId = 0;
            IsEnabled = true;
        }
    }
}