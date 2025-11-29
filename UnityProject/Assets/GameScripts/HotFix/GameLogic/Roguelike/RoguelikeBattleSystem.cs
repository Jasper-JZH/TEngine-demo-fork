using System;
using TEngine;
using UnityEngine;
using GameLogic.Roguelike.Player;

namespace GameLogic.Roguelike
{
    /// <summary>
    /// Roguelike 战斗系统主协调器（阶段二 MVP 版）。
    /// 负责协调所有子系统的初始化、更新和清理。
    /// </summary>
    public class RoguelikeBattleSystem : IDisposable
    {
        #region Singleton
        private static RoguelikeBattleSystem _instance;
        public static RoguelikeBattleSystem Instance => _instance ??= new RoguelikeBattleSystem();
        #endregion

        #region 子系统引用
        private RoguelikeRuntimeData _runtimeData;
        private RoguelikeLevelSystem _levelSystem;
        private RoguelikeEnemySpawner _enemySpawner;
        private RoguelikeUpgradeSystem _upgradeSystem;
        private RoguelikeSkillSystem _skillSystem;
        private RoguelikeMapGenerator _mapGenerator;
        #endregion

        #region 玩家控制器引用
        private RoguelikePlayerController _playerController;
        private RoguelikePlayerAttackController _playerAttackController;
        #endregion

        private bool _isInitialized;
        private bool _isPaused;
        private GameObject _battleRoot;

        /// <summary>
        /// 初始化战斗系统。
        /// </summary>
        /// <param name="levelId">关卡 ID</param>
        public void Initialize(int levelId = 1)
        {
            if (_isInitialized)
            {
                Log.Warning("[RoguelikeBattleSystem] 已初始化，请先调用 Cleanup");
                return;
            }

            Log.Info($"[RoguelikeBattleSystem] 开始初始化，关卡 ID: {levelId}");

            // 创建战斗根节点
            _battleRoot = new GameObject("RoguelikeBattleRoot");

            // 初始化运行时数据
            _runtimeData = new RoguelikeRuntimeData();
            _runtimeData.LevelId = levelId;

            // 初始化地图生成器
            _mapGenerator = new RoguelikeMapGenerator();
            _mapGenerator.Initialize(_runtimeData);
            _mapGenerator.GenerateMap(levelId);

            // 初始化关卡系统
            _levelSystem = new RoguelikeLevelSystem();
            _levelSystem.Initialize(_runtimeData, levelId);

            // 初始化敌人生成器
            _enemySpawner = new RoguelikeEnemySpawner();
            _enemySpawner.Initialize(_runtimeData, _levelSystem, _battleRoot.transform);

            // 初始化升级系统
            _upgradeSystem = new RoguelikeUpgradeSystem();
            _upgradeSystem.Initialize(_runtimeData);

            // 初始化技能系统
            _skillSystem = new RoguelikeSkillSystem();
            _skillSystem.Initialize(_runtimeData);

            // 创建玩家
            CreatePlayer();

            // 注册事件监听
            RegisterEvents();

            _isInitialized = true;
            _isPaused = false;

            Log.Info("[RoguelikeBattleSystem] 初始化完成");
        }

        /// <summary>
        /// 创建玩家角色。
        /// </summary>
        private void CreatePlayer()
        {
            // TODO: 【待补充玩家 Prefab】
            // 正式版本应从资源加载玩家 Prefab

            // MVP 阶段：创建简单的玩家对象
            GameObject playerObj = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            playerObj.name = "RoguelikePlayer";
            playerObj.transform.SetParent(_battleRoot.transform);
            playerObj.transform.position = _mapGenerator.GetMapCenter();

            // 设置玩家颜色
            var renderer = playerObj.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = Color.blue;
            }

            // 添加玩家控制器
            _playerController = playerObj.AddComponent<RoguelikePlayerController>();
            _playerController.Initialize(_runtimeData);

            // 添加攻击控制器
            _playerAttackController = playerObj.AddComponent<RoguelikePlayerAttackController>();
            _playerAttackController.Initialize(_runtimeData, _battleRoot.transform);

            // 更新运行时数据中的玩家引用
            _runtimeData.PlayerTransform = playerObj.transform;

            Log.Info("[RoguelikeBattleSystem] 玩家创建完成");
        }

        /// <summary>
        /// 注册事件监听。
        /// </summary>
        private void RegisterEvents()
        {
            GameEvent.AddEventListener(RoguelikeEventDefined.OnRoguelikePlayerDead, OnPlayerDead);
            GameEvent.AddEventListener(RoguelikeEventDefined.OnRoguelikeStageFinished, OnStageClear);
            GameEvent.AddEventListener(RoguelikeEventDefined.OnRoguelikePlayerLevelUp, OnLevelUp);
        }

