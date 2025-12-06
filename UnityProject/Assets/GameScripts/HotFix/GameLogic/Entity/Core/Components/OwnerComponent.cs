using TEngine;

namespace GameLogic.Entity
{
    /// <summary>
    /// 归属关系组件。
    /// 表示实体间的归属关系。
    /// </summary>
    public class OwnerComponent : ComponentBase, IMemory
    {
        /// <summary>
        /// 拥有者实体ID。
        /// </summary>
        public int OwnerEntityId { get; private set; }

        /// <summary>
        /// 拥有者类型（玩家/敌人/环境等）。
        /// </summary>
        public int OwnerType { get; private set; }

        /// <summary>
        /// 设置拥有者信息。
        /// </summary>
        /// <param name="ownerEntityId">拥有者实体ID</param>
        /// <param name="ownerType">拥有者类型</param>
        public void SetOwner(int ownerEntityId, int ownerType)
        {
            OwnerEntityId = ownerEntityId;
            OwnerType = ownerType;
        }

        /// <summary>
        /// 获取拥有者实体ID。
        /// </summary>
        /// <returns>拥有者实体ID</returns>
        public int GetOwnerEntityId()
        {
            return OwnerEntityId;
        }

        /// <summary>
        /// 获取拥有者类型。
        /// </summary>
        /// <returns>拥有者类型</returns>
        public int GetOwnerType()
        {
            return OwnerType;
        }

        /// <summary>
        /// 获取拥有者信息。
        /// </summary>
        /// <param name="ownerEntityId">拥有者实体ID</param>
        /// <param name="ownerType">拥有者类型</param>
        public void GetOwner(out int ownerEntityId, out int ownerType)
        {
            ownerEntityId = OwnerEntityId;
            ownerType = OwnerType;
        }

        /// <summary>
        /// 清理组件数据。
        /// </summary>
        public override void Clear()
        {
            base.Clear();
            OwnerEntityId = 0;
            OwnerType = 0;
        }
    }
}