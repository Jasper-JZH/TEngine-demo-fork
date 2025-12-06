using UnityEngine;
using TEngine;

namespace GameLogic.Entity
{
    /// <summary>
    /// 移动组件。
    /// 存储实体的移动相关数据。
    /// </summary>
    public class MoveComponent : ComponentBase, IMemory
    {
        /// <summary>
        /// 当前速度向量。
        /// </summary>
        public Vector3 Velocity { get; set; }

        /// <summary>
        /// 移动速度（标量）。
        /// </summary>
        public float Speed { get; set; } = 5f;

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
        /// 是否有目标位置。
        /// </summary>
        public bool HasTarget { get; private set; }

        /// <summary>
        /// 目标位置。
        /// </summary>
        public Vector3 TargetPosition { get; private set; }

        /// <summary>
        /// 是否朝向移动方向。
        /// </summary>
        public bool FaceMovementDirection { get; set; } = true;

        /// <summary>
        /// 设置目标位置。
        /// </summary>
        /// <param name="targetPosition">目标位置</param>
        public void SetTarget(Vector3 targetPosition)
        {
            TargetPosition = targetPosition;
            HasTarget = true;
        }

        /// <summary>
        /// 清除目标位置。
        /// </summary>
        public void ClearTarget()
        {
            HasTarget = false;
            TargetPosition = Vector3.zero;
        }

        /// <summary>
        /// 清理组件数据。
        /// </summary>
        public override void Clear()
        {
            base.Clear();
            Velocity = Vector3.zero;
            Speed = 5f;
            MoveDirection = Vector3.zero;
            IsMoving = false;
            CanMove = true;
            HasTarget = false;
            TargetPosition = Vector3.zero;
            FaceMovementDirection = true;
        }
    }
}