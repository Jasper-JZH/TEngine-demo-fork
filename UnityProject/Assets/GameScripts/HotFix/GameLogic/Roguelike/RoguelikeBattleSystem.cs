using System;
using System.Collections.Generic;
using UnityEngine;
using TEngine;
using GameLogic.Entity;
using GameLogic.Entity.Roguelike;
using GameLogic.Entity.Roguelike.Components;
using GameLogic.Entity.Roguelike.Systems;
using GameLogic.Entity.Core.Systems;
using GameLogic.Entity.Roguelike.Integration;

namespace GameLogic.Roguelike
{
    /// <summary>
    /// Roguelike战斗系统主协调器。
    /// 负责管理和协调Roguelike模式的所有战斗相关系统。
    /// </summary>
    public class RoguelikeBattleSystem : Singleton<RoguelikeBattleSystem>
    {
        private EntityWorld _entityWorld;
        private RoguelikeEntityWorldAdapter _entityWorldAdapter;
        private float _gameTime;
        private int _currentWave;
        private int _currentStage;
        private bool _isBattleActive;
        private int _killCount;
        private int _playerEntityId;
        
        /// <summary>
        /// 游戏时间。
        /// </summary>
        public float GameTime => _gameTime;
        
        /// <summary>
        /// 当前波次。
        /// </summary>
        public int CurrentWave => _currentWave;
        
        /// <summary>
        /// 当前关卡。
        /// </summary>
        public int CurrentStage => _currentStage;
        
        /// <summary>
        /// 战斗是否激活。
        /// </summary>
        public bool IsBattleActive => _isBattleActive;
        
        /// <summary>
        /// 击杀数量。
        /// </summary>
        public int KillCount => _killCount;
        
        /// <summary>
        /// 玩家实体ID。
        /// </summary>
        public int PlayerEntityId => _playerEntityId;

        /// <summary>
        /// 初始化战斗系统。
        /// </summary>
        public void Initialize()
        {
            try
            {
                // // [DIAGNOSTIC] 检查Integration命名空间可用性
                // Log.Info("[DIAGNOSTIC] 开始检查Integration命名空间可用性...");
                // try
                // {
                //     var testType = typeof(GameLogic.Entity.Roguelike.Integration.RoguelikeEntityWorldAdapter);
                //     Log.Info($"[DIAGNOSTIC] Integration命名空间可用，找到类型: {testType.Name}");
                    
                //     // 创建实体世界适配器
                //     _entityWorldAdapter = new RoguelikeEntityWorldAdapter();
                //     _entityWorldAdapter.Initialize();
                //     _entityWorld = _entityWorldAdapter.EntityWorld;
                // }
                // catch (Exception ex)
                // {
                //     Log.Error($"[DIAGNOSTIC] Integration命名空间不可用: {ex.Message}");
                //     Log.Warning("[DIAGNOSTIC] 使用临时方案：直接创建EntityWorld");
                    
                //     // 临时直接创建EntityWorld，等待Integration命名空间问题解决
                //     _entityWorld = new EntityWorld();
                //     _entityWorld.Initialize();
                // }

                // 创建roguelike和entityWorld的适配器
                _entityWorldAdapter = new RoguelikeEntityWorldAdapter();
                _entityWorldAdapter.Initialize();
                
                // 获取实体世界引用
                _entityWorld = _entityWorldAdapter.EntityWorld;

                
                // 注册系统
                RegisterSystems();
                
                
                // _entityWorld = _entityWorldAdapter.EntityWorld;
                
                // 注册系统（通过适配器已自动注册，这里保留兼容性）
                // RegisterSystems();
                
                // 重置游戏状态
                ResetGameState();
                
                // 注册事件监听
                RegisterEventListeners();
                
                Log.Info("[RoguelikeBattleSystem] 战斗系统初始化完成（使用Entity模块）");
            }
            catch (Exception ex)
            {
                Log.Error($"[RoguelikeBattleSystem] 初始化失败: {ex.Message}");
                Cleanup();
                throw;
            }
        }

