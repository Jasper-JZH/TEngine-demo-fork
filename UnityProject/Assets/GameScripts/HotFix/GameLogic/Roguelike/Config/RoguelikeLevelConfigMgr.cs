using GameLogic;

namespace GameLogic.Roguelike.Config
{
    /// <summary>
    /// Roguelike 关卡配置管理器。
    /// 遵循项目规范，封装对 Luban 生成的 TbRoguelikeLevel 的访问。
    /// </summary>
    public class RoguelikeLevelConfigMgr : Singleton<RoguelikeLevelConfigMgr>
    {
        // TODO: 【待补充 Luban 配置表 TbRoguelikeLevel】
        // 当 Luban 配置表生成后，取消下方注释并实现真实访问逻辑。
        // private TbRoguelikeLevel TbRoguelikeLevel => ConfigLoader.Instance.Tables.TbRoguelikeLevel;

        /// <summary>
        /// 获取指定关卡配置。
        /// </summary>
        /// <param name="levelId">关卡 ID</param>
        /// <returns>关卡配置（MVP 阶段返回默认配置）</returns>
        public RoguelikeLevelConfigData GetLevelConfig(int levelId)
        {
            // TODO: 【待补充 Luban 配置表 TbRoguelikeLevel】
            // return TbRoguelikeLevel.Get(levelId);

            // MVP 阶段返回硬编码默认配置
            return GetDefaultLevel();
        }

        /// <summary>
        /// 获取默认关卡配置（用于 Demo 测试）。
        /// </summary>
        /// <returns>默认关卡配置</returns>
        public RoguelikeLevelConfigData GetDefaultLevel()
        {
            return new RoguelikeLevelConfigData
            {
                LevelId = 1,
                LevelName = "测试关卡",
                TotalDuration = 180f, // 3 分钟
                InitialSpawnInterval = 2f,
                MinSpawnInterval = 0.5f,
                SpawnIntervalDecreaseRate = 0.1f,
                InitialEnemyHpMultiplier = 1f,
                EnemyHpIncreaseRate = 0.05f,
                SpawnRadius = 15f,
                MaxEnemiesOnScreen = 50
            };
        }
    }

    /// <summary>
    /// Roguelike 关卡配置数据结构（MVP 简化版）。
    /// 后续由 Luban 生成的配置类替代。
    /// </summary>
    public class RoguelikeLevelConfigData
    {
        /// <summary>
        /// 关卡 ID。
        /// </summary>
        public int LevelId { get; set; }

        /// <summary>
        /// 关卡名称。
        /// </summary>
        public string LevelName { get; set; }

        /// <summary>
        /// 关卡总时长（秒）。
        /// </summary>
        public float TotalDuration { get; set; }

        /// <summary>
        /// 初始刷怪间隔（秒）。
        /// </summary>
        public float InitialSpawnInterval { get; set; }

        /// <summary>
        /// 最小刷怪间隔（秒）。
        /// </summary>
        public float MinSpawnInterval { get; set; }

        /// <summary>
        /// 刷怪间隔递减速率（每秒减少的秒数）。
        /// </summary>
        public float SpawnIntervalDecreaseRate { get; set; }

        /// <summary>
        /// 初始敌人血量倍率。
        /// </summary>
        public float InitialEnemyHpMultiplier { get; set; }

        /// <summary>
        /// 敌人血量增长速率（每秒增加的倍率）。
        /// </summary>
        public float EnemyHpIncreaseRate { get; set; }

        /// <summary>
        /// 刷怪半径（围绕玩家）。
        /// </summary>
        public float SpawnRadius { get; set; }

        /// <summary>
        /// 屏幕上最大敌人数量。
        /// </summary>
        public int MaxEnemiesOnScreen { get; set; }
    }
}