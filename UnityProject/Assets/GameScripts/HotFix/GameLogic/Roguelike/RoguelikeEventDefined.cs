using TEngine;

namespace GameLogic.Roguelike
{
    /// <summary>
    /// Roguelike 肉鸽玩法相关事件定义。
    /// </summary>
    public static class RoguelikeEventDefined
    {
        // 关卡与波次事件
        public static readonly int OnRoguelikeStageStart =
            RuntimeId.ToRuntimeId("Roguelike.StageStart");

        public static readonly int OnRoguelikeWaveStart =
            RuntimeId.ToRuntimeId("Roguelike.WaveStart");

        public static readonly int OnRoguelikeWaveEnd =
            RuntimeId.ToRuntimeId("Roguelike.WaveEnd");

        public static readonly int OnRoguelikeStageFinished =
            RuntimeId.ToRuntimeId("Roguelike.StageFinished");

        // 玩家状态 / 战斗相关
        public static readonly int OnRoguelikePlayerHpChanged =
            RuntimeId.ToRuntimeId("Roguelike.PlayerHpChanged");

        public static readonly int OnRoguelikePlayerDead =
            RuntimeId.ToRuntimeId("Roguelike.PlayerDead");

        public static readonly int OnRoguelikeKillCountChanged =
            RuntimeId.ToRuntimeId("Roguelike.KillCountChanged");

        // 升级与技能相关（阶段二仅搭骨架）
        public static readonly int OnRoguelikePlayerExpChanged =
            RuntimeId.ToRuntimeId("Roguelike.PlayerExpChanged");

        public static readonly int OnRoguelikePlayerLevelUp =
            RuntimeId.ToRuntimeId("Roguelike.PlayerLevelUp");

        public static readonly int OnRoguelikeUpgradeOptionsGenerated =
            RuntimeId.ToRuntimeId("Roguelike.UpgradeOptionsGenerated");

        public static readonly int OnRoguelikeUpgradeSelected =
            RuntimeId.ToRuntimeId("Roguelike.UpgradeSelected");

        public static readonly int OnRoguelikeSkillListChanged =
            RuntimeId.ToRuntimeId("Roguelike.SkillListChanged");

        // UI 控制类事件
        public static readonly int OnRoguelikeRestartRequested =
            RuntimeId.ToRuntimeId("Roguelike.RestartRequested");

        public static readonly int OnRoguelikeBackToMenuRequested =
            RuntimeId.ToRuntimeId("Roguelike.BackToMenuRequested");
    }
}