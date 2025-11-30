using TEngine;

namespace GameLogic.Entity
{
    /// <summary>
    /// 实体组件接口。
    /// 组件是纯数据容器，不包含业务逻辑。
    /// 实现 IMemory 接口以支持内存池管理。
    /// </summary>
    public interface IComponent : IMemory
    {
        /// <summary>
        /// 组件所属的实体 ID。
        /// </summary>
        int EntityId { get; set; }

        /// <summary>
        /// 组件是否已启用。
        /// </summary>
        bool IsEnabled { get; set; }
    }
}