using TEngine;

namespace GameLogic.Entity.Roguelike
{
    /// <summary>
    /// 战斗组件。
    /// 存储实体的战斗相关属性（攻击力、防御力、暴击等）。
    /// </summary>
    public class CombatComponent : ComponentBase, IMemory
    {
        /// <summary>
        /// 基础攻击力。
        /// </summary>
        public float BaseAttack { get; set; }

        /// <summary>
        /// 攻击力加成（百分比，1.0 = 100%）。
        /// </summary>
        public float AttackMultiplier { get; set; } = 1f;

        /// <summary>
        /// 最终攻击力。
        /// </summary>
        public float FinalAttack => BaseAttack * AttackMultiplier;

        /// <summary>
        /// 基础防御力。
        /// </summary>
        public float BaseDefense { get; set; }

        /// <summary>
        /// 防御力加成（百分比）。
        /// </summary>
        public float DefenseMultiplier { get; set; } = 1f;

        /// <summary>
        /// 最终防御力。
        /// </summary>
        public float FinalDefense => BaseDefense * DefenseMultiplier;

        /// <summary>
        /// 暴击率（0-1）。
        /// </summary>
        public float CriticalRate { get; set; }

        /// <summary>
        /// 暴击伤害倍率（默认1.5倍）。
        /// </summary>
        public float CriticalDamage { get; set; } = 1.5f;

        /// <summary>
        /// 攻击范围。
        /// </summary>
        public float AttackRange { get; set; } = 1f;

        /// <summary>
        /// 攻击间隔（秒）。
        /// </summary>
        public float AttackInterval { get; set; } = 1f;

        /// <summary>
        /// 当前攻击冷却时间。
        /// </summary>
        public float AttackCooldown { get; set; }

        /// <summary>
        /// 是否可以攻击。
        /// </summary>
        public bool CanAttack => AttackCooldown <= 0f;

        /// <summary>
        /// 执行攻击（重置冷却）。
        /// </summary>
        public void DoAttack()
        {
            AttackCooldown = AttackInterval;
        }

        /// <summary>
        /// 更新攻击冷却。
        /// </summary>
        /// <param name="deltaTime">时间增量</param>
        public void UpdateCooldown(float deltaTime)
        {
            if (AttackCooldown > 0f)
            {
                AttackCooldown -= deltaTime;
                if (AttackCooldown < 0f)
                {
                    AttackCooldown = 0f;
                }
            }
        }

        /// <summary>
        /// 计算对目标的伤害。
        /// </summary>
        /// <param name="targetDefense">目标防御力</param>
        /// <param name="isCritical">是否暴击（输出参数）</param>
        /// <returns>最终伤害值</returns>
        public float CalculateDamage(float targetDefense, out bool isCritical)
        {
            float damage = FinalAttack;

            // 计算暴击
            isCritical = UnityEngine.Random.value < CriticalRate;
            if (isCritical)
            {
                damage *= CriticalDamage;
            }

            // 计算防御减伤（简单公式：伤害 = 攻击 * 100 / (100 + 防御)）
            float damageReduction = 100f / (100f + targetDefense);
            damage *= damageReduction;

            return damage > 0f ? damage : 0f;
        }

        /// <summary>
        /// 清理组件数据。
        /// </summary>
        public override void Clear()
        {
            base.Clear();
            BaseAttack = 0f;
            AttackMultiplier = 1f;
            BaseDefense = 0f;
            DefenseMultiplier = 1f;
            CriticalRate = 0f;
            CriticalDamage = 1.5f;
            AttackRange = 1f;
            AttackInterval = 1f;
            AttackCooldown = 0f;
        }
    }
}