using System.Collections.Generic;
using GameLogic;

namespace GameLogic.Roguelike.Config
{
    /// <summary>
    /// Roguelike 敌人配置管理器。
    /// 遵循项目规范，封装对 Luban 生成的 TbRoguelikeEnemy 的访问。
    /// </summary>
    public class RoguelikeEnemyConfigMgr : Singleton<RoguelikeEnemyConfigMgr>
    {
        // TODO: 【待补充 Luban 配置表 TbRoguelikeEnemy】
        // 当 Luban 配置表生成后，取消下方注释并实现真实访问逻辑。
        // private TbRoguelikeEnemy TbRoguelikeEnemy => ConfigLoader.Instance.Tables.TbRoguelikeEnemy;

        private Dictionary<int, RoguelikeEnemyConfigData> _defaultEnemies;

        /// <summary>
        /// 初始化默认敌人配置（MVP 阶段使用）。
        /// </summary>
        private void EnsureDefaultEnemies()
        {
            if (_defaultEnemies != null) return;

            _defaultEnemies = new Dictionary<int, RoguelikeEnemyConfigData>
            {
                {
                    1, new RoguelikeEnemyConfigData
                    {
                        EnemyId = 1,
                        EnemyName = "小怪",
                        EnemyType = EnemyType.Normal,
                        BaseHp = 30,
                        BaseDamage = 5,
                        MoveSpeed = 3f,
                        ExpReward = 10,
                        DropChance = 0.3f,
                        PrefabPath = "Actor/Enemy_Normal" // TODO: 【待补充敌人 Prefab 路径】
                    }
                },
                {
                    2, new RoguelikeEnemyConfigData
                    {
                        EnemyId = 2,
                        EnemyName = "精英怪",
                        EnemyType = EnemyType.Elite,
                        BaseHp = 100,
                        BaseDamage = 15,
                        MoveSpeed = 2f,
                        ExpReward = 50,
                        DropChance = 0.6f,
                        PrefabPath = "Actor/Enemy_Elite" // TODO: 【待补充敌人 Prefab 路径】
                    }
                },
                {
                    3, new RoguelikeEnemyConfigData
                    {
                        EnemyId = 3,
                        EnemyName = "Boss",
                        EnemyType = EnemyType.Boss,
                        BaseHp = 500,
                        BaseDamage = 30,
                        MoveSpeed = 1.5f,
                        ExpReward = 200,
                        DropChance = 1.0f,
                        PrefabPath = "Actor/Enemy_Boss" // TODO: 【待补充敌人 Prefab 路径】
                    }
                }
            };
        }

        /// <summary>
        /// 获取指定敌人配置。
        /// </summary>
        /// <param name="enemyId">敌人 ID</param>
        /// <returns>敌人配置</returns>
        public RoguelikeEnemyConfigData GetEnemyConfig(int enemyId)
        {
            // TODO: 【待补充 Luban 配置表 TbRoguelikeEnemy】
            // return TbRoguelikeEnemy.Get(enemyId);

            EnsureDefaultEnemies();
            return _defaultEnemies.TryGetValue(enemyId, out var config) ? config : GetDefaultEnemy();
        }

        /// <summary>
        /// 获取默认敌人配置（用于 Demo 测试）。
        /// </summary>
        /// <returns>默认敌人配置</returns>
        public RoguelikeEnemyConfigData GetDefaultEnemy()
        {
            EnsureDefaultEnemies();
            return _defaultEnemies[1];
        }

        /// <summary>
        /// 获取所有敌人配置。
        /// </summary>
        /// <returns>敌人配置列表</returns>
        public IEnumerable<RoguelikeEnemyConfigData> GetAllEnemies()
        {
            EnsureDefaultEnemies();
            return _defaultEnemies.Values;
        }
    }

    /// <summary>
    /// 敌人类型枚举。
    /// </summary>
    public enum EnemyType
    {
        Normal = 0,
        Elite = 1,
        Boss = 2
    }

    /// <summary>
    /// Roguelike 敌人配置数据结构（MVP 简化版）。
    /// 后续由 Luban 生成的配置类替代。
    /// </summary>
    public class RoguelikeEnemyConfigData
    {
        /// <summary>
        /// 敌人 ID。
        /// </summary>
        public int EnemyId { get; set; }

        /// <summary>
        /// 敌人名称。
        /// </summary>
        public string EnemyName { get; set; }

        /// <summary>
        /// 敌人类型。
        /// </summary>
        public EnemyType EnemyType { get; set; }

        /// <summary>
        /// 基础血量。
        /// </summary>
        public int BaseHp { get; set; }

        /// <summary>
        /// 基础伤害。
        /// </summary>
        public int BaseDamage { get; set; }

        /// <summary>
        /// 移动速度。
        /// </summary>
        public float MoveSpeed { get; set; }

        /// <summary>
        /// 击杀经验奖励。
        /// </summary>
        public int ExpReward { get; set; }

        /// <summary>
        /// 拾取物掉落概率（0-1）。
        /// </summary>
        public float DropChance { get; set; } = 0.5f;

        /// <summary>
        /// Prefab 资源路径。
        /// </summary>
        public string PrefabPath { get; set; }
    }
}