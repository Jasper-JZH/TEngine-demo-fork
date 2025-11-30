using System.Collections.Generic;
using TEngine;
using UnityEngine;
using GameLogic.Roguelike.Config;
using GameLogic.Entity;
using GameLogic.Entity.Roguelike;
using GameLogic.Entity.Roguelike.Factory;
using GameLogic.Entity.Roguelike.Integration;
using GameLogic.Entity.Roguelike.Components;

namespace GameLogic.Roguelike
{
    /// <summary>
    /// Roguelike 敌人生成系统。
    /// 负责根据关卡配置和时间在玩家周围生成敌人。
    /// </summary>
    public class RoguelikeEnemySpawner
    {
        private RoguelikeRuntimeData _runtimeData;
        private RoguelikeLevelSystem _levelSystem;
        private RoguelikeLevelConfigData _levelConfig;
        private EntityWorld _entityWorld;
        private RoguelikeEntityIntegrationManager _integrationManager;
        private bool _useEntityModule;

        private float _spawnTimer;
        private Transform _enemyContainer;

        // TODO: 【待补充对象池配置】
        // 当前 MVP 阶段直接 Instantiate/Destroy，后续接入 ObjectModule 对象池

        /// <summary>
        /// 初始化敌人生成器。
        /// </summary>
        /// <param name="runtimeData">运行时数据</param>
        /// <param name="levelSystem">关卡系统</param>
        /// <param name="enemyContainer">敌人容器 Transform</param>
        public void Initialize(RoguelikeRuntimeData runtimeData, RoguelikeLevelSystem levelSystem, Transform enemyContainer, bool useEntityModule = true)
        {
            _runtimeData = runtimeData;
            _levelSystem = levelSystem;
            _levelConfig = levelSystem.GetLevelConfig();
            _enemyContainer = enemyContainer;
            _spawnTimer = 0f;
            _useEntityModule = useEntityModule;

            // 获取 Entity World 引用
            if (useEntityModule)
            {
                // 尝试获取集成管理器
                if (RoguelikeEntityIntegrationManager.IsValid)
                {
                    _integrationManager = RoguelikeEntityIntegrationManager.Instance;
                    if (_integrationManager.IsIntegrationEnabled)
                    {
                        Log.Info("[RoguelikeEnemySpawner] 使用Entity模块模式");
                        return;
                    }
                }

                // 回退到原有方式获取 Entity World
                if (runtimeData.PlayerEntityId != 0)
                {
                    // 通过 RoguelikeBattleSystem 获取 Entity World
                    var battleSystem = RoguelikeBattleSystem.Instance;
                    if (battleSystem != null)
                    {
                        // 使用反射获取私有字段（临时方案）
                        var field = typeof(RoguelikeBattleSystem).GetField("_entityWorld",
                            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                        if (field != null)
                        {
                            _entityWorld = field.GetValue(battleSystem) as EntityWorld;
                        }
                    }
                }
            }
            else
            {
                Log.Info("[RoguelikeEnemySpawner] 使用传统模式");
            }

            Log.Info("[RoguelikeEnemySpawner] 初始化完成");
        }

        /// <summary>
        /// 每帧更新。
        /// </summary>
        /// <param name="deltaTime">帧时间</param>
        public void Update(float deltaTime)
        {
            if (_runtimeData.IsStageFinished) return;

            _spawnTimer += deltaTime;

            // 根据当前刷怪间隔判断是否生成敌人
            float currentInterval = _levelSystem.CurrentSpawnInterval;
            if (_spawnTimer >= currentInterval)
            {
                _spawnTimer = 0f;

                // 检查是否达到最大敌人数量
                if (_runtimeData.AliveEnemies.Count < _levelConfig.MaxEnemiesOnScreen)
                {
                    SpawnEnemy();
                }
            }
        }

        /// <summary>
        /// 生成一个敌人。
        /// </summary>
        private void SpawnEnemy()
        {
            // 获取敌人配置（MVP 阶段只生成普通小怪）
            var enemyConfig = RoguelikeEnemyConfigMgr.Instance.GetDefaultEnemy();

            // 计算生成位置（玩家周围随机位置）
            Vector3 spawnPosition = GetRandomSpawnPosition();

            // 计算敌人血量（应用难度倍率）
            int enemyHp = Mathf.RoundToInt(enemyConfig.BaseHp * _levelSystem.CurrentEnemyHpMultiplier);

            // 使用 Entity 模块创建敌人
            if (_useEntityModule && _integrationManager != null && _integrationManager.IsIntegrationEnabled)
            {
                SpawnEnemyWithEntityModule(enemyConfig, spawnPosition, enemyHp);
            }
            // 使用原有 Entity 系统创建敌人
            else if (_entityWorld != null)
            {
                SpawnEnemyWithEntityWorld(enemyConfig, spawnPosition, enemyHp);
            }
            // 使用传统方式创建敌人
            else
            {
                SpawnEnemyTraditional(enemyConfig, spawnPosition, enemyHp);
            }
        }

        /// <summary>
        /// 使用Entity模块创建敌人。
        /// </summary>
        private void SpawnEnemyWithEntityModule(RoguelikeEnemyConfigData enemyConfig, Vector3 spawnPosition, int enemyHp)
        {
            // 使用集成管理器创建敌人实体
            var enemyEntity = _integrationManager.CreateEnemy(
                enemyConfig.EnemyId,
                spawnPosition,
                enemyHp,
                enemyConfig.BaseDamage,
                2f, // 默认防御力
                enemyConfig.MoveSpeed
            );

            // 创建敌人实例数据（用于兼容现有系统）
            var enemyInstance = new RoguelikeEnemyInstance
            {
                EnemyId = enemyConfig.EnemyId,
                CurrentHp = enemyHp,
                MaxHp = enemyHp,
                MoveSpeed = enemyConfig.MoveSpeed,
                Position = spawnPosition,
                GameObject = null, // 将在加载 Prefab 后设置
                EntityId = enemyEntity.EntityId // 添加EntityId引用
            };

            // 加载并实例化敌人 Prefab
            SpawnEnemyGameObject(enemyInstance, enemyConfig, enemyEntity);
        }

        /// <summary>
        /// 使用EntityWorld创建敌人。
        /// </summary>
        private void SpawnEnemyWithEntityWorld(RoguelikeEnemyConfigData enemyConfig, Vector3 spawnPosition, int enemyHp)
        {
            var enemyEntity = RoguelikeEntityFactory.CreateEnemy(
                _entityWorld,
                enemyConfig.EnemyId,
                spawnPosition,
                enemyHp,
                enemyConfig.BaseDamage,
                2f, // 默认防御力
                enemyConfig.MoveSpeed
            );

            // 创建敌人实例数据（用于兼容现有系统）
            var enemyInstance = new RoguelikeEnemyInstance
            {
                EnemyId = enemyConfig.EnemyId,
                CurrentHp = enemyHp,
                MaxHp = enemyHp,
                MoveSpeed = enemyConfig.MoveSpeed,
                Position = spawnPosition,
                GameObject = null, // 将在加载 Prefab 后设置
                EntityId = enemyEntity.EntityId // 添加EntityId引用
            };

            // 加载并实例化敌人 Prefab
            SpawnEnemyGameObject(enemyInstance, enemyConfig, enemyEntity);
        }

        /// <summary>
        /// 使用传统方式创建敌人。
        /// </summary>
        private void SpawnEnemyTraditional(RoguelikeEnemyConfigData enemyConfig, Vector3 spawnPosition, int enemyHp)
        {
            // 创建敌人实例数据（用于兼容现有系统）
            var enemyInstance = new RoguelikeEnemyInstance
            {
                EnemyId = enemyConfig.EnemyId,
                CurrentHp = enemyHp,
                MaxHp = enemyHp,
                MoveSpeed = enemyConfig.MoveSpeed,
                Position = spawnPosition,
                GameObject = null, // 将在加载 Prefab 后设置
                EntityId = 0 // 传统模式下没有EntityId
            };

            // 加载并实例化敌人 Prefab
            SpawnEnemyGameObject(enemyInstance, enemyConfig, null);
        }

        /// <summary>
        /// 生成敌人 GameObject。
        /// </summary>
        private async void SpawnEnemyGameObject(RoguelikeEnemyInstance enemyInstance, RoguelikeEnemyConfigData config, EntityBase enemyEntity)
        {
            // TODO: 【待补充敌人 Prefab 路径】
            // 正式版本应使用: var go = await GameModule.Resource.LoadGameObjectAsync(config.PrefabPath, _enemyContainer);
            
            // MVP 阶段：创建简单的 Cube 作为敌人占位
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = $"Enemy_{config.EnemyName}_{_runtimeData.AliveEnemies.Count}";
            go.transform.SetParent(_enemyContainer);
            go.transform.position = enemyInstance.Position;
            go.transform.localScale = Vector3.one * 0.8f;

            // 设置敌人颜色（用于区分）
            var renderer = go.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = Color.red;
            }

            // 绑定 GameObject 到 Entity（如果有Entity）
            if (enemyEntity != null)
            {
                if (_useEntityModule && _integrationManager != null)
                {
                    _integrationManager.BindGameObjectToEntity(enemyEntity, go);
                }
                else
                {
                    RoguelikeEntityFactory.BindGameObject(enemyEntity, go);
                }
            }

            // 添加敌人行为组件
            // TODO: 【待补充 RoguelikeEnemy 组件脚本】
            var enemyBehaviour = go.AddComponent<RoguelikeEnemyBehaviour>();
            enemyBehaviour.Initialize(enemyInstance, this, enemyEntity);

            enemyInstance.GameObject = go;
            _runtimeData.AliveEnemies.Add(enemyInstance);

            Log.Debug($"[RoguelikeEnemySpawner] 生成敌人: {config.EnemyName}, HP: {enemyInstance.MaxHp}, 位置: {enemyInstance.Position}");
        }

