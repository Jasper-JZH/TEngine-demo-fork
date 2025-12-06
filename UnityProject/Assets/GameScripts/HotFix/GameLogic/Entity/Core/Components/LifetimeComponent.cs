using TEngine;

namespace GameLogic.Entity
{
    /// <summary>
    /// 生命周期组件。
    /// 用于控制实体的存活时间（如投射物、临时效果等）。
    /// </summary>
    public class LifetimeComponent : ComponentBase, IMemory
    {
        /// <summary>
        /// 剩余存活时间（秒）。
        /// </summary>
        public float RemainingTime { get; set; }

        /// <summary>
        /// 初始存活时间（秒）。
        /// </summary>
        public float InitialTime { get; set; }

        /// <summary>
        /// 是否已过期。
        /// </summary>
        public bool IsExpired => RemainingTime <= 0f;

        /// <summary>
        /// 存活时间百分比（0-1）。
        /// </summary>
        public float TimePercent => InitialTime > 0f ? RemainingTime / InitialTime : 0f;

        /// <summary>
        /// 设置存活时间。
        /// </summary>
        /// <param name="time">存活时间（秒）</param>
        public void SetLifetime(float time)
        {
            InitialTime = time;
            RemainingTime = time;
        }

        /// <summary>
        /// 减少存活时间。
        /// </summary>
        /// <param name="deltaTime">减少的时间</param>
        /// <returns>是否已过期</returns>
        public bool Tick(float deltaTime)
        {
            if (IsExpired) return true;

            RemainingTime -= deltaTime;
            if (RemainingTime < 0f)
            {
                RemainingTime = 0f;
            }

            return IsExpired;
        }

        /// <summary>
        /// 清理组件数据。
        /// </summary>
        public override void Clear()
        {
            base.Clear();
            RemainingTime = 0f;
            InitialTime = 0f;
        }
    }
}