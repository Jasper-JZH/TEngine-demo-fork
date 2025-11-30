using TEngine;
using UnityEngine;
using GameLogic.Roguelike.Config;

namespace GameLogic.Roguelike
{
    /// <summary>
    /// Roguelike 关卡/时间/波次控制系统。
    /// 负责管理单局关卡的时间轴与难度递增。
    /// </summary>
    public class RoguelikeLevelSystem
    {
        private RoguelikeRuntimeData _runtimeData;
        private RoguelikeLevelConfigData _levelConfig;

        private float _currentSpawnInterval;
        private float _currentEnemyHpMultiplier;
        private float _waveTimer;
        private int _waveIndex;

        /// <summary>
        /// 当前刷怪间隔（秒）。
        /// </summary>
        public float CurrentSpawnInterval => _currentSpawnInterval;

        /// <summary>
        /// 当前敌人血量倍率。
        /// </summary>
        public float CurrentEnemyHpMultiplier => _currentEnemyHpMultiplier;

        /// <summary>
        /// 当前等级（基于波次计算）。
        /// </summary>
        public int CurrentLevel => _waveIndex + 1;

        /// <summary>
        /// 初始化关卡系统。
        /// </summary>
        /// <param name="runtimeData">运行时数据</param>
        /// <param name="levelId">关卡 ID</param>
        public void Initialize(RoguelikeRuntimeData runtimeData, int levelId)
        {
            _runtimeData = runtimeData;
            _levelConfig = RoguelikeLevelConfigMgr.Instance.GetLevelConfig(levelId);

            _runtimeData.LevelId = levelId;
            _runtimeData.ElapsedTime = 0f;
            _runtimeData.CurrentWaveIndex = 0;
            _runtimeData.IsStageFinished = false;
            _runtimeData.IsWin = false;

            _currentSpawnInterval = _levelConfig.InitialSpawnInterval;
            _currentEnemyHpMultiplier = _levelConfig.InitialEnemyHpMultiplier;
            _waveTimer = 0f;
            _waveIndex = 0;

            Log.Info($"[RoguelikeLevelSystem] 初始化关卡: {_levelConfig.LevelName}, 总时长: {_levelConfig.TotalDuration}s");
        }

        /// <summary>
        /// 开始关卡。
        /// </summary>
        public void StartLevel()
        {
            // 派发波次开始事件
            GameEvent.Send(RoguelikeEventDefined.OnRoguelikeWaveStart, _waveIndex);
            Log.Info($"[RoguelikeLevelSystem] 波次 {_waveIndex} 开始");
        }

        /// <summary>
        /// 每帧更新。
        /// </summary>
        /// <param name="deltaTime">帧时间</param>
        public void Update(float deltaTime)
        {
            if (_runtimeData.IsStageFinished) return;

            // 更新已进行时间
            _runtimeData.ElapsedTime += deltaTime;

            // 检查关卡是否结束（时间到）
            if (_runtimeData.ElapsedTime >= _levelConfig.TotalDuration)
            {
                FinishStage(true);
                return;
            }

            // 更新难度参数
            UpdateDifficulty(deltaTime);

            // 更新波次计时器（每 30 秒一个波次，可配置化）
            _waveTimer += deltaTime;
            float waveDuration = 30f; // TODO: 可从配置读取
            if (_waveTimer >= waveDuration)
            {
                _waveTimer = 0f;
                _waveIndex++;
                _runtimeData.CurrentWaveIndex = _waveIndex;

                // 派发波次结束和新波次开始事件
                GameEvent.Send(RoguelikeEventDefined.OnRoguelikeWaveEnd, _waveIndex - 1);
                GameEvent.Send(RoguelikeEventDefined.OnRoguelikeWaveStart, _waveIndex);
                Log.Info($"[RoguelikeLevelSystem] 波次 {_waveIndex} 开始");
            }
        }

        /// <summary>
        /// 更新难度参数（刷怪间隔递减、敌人血量递增）。
        /// </summary>
        private void UpdateDifficulty(float deltaTime)
        {
            // 刷怪间隔递减
            _currentSpawnInterval -= _levelConfig.SpawnIntervalDecreaseRate * deltaTime;
            if (_currentSpawnInterval < _levelConfig.MinSpawnInterval)
            {
                _currentSpawnInterval = _levelConfig.MinSpawnInterval;
            }

            // 敌人血量倍率递增
            _currentEnemyHpMultiplier += _levelConfig.EnemyHpIncreaseRate * deltaTime;
        }

        /// <summary>
        /// 结束关卡。
        /// </summary>
        /// <param name="isWin">是否胜利</param>
        public void FinishStage(bool isWin)
        {
            if (_runtimeData.IsStageFinished) return;

            _runtimeData.IsStageFinished = true;
            _runtimeData.IsWin = isWin;

            // 派发波次结束事件
            GameEvent.Send(RoguelikeEventDefined.OnRoguelikeWaveEnd, _waveIndex);

            // 派发关卡结束事件
            GameEvent.Send(RoguelikeEventDefined.OnRoguelikeStageFinished, isWin);

            Log.Info($"[RoguelikeLevelSystem] 关卡结束, 胜利: {isWin}, 用时: {_runtimeData.ElapsedTime:F1}s");
        }

        /// <summary>
        /// 检查关卡是否已结束。
        /// </summary>
        public bool IsStageFinished()
        {
            return _runtimeData.IsStageFinished;
        }

        /// <summary>
        /// 获取已进行时间。
        /// </summary>
        public float GetElapsedTime()
        {
            return _runtimeData.ElapsedTime;
        }

        /// <summary>
        /// 获取剩余时间。
        /// </summary>
        public float GetRemainingTime()
        {
            return Mathf.Max(0f, _levelConfig.TotalDuration - _runtimeData.ElapsedTime);
        }

        /// <summary>
        /// 获取关卡配置。
        /// </summary>
        public RoguelikeLevelConfigData GetLevelConfig()
        {
            return _levelConfig;
        }

        /// <summary>
        /// 清理资源。
        /// </summary>
        public void Cleanup()
        {
            _runtimeData = null;
            _levelConfig = null;
        }
    }
}