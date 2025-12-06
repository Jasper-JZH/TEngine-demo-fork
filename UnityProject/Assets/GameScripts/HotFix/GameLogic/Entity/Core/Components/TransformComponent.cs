using UnityEngine;
using TEngine;

namespace GameLogic.Entity
{
    /// <summary>
    /// 变换组件。
    /// 存储实体的位置、旋转和缩放信息。
    /// </summary>
    public class TransformComponent : ComponentBase, IMemory
    {
        /// <summary>
        /// 位置。
        /// </summary>
        public Vector3 Position { get; set; }

        /// <summary>
        /// 旋转。
        /// </summary>
        public Quaternion Rotation { get; set; } = Quaternion.identity;

        /// <summary>
        /// 缩放。
        /// </summary>
        public Vector3 Scale { get; set; } = Vector3.one;

        /// <summary>
        /// 前方向。
        /// </summary>
        public Vector3 Forward => Rotation * Vector3.forward;

        /// <summary>
        /// 右方向。
        /// </summary>
        public Vector3 Right => Rotation * Vector3.right;

        /// <summary>
        /// 上方向。
        /// </summary>
        public Vector3 Up => Rotation * Vector3.up;

        /// <summary>
        /// 清理组件数据。
        /// </summary>
        public override void Clear()
        {
            base.Clear();
            Position = Vector3.zero;
            Rotation = Quaternion.identity;
            Scale = Vector3.one;
        }
    }
}