        /// <summary>
        /// 获取随机生成位置（玩家周围）。
        /// </summary>
        private Vector3 GetRandomSpawnPosition()
        {
            Vector3 playerPos = _runtimeData.PlayerPosition;
            float radius = _levelConfig.SpawnRadius;

            // 在玩家周围圆环上随机生成（避免生成在玩家身上）
            float minRadius = radius * 0.7f;
            float actualRadius = Random.Range(minRadius, radius);
            float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;

            float x = playerPos.x + actualRadius * Mathf.Cos(angle);
            float z = playerPos.z + actualRadius * Mathf.Sin(angle);

            return new Vector3(x, playerPos.y, z);
        }

        /// <summary>
        /// 敌人死亡回调。
        /// </summary>
        /// <param name="enemyInstance">敌人实例</param>
        public void OnEnemyDeath(RoguelikeEnemyInstance enemyInstance)
        {
            if (enemyInstance == null) return;

            // 从存活列表移除
            _runtimeData.AliveEnemies.Remove(enemyInstance);

            // 更新击杀数
            _runtimeData.KillCount++;
            GameEvent.Send(RoguelikeEventDefined.OnRoguelikeKillCountChanged, _runtimeData.KillCount);

            // 获取敌人配置以获取经验奖励
            var config = RoguelikeEnemyConfigMgr.Instance.GetEnemyConfig(enemyInstance.EnemyId);
            
            // 派发经验变化事件（由 UpgradeSystem 监听处理）
            GameEvent.Send(RoguelikeEventDefined.OnRoguelikePlayerExpChanged, config.ExpReward);

            // 使用Entity模块创建拾取物
            if (_useEntityModule && _integrationManager != null && _integrationManager.IsIntegrationEnabled)
            {
                var pickupEntity = _integrationManager.FactoryManager.CreatePickupFromEnemy(
                    enemyInstance.Position,
                    _levelSystem.CurrentLevel,
                    config.DropChance
                );

                // 如果创建了拾取物，创建对应的GameObject
                if (pickupEntity != null)
                {
                    var pickupComponent = pickupEntity.GetComponent<PickupComponent>();
                    if (pickupComponent != null)
                    {
                        _integrationManager.FactoryManager.CreatePickupGameObject(pickupEntity, pickupComponent.GetPickupType(), _enemyContainer);
                    }
                }
            }

            // 销毁Entity（如果有EntityId）
            if (enemyInstance.EntityId != 0)
            {
                if (_useEntityModule && _integrationManager != null)
                {
                    _integrationManager.DestroyEntity(enemyInstance.EntityId);
                }
                else if (_entityWorld != null)
                {
                    _entityWorld.DestroyEntity(enemyInstance.EntityId);
                }
            }

            // 销毁 GameObject
            // TODO: 【待补充对象池回收】
            if (enemyInstance.GameObject != null)
            {
                Object.Destroy(enemyInstance.GameObject);
            }

            Log.Debug($"[RoguelikeEnemySpawner] 敌人死亡, 当前击杀数: {_runtimeData.KillCount}");
        }

