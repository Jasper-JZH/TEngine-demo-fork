namespace GameLogic.Entity
{
    /// <summary>
    /// 死亡标记组件。
    /// 标记死亡实体。
    /// </summary>
    public class DeadTag : ComponentBase
    {
        /// <summary>
        /// 清理组件数据。
        /// </summary>
        public override void Clear()
        {
            base.Clear();
            // 标记组件不需要清理额外数据
        }
    }

    /// <summary>
    /// 变换脏标记组件。
    /// 标记需要同步位置的实体。
    /// </summary>
    public class TransformDirtyTag : ComponentBase
    {
        /// <summary>
        /// 清理组件数据。
        /// </summary>
        public override void Clear()
        {
            base.Clear();
            // 标记组件不需要清理额外数据
        }
    }
}