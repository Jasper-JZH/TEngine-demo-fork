using TEngine;

namespace GameLogic.Entity
{
    /// <summary>
    /// 生命值组件。
    /// 存储实体的生命值相关数据。
    /// </summary>
    public class HealthComponent : ComponentBase, IMemory
    {
        /// <summary>
        /// 当前生命值。
        /// </summary>
        public int CurrentHp { get; set; }

        /// <summary>
        /// 最大生命值。
        /// </summary>
        public int MaxHp { get; set; }

        /// <summary>
        /// 是否已死亡。
        /// </summary>
        public bool IsDead => CurrentHp <= 0;

        /// <summary>
        /// 是否无敌。
        /// </summary>
        public bool IsInvincible { get; set; }

        /// <summary>
        /// 生命值百分比（0-1）。
        /// </summary>
        public float HpPercent => MaxHp > 0 ? (float)CurrentHp / MaxHp : 0f;

        /// <summary>
        /// 受到伤害。
        /// </summary>
        /// <param name="damage">伤害值</param>
        /// <returns>实际受到的伤害</returns>
        public int TakeDamage(int damage)
        {
            if (IsInvincible || IsDead || damage <= 0)
            {
                return 0;
            }

            int actualDamage = damage;
            CurrentHp -= actualDamage;
            if (CurrentHp < 0)
            {
                CurrentHp = 0;
            }

            return actualDamage;
        }

        /// <summary>
        /// 恢复生命值。
        /// </summary>
        /// <param name="amount">恢复量</param>
        /// <returns>实际恢复的生命值</returns>
        public int Heal(int amount)
        {
            if (IsDead || amount <= 0)
            {
                return 0;
            }

            int oldHp = CurrentHp;
            CurrentHp += amount;
            if (CurrentHp > MaxHp)
            {
                CurrentHp = MaxHp;
            }

            return CurrentHp - oldHp;
        }

        /// <summary>
        /// 清理组件数据。
        /// </summary>
        public override void Clear()
        {
            base.Clear();
            CurrentHp = 0;
            MaxHp = 0;
            IsInvincible = false;
        }
    }
}