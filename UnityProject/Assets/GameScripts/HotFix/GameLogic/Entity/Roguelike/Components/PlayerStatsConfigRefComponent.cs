using UnityEngine;
using TEngine;

namespace GameLogic.Entity.Roguelike.Components
{
    /// <summary>
    /// 玩家属性配置引用组件。
    /// 引用玩家属性配置，提供属性计算方法。
    /// </summary>
    public class PlayerStatsConfigRefComponent : ComponentBase, IMemory
    {
        private int _playerStatsConfigId;
        private float _baseAttack;
        private float _baseDefense;
        private float _baseMoveSpeed;
        private float _growthRate;
        private int _currentLevel;

        /// <summary>
        /// 玩家属性配置ID。
        /// </summary>
        public int PlayerStatsConfigId
        {
            get => _playerStatsConfigId;
            private set => _playerStatsConfigId = value;
        }

        /// <summary>
        /// 基础攻击力。
        /// </summary>
        public float BaseAttack
        {
            get => _baseAttack;
            private set => _baseAttack = Mathf.Max(0f, value);
        }

        /// <summary>
        /// 基础防御力。
        /// </summary>
        public float BaseDefense
        {
            get => _baseDefense;
            private set => _baseDefense = Mathf.Max(0f, value);
        }

        /// <summary>
        /// 基础移动速度。
        /// </summary>
        public float BaseMoveSpeed
        {
            get => _baseMoveSpeed;
            private set => _baseMoveSpeed = Mathf.Max(0f, value);
        }

        /// <summary>
        /// 成长率。
        /// </summary>
        public float GrowthRate
        {
            get => _growthRate;
            private set => _growthRate = Mathf.Max(0f, value);
        }

        /// <summary>
        /// 当前等级。
        /// </summary>
        public int CurrentLevel
        {
            get => _currentLevel;
            private set => _currentLevel = Mathf.Max(1, value);
        }

        /// <summary>
        /// 设置玩家属性配置。
        /// </summary>
        /// <param name="configId">玩家属性配置ID</param>
        /// <param name="baseAttack">基础攻击力</param>
        /// <param name="baseDefense">基础防御力</param>
        /// <param name="baseMoveSpeed">基础移动速度</param>
        /// <param name="growthRate">成长率</param>
        public void SetConfig(int configId, float baseAttack, float baseDefense, float baseMoveSpeed, float growthRate)
        {
            _playerStatsConfigId = configId;
            _baseAttack = Mathf.Max(0f, baseAttack);
            _baseDefense = Mathf.Max(0f, baseDefense);
            _baseMoveSpeed = Mathf.Max(0f, baseMoveSpeed);
            _growthRate = Mathf.Max(0f, growthRate);
        }

        /// <summary>
        /// 获取玩家属性配置。
        /// </summary>
        /// <returns>玩家属性配置ID</returns>
        public int GetConfig()
        {
            return _playerStatsConfigId;
        }

        /// <summary>
        /// 设置当前等级。
        /// </summary>
        /// <param name="level">等级</param>
        public void SetCurrentLevel(int level)
        {
            _currentLevel = Mathf.Max(1, level);
        }

        /// <summary>
        /// 获取当前等级。
        /// </summary>
        /// <returns>当前等级</returns>
        public int GetCurrentLevel()
        {
            return _currentLevel;
        }

        /// <summary>
        /// 根据等级计算属性。
        /// </summary>
        /// <param name="level">等级</param>
        /// <returns>包含计算后属性的结构体</returns>
        public (float attack, float defense, float moveSpeed) GetStatsByLevel(int level)
        {
            int targetLevel = Mathf.Max(1, level);
            
            // 计算等级系数：基础值 + (等级-1) * 成长率
            float levelMultiplier = 1f + (targetLevel - 1) * _growthRate;
            
            // 计算最终属性
            float attack = _baseAttack * levelMultiplier;
            float defense = _baseDefense * levelMultiplier;
            float moveSpeed = _baseMoveSpeed * (1f + (targetLevel - 1) * _growthRate * 0.5f); // 移动速度成长率减半

            return (attack, defense, moveSpeed);
        }

        /// <summary>
        /// 获取当前等级的属性。
        /// </summary>
        /// <returns>包含当前等级属性的结构体</returns>
        public (float attack, float defense, float moveSpeed) GetCurrentStats()
        {
            return GetStatsByLevel(_currentLevel);
        }

        /// <summary>
        /// 获取指定等级的攻击力。
        /// </summary>
        /// <param name="level">等级</param>
        /// <returns>攻击力</returns>
        public float GetAttackByLevel(int level)
        {
            int targetLevel = Mathf.Max(1, level);
            float levelMultiplier = 1f + (targetLevel - 1) * _growthRate;
            return _baseAttack * levelMultiplier;
        }

        /// <summary>
        /// 获取指定等级的防御力。
        /// </summary>
        /// <param name="level">等级</param>
        /// <returns>防御力</returns>
        public float GetDefenseByLevel(int level)
        {
            int targetLevel = Mathf.Max(1, level);
            float levelMultiplier = 1f + (targetLevel - 1) * _growthRate;
            return _baseDefense * levelMultiplier;
        }

        /// <summary>
        /// 获取指定等级的移动速度。
        /// </summary>
        /// <param name="level">等级</param>
        /// <returns>移动速度</returns>
        public float GetMoveSpeedByLevel(int level)
        {
            int targetLevel = Mathf.Max(1, level);
            float speedMultiplier = 1f + (targetLevel - 1) * _growthRate * 0.5f; // 移动速度成长率减半
            return _baseMoveSpeed * speedMultiplier;
        }

        /// <summary>
        /// 计算属性提升百分比（相对于1级）。
        /// </summary>
        /// <param name="level">等级</param>
        /// <returns>属性提升百分比</returns>
        public float GetStatIncreasePercentage(int level)
        {
            int targetLevel = Mathf.Max(1, level);
            return (targetLevel - 1) * _growthRate * 100f;
        }

        /// <summary>
        /// 初始化玩家属性组件。
        /// </summary>
        /// <param name="configId">玩家属性配置ID</param>
        /// <param name="baseAttack">基础攻击力</param>
        /// <param name="baseDefense">基础防御力</param>
        /// <param name="baseMoveSpeed">基础移动速度</param>
        /// <param name="growthRate">成长率</param>
        /// <param name="currentLevel">当前等级</param>
        public void Initialize(int configId, float baseAttack, float baseDefense, float baseMoveSpeed, float growthRate, int currentLevel = 1)
        {
            _playerStatsConfigId = configId;
            _baseAttack = Mathf.Max(0f, baseAttack);
            _baseDefense = Mathf.Max(0f, baseDefense);
            _baseMoveSpeed = Mathf.Max(0f, baseMoveSpeed);
            _growthRate = Mathf.Max(0f, growthRate);
            _currentLevel = Mathf.Max(1, currentLevel);
        }

        /// <summary>
        /// 清理组件数据，用于内存池回收。
        /// </summary>
        public override void Clear()
        {
            base.Clear();
            
            _playerStatsConfigId = 0;
            _baseAttack = 10f;
            _baseDefense = 5f;
            _baseMoveSpeed = 5f;
            _growthRate = 0.1f;
            _currentLevel = 1;
        }
    }
}