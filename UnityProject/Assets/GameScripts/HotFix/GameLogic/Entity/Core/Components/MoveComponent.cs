using UnityEngine;

namespace GameLogic.Entity
{
    /// <summary>
    /// 移动组件。
    /// 存储实体的移动相关数据。
    /// </summary>
    public class MoveComponent : ComponentBase
    {
        /// <summary>
        /// 当前速度向量。
        /// </summary>
        public Vector3 Velocity { get; set; }

        /// <summary>
        /// 移动速度（标量）。
        /// </summary>
        public float MoveSpeed { get; set; } = 5f;

        /// <summary>
        /// 移动方向（归一化）。
        /// </summary>
        public Vector3 MoveDirection { get; set; }

        /// <summary>
        /// 是否正在移动。
        /// </summary>
        public bool IsMoving { get; set; }

        /// <summary>
        /// 是否可以移动。
        /// </summary>
        public bool CanMove { get; set; } = true;

        /// <summary>
        /// 清理组件数据。
        /// </summary>
        public override void Clear()
        {
            base.Clear();
            Velocity = Vector3.zero;
            MoveSpeed = 5f;
            MoveDirection = Vector3.zero;
            IsMoving = false;
            CanMove = true;
        }
    }
}