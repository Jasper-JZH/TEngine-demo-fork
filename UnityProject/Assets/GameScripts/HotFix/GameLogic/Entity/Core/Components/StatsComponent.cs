using TEngine;

namespace GameLogic.Entity
{
    /// <summary>
    /// 属性组件。
    /// 存储等级、经验、攻击力等属性。
    /// </summary>
    public class StatsComponent : ComponentBase, IMemory
    {
        /// <summary>
        /// 当前等级。
        /// </summary>
        public int Level { get; set; } = 1;

        /// <summary>
        /// 当前经验值。
        /// </summary>
        public int CurrentExp { get; set; }

        /// <summary>
        /// 升级所需经验。
        /// </summary>
        public int ExpToNextLevel { get; set; } = 100;

        /// <summary>
        /// 攻击力。
        /// </summary>
        public float Attack { get; set; } = 10f;

        /// <summary>
        /// 防御力。
        /// </summary>
        public float Defense { get; set; } = 5f;

        /// <summary>
        /// 移动速度倍率。
        /// </summary>
        public float MoveSpeedMultiplier { get; set; } = 1f;

        /// <summary>
        /// 增加经验值。
        /// </summary>
        /// <param name="exp">增加的经验值</param>
        /// <returns>是否升级</returns>
        public bool AddExp(int exp)
        {
            if (exp <= 0)
            {
                return false;
            }

            CurrentExp += exp;
            return CheckLevelUp();
        }

        /// <summary>
        /// 检查是否满足升级条件。
        /// </summary>
        /// <returns>是否升级</returns>
        public bool CheckLevelUp()
        {
            if (CurrentExp >= ExpToNextLevel)
            {
                LevelUp();
                return true;
            }
            return false;
        }

        /// <summary>
        /// 升级处理。
        /// </summary>
        private void LevelUp()
        {
            Level++;
            CurrentExp -= ExpToNextLevel;
            
            // 计算下一级所需经验（简单公式：每级增加20%）
            ExpToNextLevel = (int)(ExpToNextLevel * 1.2f);
            
            // 升级时提升属性
            Attack += 2f;
            Defense += 1f;
            MoveSpeedMultiplier += 0.05f;
        }

        /// <summary>
        /// 清理组件数据。
        /// </summary>
        public override void Clear()
        {
            base.Clear();
            Level = 1;
            CurrentExp = 0;
            ExpToNextLevel = 100;
            Attack = 10f;
            Defense = 5f;
            MoveSpeedMultiplier = 1f;
        }
    }
}