        /// <summary>
        /// 注册所有系统。
        /// 注意：系统注册现在由RoguelikeEntityWorldAdapter处理，此方法保留兼容性。
        /// </summary>
        private void RegisterSystems()
        {
            if (_entityWorld == null)
            {
                Log.Error("[RoguelikeBattleSystem] EntityWorld未初始化，无法注册系统");
                return;
            }

            // 注册核心系统
            _entityWorld.RegisterSystem<EntityCleanupSystem>();
            _entityWorld.RegisterSystem<TransformSyncSystem>();
            _entityWorld.RegisterSystem<MoveSystem>();
            
            // 注册Roguelike系统
            _entityWorld.RegisterSystem<RoguelikeStatsSystem>();  // 属性成长系统
            _entityWorld.RegisterSystem<PlayerInputSystem>();
            _entityWorld.RegisterSystem<AutoAttackSystem>();
            _entityWorld.RegisterSystem<EnemyAISystem>();
            _entityWorld.RegisterSystem<ProjectileSystem>();
            _entityWorld.RegisterSystem<DamageSystem>();  // 伤害系统，统一处理伤害应用
            
            Log.Info("[RoguelikeBattleSystem] 系统注册完成");
        }

        /// <summary>
        /// 重置游戏状态。
        /// </summary>
        private void ResetGameState()
        {
            _gameTime = 0f;
            _currentWave = 0;
            _currentStage = 1;
            _isBattleActive = false;
            _killCount = 0;
            _playerEntityId = 0;
        }

        /// <summary>
        /// 注册事件监听。
        /// </summary>
        private void RegisterEventListeners()
        {
            // 监听敌人死亡事件
            GameEvent.AddEventListener<int, object[]>(RoguelikeEventDefined.OnRoguelikeEnemyDead, OnEnemyDead);
        }

        /// <summary>
        /// 开始战斗。
        /// </summary>
        public void StartBattle()
        {
            if (_isBattleActive) return;
            
            _isBattleActive = true;
            
            // 发送关卡开始事件
            GameEvent.Send(RoguelikeEventDefined.OnRoguelikeStageStart, _currentStage);
            
            // 开始第一波
            StartWave();
        }

        /// <summary>
        /// 结束战斗。
        /// </summary>
        public void EndBattle()
        {
            if (!_isBattleActive) return;
            
            _isBattleActive = false;
            
            // 发送关卡结束事件
            GameEvent.Send(RoguelikeEventDefined.OnRoguelikeStageFinished, _currentStage);
        }

        /// <summary>
        /// 开始波次。
        /// </summary>
        public void StartWave()
        {
            if (!_isBattleActive) return;
            
            _currentWave++;
            
            // 发送波次开始事件
            GameEvent.Send(RoguelikeEventDefined.OnRoguelikeWaveStart, _currentWave);
            
            // 生成敌人
            SpawnEnemies();
        }

        /// <summary>
        /// 结束波次。
        /// </summary>
        public void EndWave()
        {
            if (!_isBattleActive) return;
            
            // 发送波次结束事件
            GameEvent.Send(RoguelikeEventDefined.OnRoguelikeWaveEnd, _currentWave);
            
            // 检查是否所有波次都已完成
            if (IsAllWavesCompleted())
            {
                // 完成关卡
                CompleteStage();
            }
            else
            {
                // 开始下一波
                StartWave();
            }
        }

        /// <summary>
        /// 生成敌人。
        /// </summary>
        private void SpawnEnemies()
        {
            // 这里应该根据当前波次和关卡生成敌人
            // 简化实现：生成固定数量的敌人
            
            int enemyCount = 5 + _currentWave * 2;
            
            for (int i = 0; i < enemyCount; i++)
            {
                // 创建敌人实体
                var enemyEntity = _entityWorld.CreateEntity();
                
                // [DIAGNOSTIC] 修复内存管理不一致 - 使用MemoryPool创建组件
                Log.Info("[DIAGNOSTIC] SpawnEnemies使用MemoryPool创建组件 - 内存管理已修复");
                
                var transformComponent = MemoryPool.Acquire<TransformComponent>();
                enemyEntity.AddComponent(transformComponent);
                
                var moveComponent = MemoryPool.Acquire<MoveComponent>();
                enemyEntity.AddComponent(moveComponent);
                
                var healthComponent = MemoryPool.Acquire<HealthComponent>();
                enemyEntity.AddComponent(healthComponent);
                
                var enemyAIComponent = MemoryPool.Acquire<GameLogic.Entity.Roguelike.Components.EnemyAIComponent>();
                enemyEntity.AddComponent(enemyAIComponent);
                
                // 设置敌人属性
                var health = enemyEntity.GetComponent<HealthComponent>();
                health.MaxHp = 100 + _currentWave * 20;
                health.CurrentHp = health.MaxHp;
                
                var move = enemyEntity.GetComponent<MoveComponent>();
                move.Speed = 3f + _currentWave * 0.5f;
                
                var ai = enemyEntity.GetComponent<GameLogic.Entity.Roguelike.Components.EnemyAIComponent>();
                ai.AIBehaviorType = 0; // 追踪型
                ai.DetectionRange = 10f;
                ai.AttackRange = 2f;
                ai.MoveSpeed = move.Speed;
                
                // 设置敌人位置（随机在玩家周围）
                var transform = enemyEntity.GetComponent<TransformComponent>();
                if (_playerEntityId != 0)
                {
                    var player = _entityWorld.GetEntity(_playerEntityId);
                    var playerTransform = player.GetComponent<TransformComponent>();
                    
                    if (playerTransform != null)
                    {
                        Vector3 randomOffset = new Vector3(
                            UnityEngine.Random.Range(-10f, 10f),
                            0,
                            UnityEngine.Random.Range(-10f, 10f)
                        );
                        transform.Position = playerTransform.Position + randomOffset;
                    }
                }
                else
                {
                    // 如果没有玩家，设置默认位置
                    transform.Position = new Vector3(
                        UnityEngine.Random.Range(-10f, 10f),
                        0,
                        UnityEngine.Random.Range(-10f, 10f)
                    );
                }
                
                // 发送敌人生成事件
                GameEvent.Send(RoguelikeEventDefined.OnRoguelikeEnemySpawn, enemyEntity.EntityId);
            }
        }

