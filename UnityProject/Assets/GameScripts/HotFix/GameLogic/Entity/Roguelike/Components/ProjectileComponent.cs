using UnityEngine;
using TEngine;

namespace GameLogic.Entity.Roguelike
{
    /// <summary>
    /// 投射物类型枚举。
    /// </summary>
    public enum ProjectileType
    {
        /// <summary>
        /// 直线飞行。
        /// </summary>
        Linear = 0,

        /// <summary>
        /// 追踪目标。
        /// </summary>
        Homing = 1,

        /// <summary>
        /// 抛物线。
        /// </summary>
        Parabolic = 2,

        /// <summary>
        /// 范围扩散。
        /// </summary>
        Spread = 3
    }

    /// <summary>
    /// 投射物组件。
    /// 存储投射物的特有属性。
    /// </summary>
    public class ProjectileComponent : ComponentBase, IMemory
    {
        /// <summary>
        /// 投射物类型。
        /// </summary>
        public ProjectileType Type { get; set; } = ProjectileType.Linear;

        /// <summary>
        /// 发射者实体ID。
        /// </summary>
        public int OwnerId { get; set; }

        /// <summary>
        /// 目标实体ID（用于追踪类型）。
        /// </summary>
        public int TargetId { get; set; }

        /// <summary>
        /// 伤害值。
        /// </summary>
        public float Damage { get; set; }

        /// <summary>
        /// 飞行速度。
        /// </summary>
        public float Speed { get; set; } = 10f;

        /// <summary>
        /// 飞行方向。
        /// </summary>
        public Vector3 Direction { get; set; }

        /// <summary>
        /// 是否可穿透（穿透后继续飞行）。
        /// </summary>
        public bool IsPiercing { get; set; }

        /// <summary>
        /// 最大穿透次数。
        /// </summary>
        public int MaxPierceCount { get; set; } = 1;

        /// <summary>
        /// 当前穿透次数。
        /// </summary>
        public int CurrentPierceCount { get; set; }

        /// <summary>
        /// 碰撞半径。
        /// </summary>
        public float CollisionRadius { get; set; } = 0.5f;

        /// <summary>
        /// 是否已命中目标。
        /// </summary>
        public bool HasHit { get; set; }

        /// <summary>
        /// 追踪转向速度（度/秒）。
        /// </summary>
        public float HomingTurnSpeed { get; set; } = 180f;

        /// <summary>
        /// 是否可以继续穿透。
        /// </summary>
        public bool CanPierce => IsPiercing && CurrentPierceCount < MaxPierceCount;

        /// <summary>
        /// 记录一次穿透。
        /// </summary>
        public void RecordPierce()
        {
            CurrentPierceCount++;
        }

        /// <summary>
        /// 清理组件数据。
        /// </summary>
        public override void Clear()
        {
            base.Clear();
            Type = ProjectileType.Linear;
            OwnerId = 0;
            TargetId = 0;
            Damage = 0f;
            Speed = 10f;
            Direction = Vector3.zero;
            IsPiercing = false;
            MaxPierceCount = 1;
            CurrentPierceCount = 0;
            CollisionRadius = 0.5f;
            HasHit = false;
            HomingTurnSpeed = 180f;
        }
    }
}