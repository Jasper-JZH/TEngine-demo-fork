using TEngine;

namespace GameLogic.Entity.Roguelike.Components
{
    /// <summary>
    /// 敌人配置引用组件。
    /// 引用敌人配置，提供属性计算方法。
    /// </summary>
    public class EnemyConfigRefComponent : ComponentBase, IMemory
    {
        private int _enemyConfigId;
        private int _level;
        private float _difficultyMultiplier;

        /// <summary>
        /// 敌人配置ID。
        /// </summary>
        public int EnemyConfigId
        {
            get => _enemyConfigId;
            private set => _enemyConfigId = value;
        }

        /// <summary>
        /// 等级。
        /// </summary>
        public int Level
        {
            get => _level;
            private set => _level = value;
        }

        /// <summary>
        /// 难度倍率。
        /// </summary>
        public float DifficultyMultiplier
        {
            get => _difficultyMultiplier;
            private set => _difficultyMultiplier = value;
        }

        /// <summary>
        /// 设置敌人配置。
        /// </summary>
        /// <param name="configId">敌人配置ID</param>
        /// <param name="level">等级</param>
        /// <param name="difficultyMultiplier">难度倍率</param>
        public void SetConfig(int configId, int level, float difficultyMultiplier)
        {
            _enemyConfigId = configId;
            _level = level;
            _difficultyMultiplier = difficultyMultiplier;
        }

        /// <summary>
        /// 获取敌人配置。
        /// </summary>
        /// <returns>敌人配置ID</returns>
        public int GetConfig()
        {
            return _enemyConfigId;
        }

        /// <summary>
        /// 根据配置和难度计算最终属性。
        /// </summary>
        /// <param name="baseHp">基础生命值</param>
        /// <param name="baseAttack">基础攻击力</param>
        /// <param name="baseDefense">基础防御力</param>
        /// <param name="baseMoveSpeed">基础移动速度</param>
        /// <returns>包含最终属性的结构体</returns>
        public (float finalHp, float finalAttack, float finalDefense, float finalMoveSpeed) GetFinalStats(
            float baseHp, float baseAttack, float baseDefense, float baseMoveSpeed)
        {
            // 等级影响系数，每级增加5%
            float levelMultiplier = 1f + (_level - 1) * 0.05f;
            
            // 计算最终属性
            float finalHp = baseHp * levelMultiplier * _difficultyMultiplier;
            float finalAttack = baseAttack * levelMultiplier * _difficultyMultiplier;
            float finalDefense = baseDefense * levelMultiplier * _difficultyMultiplier;
            float finalMoveSpeed = baseMoveSpeed * (1f + (_level - 1) * 0.02f); // 移动速度每级增加2%

            return (finalHp, finalAttack, finalDefense, finalMoveSpeed);
        }

        /// <summary>
        /// 清理组件数据，用于内存池回收。
        /// </summary>
        public override void Clear()
        {
            base.Clear();
            
            _enemyConfigId = 0;
            _level = 1;
            _difficultyMultiplier = 1.0f;
        }
    }
}