        /// <summary>
        /// 创建玩家实体。
        /// 使用 RoguelikeEntityFactory 创建，自动添加 StatsComponent 和 PlayerStatsConfigRefComponent。
        /// </summary>
        /// <returns>玩家实体ID</returns>
        public int CreatePlayerEntity()
        {
            // 使用工厂创建玩家实体（包含 StatsComponent 和 PlayerStatsConfigRefComponent）
            var playerEntity = RoguelikeEntityFactory.CreatePlayer(
                _entityWorld,
                Vector3.zero,  // 初始位置
                maxHealth: 100f,
                attack: 10f,
                defense: 5f,
                moveSpeed: 5f
            );
            
            // 添加玩家输入组件
            if (!playerEntity.HasComponent<PlayerInputComponent>())
            {
                var inputComponent = MemoryPool.Acquire<PlayerInputComponent>();
                playerEntity.AddComponent(inputComponent);
            }
            
            // 添加自动攻击组件
            if (!playerEntity.HasComponent<AutoAttackComponent>())
            {
                var autoAttack = MemoryPool.Acquire<AutoAttackComponent>();
                autoAttack.AttackRange = 5f;
                autoAttack.AttackSpeed = 1f;
                autoAttack.Damage = 10f;
                playerEntity.AddComponent(autoAttack);
            }
            
            // 保存玩家实体ID
            _playerEntityId = playerEntity.EntityId;
            
            return _playerEntityId;
        }

        /// <summary>
        /// 创建投射物实体。
        /// </summary>
        /// <param name="ownerId">发射者实体ID</param>
        /// <param name="position">发射位置</param>
        /// <param name="direction">发射方向</param>
        /// <param name="projectileType">投射物类型</param>
        /// <param name="damage">伤害值</param>
        /// <param name="speed">飞行速度</param>
        /// <param name="targetId">目标实体ID（可选）</param>
        /// <returns>投射物实体ID</returns>
        public int CreateProjectileEntity(int ownerId, Vector3 position, Vector3 direction, 
            GameLogic.Entity.Roguelike.ProjectileType projectileType, float damage, float speed, int targetId = 0)
        {
            // 创建投射物实体
            var projectileEntity = _entityWorld.CreateEntity();
            
            // [DIAGNOSTIC] 修复内存管理不一致 - 使用MemoryPool创建组件
            Log.Info("[DIAGNOSTIC] CreateProjectileEntity使用MemoryPool创建组件 - 内存管理已修复");
            
            var projectileTransform = MemoryPool.Acquire<TransformComponent>();
            projectileEntity.AddComponent(projectileTransform);
            
            var projectileMove = MemoryPool.Acquire<MoveComponent>();
            projectileEntity.AddComponent(projectileMove);
            
            var projectileComponent = MemoryPool.Acquire<GameLogic.Entity.Roguelike.ProjectileComponent>();
            projectileEntity.AddComponent(projectileComponent);
            
            // 设置投射物属性
            var transform = projectileEntity.GetComponent<TransformComponent>();
            transform.Position = position;
            transform.Rotation = Quaternion.LookRotation(direction);
            
            var move = projectileEntity.GetComponent<MoveComponent>();
            move.Speed = speed;
            
            var projectile = projectileEntity.GetComponent<GameLogic.Entity.Roguelike.ProjectileComponent>();
            projectile.Type = projectileType;
            projectile.OwnerId = ownerId;
            projectile.TargetId = targetId;
            projectile.Damage = damage;
            projectile.Direction = direction;
            
            // 发送投射物创建事件
            GameEvent.Send(RoguelikeEventDefined.OnRoguelikeProjectileCreated, projectileEntity.EntityId);
            
            return projectileEntity.EntityId;
        }