        /// <summary>
        /// 清理所有敌人。
        /// </summary>
        public void DespawnAllEnemies()
        {
            foreach (var enemy in _runtimeData.AliveEnemies)
            {
                if (enemy.GameObject != null)
                {
                    Object.Destroy(enemy.GameObject);
                }
            }
            _runtimeData.AliveEnemies.Clear();

            Log.Info("[RoguelikeEnemySpawner] 清理所有敌人");
        }

        /// <summary>
        /// 清理资源。
        /// </summary>
        public void Cleanup()
        {
            DespawnAllEnemies();
            _runtimeData = null;
            _levelSystem = null;
            _levelConfig = null;
            _enemyContainer = null;
            _entityWorld = null;
            _integrationManager = null;
        }
    }

    /// <summary>
    /// 敌人行为组件（MVP 简化版）。
    /// 负责敌人的移动和受击逻辑。
    /// </summary>
    public class RoguelikeEnemyBehaviour : MonoBehaviour
    {
        private RoguelikeEnemyInstance _instance;
        private RoguelikeEnemySpawner _spawner;
        private EntityBase _enemyEntity;
        private RoguelikeEntityIntegrationManager _integrationManager;
        private Transform _playerTransform;

        /// <summary>
        /// 敌人实例数据。
        /// </summary>
        public RoguelikeEnemyInstance Instance => _instance;