        /// <summary>
        /// 取消事件监听。
        /// </summary>
        private void UnregisterEvents()
        {
            GameEvent.RemoveEventListener(RoguelikeEventDefined.OnRoguelikePlayerDead, OnPlayerDead);
            GameEvent.RemoveEventListener(RoguelikeEventDefined.OnRoguelikeStageFinished, OnStageClear);
            GameEvent.RemoveEventListener(RoguelikeEventDefined.OnRoguelikePlayerLevelUp, OnLevelUp);
        }

        /// <summary>
        /// 开始战斗。
        /// </summary>
        public void StartBattle()
        {
            if (!_isInitialized)
            {
                Log.Error("[RoguelikeBattleSystem] 未初始化，无法开始战斗");
                return;
            }

            Log.Info("[RoguelikeBattleSystem] 开始战斗");

            // 启动关卡系统
            _levelSystem.StartLevel();

            // 发送战斗开始事件
            GameEvent.Send(RoguelikeEventDefined.OnRoguelikeStageStart, _runtimeData.LevelId);
        }

        /// <summary>
        /// 每帧更新。
        /// 应由外部 MonoBehaviour 调用。
        /// </summary>
        public void Update()
        {
            if (!_isInitialized || _isPaused) return;

            float deltaTime = Time.deltaTime;

            // 更新关卡系统
            _levelSystem?.Update(deltaTime);

            // 更新敌人生成器
            _enemySpawner?.Update(deltaTime);

            // 更新技能系统
            _skillSystem?.OnTick(deltaTime);

            // 更新运行时数据中的玩家位置
            if (_playerController != null)
            {
                _runtimeData.PlayerPosition = _playerController.transform.position;
            }
        }

        /// <summary>
        /// 暂停战斗。
        /// </summary>
        public void Pause()
        {
            if (!_isInitialized) return;

            _isPaused = true;
            Time.timeScale = 0f;

            Log.Info("[RoguelikeBattleSystem] 战斗暂停");
        }

        /// <summary>
        /// 恢复战斗。
        /// </summary>
        public void Resume()
        {
            if (!_isInitialized) return;

            _isPaused = false;
            Time.timeScale = 1f;

            Log.Info("[RoguelikeBattleSystem] 战斗恢复");
        }

        /// <summary>
        /// 玩家死亡回调。
        /// </summary>
        private void OnPlayerDead()
        {
            Log.Info("[RoguelikeBattleSystem] 玩家死亡，游戏结束");

            // 暂停游戏
            Pause();

            // TODO: 显示结算 UI
            // GameModule.UI.ShowUI<RoguelikeResultUI>();
        }

        /// <summary>
        /// 关卡通关回调。
        /// </summary>
        private void OnStageClear()
        {
            Log.Info("[RoguelikeBattleSystem] 关卡通关");

            // TODO: 显示通关 UI 或进入下一关
        }

        /// <summary>
        /// 玩家升级回调。
        /// </summary>
        private void OnLevelUp()
        {
            Log.Info("[RoguelikeBattleSystem] 玩家升级，显示升级选择");

            // 暂停游戏
            Pause();

            // TODO: 显示升级选择 UI
            // GameModule.UI.ShowUI<RoguelikeUpgradeUI>();
        }

        /// <summary>
        /// 获取运行时数据。
        /// </summary>
        public RoguelikeRuntimeData GetRuntimeData()
        {
            return _runtimeData;
        }

        /// <summary>
        /// 获取敌人生成器。
        /// </summary>
        public RoguelikeEnemySpawner GetEnemySpawner()
        {
            return _enemySpawner;
        }

        /// <summary>
        /// 获取地图生成器。
        /// </summary>
        public RoguelikeMapGenerator GetMapGenerator()
        {
            return _mapGenerator;
        }

        /// <summary>
        /// 清理战斗系统。
        /// </summary>
        public void Cleanup()
        {
            if (!_isInitialized) return;

            Log.Info("[RoguelikeBattleSystem] 开始清理");

            // 取消事件监听
            UnregisterEvents();

            // 清理子系统
            _skillSystem?.Cleanup();
            _upgradeSystem?.Cleanup();
            _enemySpawner?.Cleanup();
            _levelSystem?.Cleanup();
            _mapGenerator?.Cleanup();

            // 销毁战斗根节点
            if (_battleRoot != null)
            {
                UnityEngine.Object.Destroy(_battleRoot);
                _battleRoot = null;
            }

            // 清空引用
            _runtimeData = null;
            _levelSystem = null;
            _enemySpawner = null;
            _upgradeSystem = null;
            _skillSystem = null;
            _mapGenerator = null;
            _playerController = null;
            _playerAttackController = null;

            _isInitialized = false;
            _isPaused = false;

            // 恢复时间缩放
            Time.timeScale = 1f;

            Log.Info("[RoguelikeBattleSystem] 清理完成");
        }

        /// <summary>
        /// 释放资源。
        /// </summary>
        public void Dispose()
        {
            Cleanup();
            _instance = null;
        }
    }
}