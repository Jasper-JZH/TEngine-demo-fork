using System.Collections.Generic;
using UnityEngine;

namespace GameLogic.Roguelike
{
    /// <summary>
    /// Roguelike 单局运行时数据聚合类。
    /// 用于存储当前局的所有运行时状态，便于系统间共享与结算统计。
    /// </summary>
    public class RoguelikeRuntimeData
    {
        #region 关卡与时间

        /// <summary>
        /// 当前关卡 ID。
        /// </summary>
        public int LevelId { get; set; }

        /// <summary>
        /// 关卡已进行时间（秒）。
        /// </summary>
        public float ElapsedTime { get; set; }

        /// <summary>
        /// 当前波次索引（从 0 开始）。
        /// </summary>
        public int CurrentWaveIndex { get; set; }

        /// <summary>
        /// 关卡是否已结束。
        /// </summary>
        public bool IsStageFinished { get; set; }

        /// <summary>
        /// 是否胜利（仅在 IsStageFinished 为 true 时有效）。
        /// </summary>
        public bool IsWin { get; set; }

        #endregion

        #region 玩家状态

        /// <summary>
        /// 玩家当前血量。
        /// </summary>
        public int PlayerHp { get; set; }

        /// <summary>
        /// 玩家最大血量。
        /// </summary>
        public int PlayerMaxHp { get; set; }

        /// <summary>
        /// 玩家当前等级。
        /// </summary>
        public int PlayerLevel { get; set; }

        /// <summary>
        /// 玩家当前经验值。
        /// </summary>
        public int PlayerExp { get; set; }

        /// <summary>
        /// 玩家升级所需经验值。
        /// </summary>
        public int PlayerExpToNextLevel { get; set; }

        /// <summary>
        /// 玩家移动速度。
        /// </summary>
        public float PlayerMoveSpeed { get; set; }

        /// <summary>
        /// 玩家位置（由 PlayerController 更新）。
        /// </summary>
        public Vector3 PlayerPosition { get; set; }

        /// <summary>
        /// 玩家 Transform 引用。
        /// </summary>
        public Transform PlayerTransform { get; set; }

        /// <summary>
        /// 玩家实体 ID（Entity 模块集成）。
        /// </summary>
        public int PlayerEntityId { get; set; }

        #endregion

        #region 战斗统计

        /// <summary>
        /// 本局击杀数。
        /// </summary>
        public int KillCount { get; set; }

        /// <summary>
        /// 本局造成的总伤害。
        /// </summary>
        public long TotalDamageDealt { get; set; }

        /// <summary>
        /// 本局受到的总伤害。
        /// </summary>
        public long TotalDamageTaken { get; set; }

        #endregion

        #region 攻击参数（MVP 简化版，后续由 SkillSystem 提供）

        /// <summary>
        /// 基础攻击力。
        /// </summary>
        public int BaseAttackDamage { get; set; } = 10;

        /// <summary>
        /// 攻击间隔（秒）。
        /// </summary>
        public float AttackInterval { get; set; } = 0.5f;

        /// <summary>
        /// 攻击范围（检测最近敌人的半径）。
        /// </summary>
        public float AttackRange { get; set; } = 10f;

        /// <summary>
        /// 子弹飞行速度。
        /// </summary>
        public float ProjectileSpeed { get; set; } = 15f;

        #endregion

        #region 敌人管理

        /// <summary>
        /// 当前场上存活的敌人列表（由 EnemySpawner 维护）。
        /// </summary>
        public List<RoguelikeEnemyInstance> AliveEnemies { get; private set; } = new List<RoguelikeEnemyInstance>();

        #endregion

        #region 技能/升级（阶段二骨架，阶段三实现）

        /// <summary>
        /// 当前已获得的技能 ID 列表。
        /// </summary>
        public List<int> AcquiredSkillIds { get; private set; } = new List<int>();

        #endregion

        /// <summary>
        /// 重置所有运行时数据（用于新局开始）。
        /// </summary>
        public void Reset()
        {
            LevelId = 0;
            ElapsedTime = 0f;
            CurrentWaveIndex = 0;
            IsStageFinished = false;
            IsWin = false;

            PlayerHp = 100;
            PlayerMaxHp = 100;
            PlayerLevel = 1;
            PlayerExp = 0;
            PlayerExpToNextLevel = 100;
            PlayerMoveSpeed = 5f;
            PlayerPosition = Vector3.zero;
            PlayerTransform = null;
            PlayerEntityId = 0;

            KillCount = 0;
            TotalDamageDealt = 0;
            TotalDamageTaken = 0;

            BaseAttackDamage = 10;
            AttackInterval = 0.5f;
            AttackRange = 10f;
            ProjectileSpeed = 15f;

            AliveEnemies.Clear();
            AcquiredSkillIds.Clear();
        }
    }

    /// <summary>
    /// 敌人实例数据（简化版，用于 MVP）。
    /// </summary>
    public class RoguelikeEnemyInstance
    {
        public int EnemyId { get; set; }
        public int CurrentHp { get; set; }
        public int MaxHp { get; set; }
        public float MoveSpeed { get; set; }
        public Vector3 Position { get; set; }
        public GameObject GameObject { get; set; }
        public int EntityId { get; set; } // Entity模块集成
        public bool IsDead => CurrentHp <= 0;
    }
}