        /// <summary>
        /// 初始化敌人行为。
        /// </summary>
        public void Initialize(RoguelikeEnemyInstance instance, RoguelikeEnemySpawner spawner, EntityBase enemyEntity)
        {
            _instance = instance;
            _spawner = spawner;
            _enemyEntity = enemyEntity;

            // 获取集成管理器引用
            if (RoguelikeEntityIntegrationManager.IsValid)
            {
                _integrationManager = RoguelikeEntityIntegrationManager.Instance;
            }

            // TODO: 【待补充玩家 Transform 引用获取方式】
            // 当前 MVP 阶段通过 Tag 查找
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                _playerTransform = player.transform;
            }
        }

        private void Update()
        {
            if (_instance == null || _instance.IsDead) return;
            if (_playerTransform == null) return;

            // 朝玩家移动
            Vector3 direction = (_playerTransform.position - transform.position).normalized;
            transform.position += direction * _instance.MoveSpeed * Time.deltaTime;
            _instance.Position = transform.position;

            // 更新 Entity 的移动组件
            if (_enemyEntity != null)
            {
                var moveComponent = _enemyEntity.GetComponent<MoveComponent>();
                if (moveComponent != null)
                {
                    moveComponent.Velocity = direction * _instance.MoveSpeed;
                }

                var transformComponent = _enemyEntity.GetComponent<TransformComponent>();
                if (transformComponent != null)
                {
                    transformComponent.Position = transform.position;
                    transformComponent.Rotation = transform.rotation;
                }
            }

            // 面向玩家
            if (direction != Vector3.zero)
            {
                transform.forward = direction;
            }
        }

        /// <summary>
        /// 受到伤害。
        /// </summary>
        /// <param name="damage">伤害值</param>
        public void TakeDamage(int damage)
        {
            if (_instance == null || _instance.IsDead) return;

            _instance.CurrentHp -= damage;

            // 如果有Entity，也更新Entity的生命值组件
            if (_enemyEntity != null)
            {
                var healthComponent = _enemyEntity.GetComponent<HealthComponent>();
                if (healthComponent != null)
                {
                    healthComponent.CurrentHp = _instance.CurrentHp;
                    
                    // 发送伤害事件
                    if (_integrationManager != null)
                    {
                        _integrationManager.SendEntityDamageEvent(0, _enemyEntity.EntityId, damage);
                    }
                }
            }

            if (_instance.CurrentHp <= 0)
            {
                _instance.CurrentHp = 0;
                Die();
            }
        }

        /// <summary>
        /// 敌人死亡。
        /// </summary>
        private void Die()
        {
            _spawner?.OnEnemyDeath(_instance);
        }

        private void OnDestroy()
        {
            _instance = null;
            _spawner = null;
            _enemyEntity = null;
            _integrationManager = null;
            _playerTransform = null;
        }
    }
}
