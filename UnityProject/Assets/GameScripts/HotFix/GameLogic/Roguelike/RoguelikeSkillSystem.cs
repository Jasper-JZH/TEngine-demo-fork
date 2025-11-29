using System.Collections.Generic;
using TEngine;

namespace GameLogic.Roguelike
{
    /// <summary>
    /// Roguelike 技能系统（阶段二骨架版）。
    /// 负责管理技能列表、效果叠加和数值计算。
    /// 阶段三将实现完整的技能效果和叠加逻辑。
    /// </summary>
    public class RoguelikeSkillSystem
    {
        private RoguelikeRuntimeData _runtimeData;
        private bool _isInitialized;

        // 技能效果缓存（阶段三实现）
        private Dictionary<int, SkillEffectData> _skillEffects = new Dictionary<int, SkillEffectData>();

        /// <summary>
        /// 初始化技能系统。
        /// </summary>
        /// <param name="runtimeData">运行时数据</param>
        public void Initialize(RoguelikeRuntimeData runtimeData)
        {
            _runtimeData = runtimeData;
            _isInitialized = true;
            _skillEffects.Clear();

            Log.Info("[RoguelikeSkillSystem] 初始化完成");
        }

        /// <summary>
        /// 添加技能。
        /// </summary>
        /// <param name="skillId">技能 ID</param>
        public void AddSkill(int skillId)
        {
            if (!_isInitialized || _runtimeData == null) return;

            if (!_runtimeData.AcquiredSkillIds.Contains(skillId))
            {
                _runtimeData.AcquiredSkillIds.Add(skillId);
                
                // TODO: 阶段三实现
                // 1. 从配置表读取技能效果
                // 2. 应用技能效果到 _skillEffects
                // 3. 重新计算玩家属性

                Log.Info($"[RoguelikeSkillSystem] 添加技能: {skillId}");

                // 派发技能列表变化事件
                GameEvent.Send(RoguelikeEventDefined.OnRoguelikeSkillListChanged);
            }
            else
            {
                // 已有技能，升级
                UpgradeSkill(skillId);
            }
        }

        /// <summary>
        /// 升级技能。
        /// </summary>
        /// <param name="skillId">技能 ID</param>
        public void UpgradeSkill(int skillId)
        {
            if (!_isInitialized || _runtimeData == null) return;

            // TODO: 阶段三实现
            // 1. 检查技能是否已达到最大等级
            // 2. 提升技能等级
            // 3. 更新技能效果
            // 4. 重新计算玩家属性

            Log.Info($"[RoguelikeSkillSystem] 升级技能: {skillId}（阶段三实现）");

            // 派发技能列表变化事件
            GameEvent.Send(RoguelikeEventDefined.OnRoguelikeSkillListChanged);
        }

        /// <summary>
        /// 获取最终玩家属性（应用所有技能效果后）。
        /// </summary>
        /// <returns>最终属性数据</returns>
        public PlayerFinalStats GetFinalPlayerStats()
        {
            if (!_isInitialized || _runtimeData == null)
            {
                return new PlayerFinalStats();
            }

            // 阶段二：直接返回运行时数据中的基础值
            // 阶段三：将遍历所有技能效果并计算叠加后的最终值
            return new PlayerFinalStats
            {
                AttackDamage = _runtimeData.BaseAttackDamage,
                AttackInterval = _runtimeData.AttackInterval,
                AttackRange = _runtimeData.AttackRange,
                ProjectileSpeed = _runtimeData.ProjectileSpeed,
                MoveSpeed = _runtimeData.PlayerMoveSpeed,
                MaxHp = _runtimeData.PlayerMaxHp,
                
                // 阶段三扩展属性
                ProjectileCount = 1,
                ProjectilePierceCount = 0,
                CriticalChance = 0f,
                CriticalDamageMultiplier = 1.5f,
                AreaDamageRadius = 0f,
                LifeSteal = 0f
            };
        }

        /// <summary>
        /// 获取已获得的技能列表。
        /// </summary>
        /// <returns>技能 ID 列表</returns>
        public IReadOnlyList<int> GetAcquiredSkills()
        {
            if (_runtimeData == null) return new List<int>();
            return _runtimeData.AcquiredSkillIds;
        }

        /// <summary>
        /// 每帧更新（用于持续效果）。
        /// </summary>
        /// <param name="deltaTime">帧时间</param>
        public void OnTick(float deltaTime)
        {
            if (!_isInitialized || _runtimeData == null) return;
            if (_runtimeData.IsStageFinished) return;

            // TODO: 阶段三实现
            // 处理持续效果，如：
            // - 光环伤害
            // - 持续回血
            // - 周期性技能触发
        }

        /// <summary>
        /// 重置技能系统（新局开始）。
        /// </summary>
        public void Reset()
        {
            _skillEffects.Clear();
            if (_runtimeData != null)
            {
                _runtimeData.AcquiredSkillIds.Clear();
            }

            Log.Info("[RoguelikeSkillSystem] 重置完成");
        }

        /// <summary>
        /// 清理资源。
        /// </summary>
        public void Cleanup()
        {
            _skillEffects.Clear();
            _runtimeData = null;
            _isInitialized = false;
        }
    }

    /// <summary>
    /// 玩家最终属性（应用所有技能效果后）。
    /// </summary>
    public class PlayerFinalStats
    {
        // 基础战斗属性
        public int AttackDamage { get; set; }
        public float AttackInterval { get; set; }
        public float AttackRange { get; set; }
        public float ProjectileSpeed { get; set; }
        public float MoveSpeed { get; set; }
        public int MaxHp { get; set; }

        // 扩展属性（阶段三）
        public int ProjectileCount { get; set; }
        public int ProjectilePierceCount { get; set; }
        public float CriticalChance { get; set; }
        public float CriticalDamageMultiplier { get; set; }
        public float AreaDamageRadius { get; set; }
        public float LifeSteal { get; set; }
    }

    /// <summary>
    /// 技能效果数据（阶段三实现）。
    /// </summary>
    public class SkillEffectData
    {
        public int SkillId { get; set; }
        public int Level { get; set; }
        
        // 属性加成
        public int AttackDamageBonus { get; set; }
        public float AttackIntervalReduction { get; set; }
        public float AttackRangeBonus { get; set; }
        public float MoveSpeedBonus { get; set; }
        public int MaxHpBonus { get; set; }
        public int ProjectileCountBonus { get; set; }
        public float CriticalChanceBonus { get; set; }
        public float AreaDamageRadiusBonus { get; set; }
    }
}