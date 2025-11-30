using TEngine;

namespace GameLogic.Roguelike
{
    /// <summary>
    /// Roguelike 肉鸽玩法相关事件定义。
    /// </summary>
    public static class RoguelikeEventDefined
    {
        // 关卡与波次事件
        public static readonly int OnRoguelikeStageStart = RuntimeId.ToRuntimeId("Roguelike.StageStart");
        public static readonly int OnRoguelikeWaveStart = RuntimeId.ToRuntimeId("Roguelike.WaveStart");
        public static readonly int OnRoguelikeWaveEnd = RuntimeId.ToRuntimeId("Roguelike.WaveEnd");
        public static readonly int OnRoguelikeStageFinished = RuntimeId.ToRuntimeId("Roguelike.StageFinished");

        // 玩家状态 / 战斗相关
        public static readonly int OnRoguelikePlayerHpChanged = RuntimeId.ToRuntimeId("Roguelike.PlayerHpChanged");
        public static readonly int OnRoguelikePlayerDead = RuntimeId.ToRuntimeId("Roguelike.PlayerDead");
        public static readonly int OnRoguelikeKillCountChanged = RuntimeId.ToRuntimeId("Roguelike.KillCountChanged");
        public static readonly int OnRoguelikePlayerHpChange = RuntimeId.ToRuntimeId("Roguelike.Player.HpChange");
        public static readonly int OnRoguelikeExpChange = RuntimeId.ToRuntimeId("Roguelike.Exp.Change");
        public static readonly int OnRoguelikeLevelUp = RuntimeId.ToRuntimeId("Roguelike.LevelUp");

        // 升级与技能相关（阶段二仅搭骨架）
        public static readonly int OnRoguelikePlayerExpChanged = RuntimeId.ToRuntimeId("Roguelike.PlayerExpChanged");
        public static readonly int OnRoguelikePlayerLevelUp = RuntimeId.ToRuntimeId("Roguelike.PlayerLevelUp");
        public static readonly int OnRoguelikeUpgradeOptionsGenerated = RuntimeId.ToRuntimeId("Roguelike.UpgradeOptionsGenerated");
        public static readonly int OnRoguelikeUpgradeSelected = RuntimeId.ToRuntimeId("Roguelike.UpgradeSelected");
        public static readonly int OnRoguelikeSkillListChanged = RuntimeId.ToRuntimeId("Roguelike.SkillListChanged");

        // UI 控制类事件
        public static readonly int OnRoguelikeRestartRequested = RuntimeId.ToRuntimeId("Roguelike.RestartRequested");
        public static readonly int OnRoguelikeBackToMenuRequested = RuntimeId.ToRuntimeId("Roguelike.BackToMenuRequested");

        // 敌人事件
        public static readonly int OnRoguelikeEnemySpawn = RuntimeId.ToRuntimeId("Roguelike.Enemy.Spawn");
        public static readonly int OnRoguelikeEnemyDead = RuntimeId.ToRuntimeId("Roguelike.Enemy.Dead");

        // 升级选择事件
        public static readonly int OnRoguelikeUpgradeShow = RuntimeId.ToRuntimeId("Roguelike.Upgrade.Show");
        public static readonly int OnRoguelikeUpgradeSelect = RuntimeId.ToRuntimeId("Roguelike.Upgrade.Select");

        // 投射物事件
        public static readonly int OnRoguelikeProjectileCreated = RuntimeId.ToRuntimeId("Roguelike.Projectile.Created");
        public static readonly int OnRoguelikeProjectileHit = RuntimeId.ToRuntimeId("Roguelike.Projectile.Hit");
        public static readonly int OnRoguelikeProjectileDestroyed = RuntimeId.ToRuntimeId("Roguelike.Projectile.Destroyed");

        // 伤害事件
        public static readonly int OnRoguelikeDamageDealt = RuntimeId.ToRuntimeId("Roguelike.Damage.Dealt");
        public static readonly int OnRoguelikeDamageTaken = RuntimeId.ToRuntimeId("Roguelike.Damage.Taken");
        public static readonly int OnRoguelikeCriticalHit = RuntimeId.ToRuntimeId("Roguelike.Damage.Critical");
    }
}