        /// <summary>
        /// 敌人死亡事件处理。
        /// </summary>
        /// <param name="eventId">事件ID</param>
        /// <param name="args">事件参数</param>
        private void OnEnemyDead(int eventId, object[] args)
        {
            if (eventId != RoguelikeEventDefined.OnRoguelikeEnemyDead) return;
            
            // 增加击杀数量
            _killCount++;
            
            // 发送击杀数量变化事件
            GameEvent.Send(RoguelikeEventDefined.OnRoguelikeKillCountChanged, _killCount);
            
            // 检查是否当前波次的所有敌人都已被消灭
            if (IsCurrentWaveCompleted())
            {
                EndWave();
            }
        }

        /// <summary>
        /// 检查当前波次是否已完成。
        /// </summary>
        /// <returns>当前波次是否已完成</returns>
        private bool IsCurrentWaveCompleted()
        {
            // 遍历所有实体，检查是否还有存活的敌人
            foreach (var entity in _entityWorld.GetAllEntities())
            {
                if (!entity.IsAlive) continue;
                
                // 跳过玩家
                if (entity.EntityId == _playerEntityId) continue;
                
                // 检查是否是敌人（具有EnemyAIComponent）
                if (entity.HasComponent<GameLogic.Entity.Roguelike.Components.EnemyAIComponent>())
                {
                    // 还有存活的敌人，波次未完成
                    return false;
                }
            }
            
            // 没有存活的敌人，波次完成
            return true;
        }

        /// <summary>
        /// 检查是否所有波次都已完成。
        /// </summary>
        /// <returns>是否所有波次都已完成</returns>
        private bool IsAllWavesCompleted()
        {
            // 简化实现：每关5波
            return _currentWave >= 5;
        }

        /// <summary>
        /// 完成关卡。
        /// </summary>
        private void CompleteStage()
        {
            // 发送关卡完成事件
            // 注意：RoguelikeEventDefined中没有OnRoguelikeStageClear事件，使用OnRoguelikeStageFinished代替
            GameEvent.Send(RoguelikeEventDefined.OnRoguelikeStageFinished, _currentStage);
            
            // 进入下一关
            _currentStage++;
            _currentWave = 0;
            
            // 检查是否通关
            if (IsGameCompleted())
            {
                // 游戏通关
                EndBattle();
            }
            else
            {
                // 开始新关卡
                StartBattle();
            }
        }

        /// <summary>
        /// 检查游戏是否通关。
        /// </summary>
        /// <returns>游戏是否通关</returns>
        private bool IsGameCompleted()
        {
            // 简化实现：共5关
            return _currentStage > 5;
        }

        /// <summary>
        /// 更新战斗系统。
        /// </summary>
        /// <param name="deltaTime">帧时间间隔</param>
        public void Update(float deltaTime)
        {
            if (!_isBattleActive) return;
            
            // 更新游戏时间
            _gameTime += deltaTime;
            
            // 发送时间更新事件
            // 注意：RoguelikeEventDefined中没有OnRoguelikeTimeUpdate事件，暂时注释
            // GameEvent.Send(RoguelikeEventDefined.OnRoguelikeTimeUpdate, _gameTime);
            
            // 通过适配器更新实体世界
            // _entityWorldAdapter?.Update(deltaTime);
            
            // 临时直接更新EntityWorld
            _entityWorld?.Update(deltaTime);
        }

        /// <summary>
        /// 清理战斗系统。
        /// </summary>
        public void Cleanup()
        {
            try
            {
                // 注销事件监听
                GameEvent.RemoveEventListener<int, object[]>(RoguelikeEventDefined.OnRoguelikeEnemyDead, OnEnemyDead);
                
                // 清理实体世界适配器
                // _entityWorldAdapter?.Cleanup();
                // _entityWorldAdapter = null;
                _entityWorld = null;
                
                // 重置游戏状态
                ResetGameState();
                
                Log.Info("[RoguelikeBattleSystem] 战斗系统清理完成");
            }
            catch (Exception ex)
            {
                Log.Error($"[RoguelikeBattleSystem] 清理失败: {ex.Message}");
            }
        }
    }
}
