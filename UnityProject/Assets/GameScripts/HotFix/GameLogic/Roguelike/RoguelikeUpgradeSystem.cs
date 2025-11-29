using TEngine;
using UnityEngine;

namespace GameLogic.Roguelike
{
    /// <summary>
    /// Roguelike 升级系统（阶段二骨架版）。
    /// 负责管理经验、等级和升级选项生成。
    /// 阶段三将实现完整的随机技能选择和叠加效果。
    /// </summary>
    public class RoguelikeUpgradeSystem
    {
        private RoguelikeRuntimeData _runtimeData;
        private bool _isInitialized;

        /// <summary>
        /// 初始化升级系统。
        /// </summary>
        /// <param name="runtimeData">运行时数据</param>
        public void Initialize(RoguelikeRuntimeData runtimeData)
        {
            _runtimeData = runtimeData;
            _isInitialized = true;

            // 监听经验变化事件
            GameEvent.AddEventListener<int>(RoguelikeEventDefined.OnRoguelikePlayerExpChanged, OnExpChanged);

            Log.Info("[RoguelikeUpgradeSystem] 初始化完成");
        }

        /// <summary>
        /// 经验变化回调。
        /// </summary>
        /// <param name="expGain">获得的经验值</param>
        private void OnExpChanged(int expGain)
        {
            if (!_isInitialized || _runtimeData == null) return;

            AddExp(expGain);
        }

        /// <summary>
        /// 增加经验值。
        /// </summary>
        /// <param name="value">经验值</param>
        public void AddExp(int value)
        {
            if (!_isInitialized || _runtimeData == null) return;

            _runtimeData.PlayerExp += value;

            Log.Debug($"[RoguelikeUpgradeSystem] 获得经验: {value}, 当前经验: {_runtimeData.PlayerExp}/{_runtimeData.PlayerExpToNextLevel}");

            // 检查是否升级
            while (_runtimeData.PlayerExp >= _runtimeData.PlayerExpToNextLevel)
            {
                LevelUp();
            }
        }

        /// <summary>
        /// 玩家升级。
        /// </summary>
        private void LevelUp()
        {
            // 扣除升级所需经验
            _runtimeData.PlayerExp -= _runtimeData.PlayerExpToNextLevel;
            _runtimeData.PlayerLevel++;

            // 计算下一级所需经验（简单递增公式）
            _runtimeData.PlayerExpToNextLevel = CalculateExpToNextLevel(_runtimeData.PlayerLevel);

            Log.Info($"[RoguelikeUpgradeSystem] 升级! 当前等级: {_runtimeData.PlayerLevel}");

            // 派发升级事件
            // TODO: 【待补充 RoguelikeBattleUI 监听事件】
            // HUD 将通过监听 OnRoguelikePlayerLevelUp 事件来刷新等级显示
            GameEvent.Send(RoguelikeEventDefined.OnRoguelikePlayerLevelUp, _runtimeData.PlayerLevel);

            // 生成升级选项
            GenerateUpgradeOptions();
        }

        /// <summary>
        /// 计算升级所需经验。
        /// </summary>
        /// <param name="currentLevel">当前等级</param>
        /// <returns>升级所需经验</returns>
        private int CalculateExpToNextLevel(int currentLevel)
        {
            // 简单公式：基础经验 + 等级 * 增量
            return 100 + (currentLevel - 1) * 50;
        }

        /// <summary>
        /// 生成升级选项（阶段二骨架）。
        /// </summary>
        public void GenerateUpgradeOptions()
        {
            // TODO: 阶段三实现
            // 1. 从配置表读取可用技能/武器列表
            // 2. 根据当前 Build（已选技能）过滤和加权
            // 3. 随机选择 3 个选项
            // 4. 派发 OnRoguelikeUpgradeOptionsGenerated 事件
            // 5. 打开 RoguelikeUpgradeSelectUI

            Log.Info("[RoguelikeUpgradeSystem] 生成升级选项（阶段二骨架，暂不实现 UI）");

            // 阶段二：直接给予一个简单的属性提升
            ApplySimpleUpgrade();
        }

        /// <summary>
        /// 应用简单升级（阶段二临时实现）。
        /// </summary>
        private void ApplySimpleUpgrade()
        {
            // 简单提升攻击力和攻速
            _runtimeData.BaseAttackDamage += 2;
            _runtimeData.AttackInterval = Mathf.Max(0.1f, _runtimeData.AttackInterval - 0.02f);

            Log.Info($"[RoguelikeUpgradeSystem] 简单升级: 攻击力 +2 (当前: {_runtimeData.BaseAttackDamage}), 攻击间隔 -0.02s (当前: {_runtimeData.AttackInterval:F2}s)");

            // 派发技能列表变化事件
            GameEvent.Send(RoguelikeEventDefined.OnRoguelikeSkillListChanged);
        }

        /// <summary>
        /// 应用升级选项（阶段三实现）。
        /// </summary>
        /// <param name="optionId">选项 ID</param>
        public void ApplyUpgrade(int optionId)
        {
            // TODO: 阶段三实现
            // 1. 根据 optionId 获取升级配置
            // 2. 调用 RoguelikeSkillSystem 添加/升级技能
            // 3. 派发 OnRoguelikeUpgradeSelected 事件
            // 4. 关闭 RoguelikeUpgradeSelectUI

            Log.Info($"[RoguelikeUpgradeSystem] 应用升级选项: {optionId}（阶段三实现）");
        }

        /// <summary>
        /// 重置升级系统（新局开始）。
        /// </summary>
        public void Reset()
        {
            if (_runtimeData != null)
            {
                _runtimeData.PlayerLevel = 1;
                _runtimeData.PlayerExp = 0;
                _runtimeData.PlayerExpToNextLevel = 100;
                _runtimeData.AcquiredSkillIds.Clear();
            }

            Log.Info("[RoguelikeUpgradeSystem] 重置完成");
        }

        /// <summary>
        /// 清理资源。
        /// </summary>
        public void Cleanup()
        {
            // 移除事件监听
            GameEvent.RemoveEventListener<int>(RoguelikeEventDefined.OnRoguelikePlayerExpChanged, OnExpChanged);

            _runtimeData = null;
            _isInitialized = false;
        }
    }
}