// using System;
// using UnityEngine;
// using TEngine;
// using GameLogic.Entity;
// using GameLogic.Entity.Roguelike.Components;
// using GameLogic.Entity.Core.Systems;

// namespace GameLogic.Entity.Roguelike.Integration
// {
//     /// <summary>
//     /// Roguelike集成测试类。
//     /// 用于测试Entity模块与现有Roguelike系统的集成功能。
//     /// </summary>
//     public class RoguelikeIntegrationTest : MonoBehaviour
//     {
//         private RoguelikeEntityWorldAdapter _entityWorldAdapter;
//         private RoguelikeEntityEventBridge _eventBridge;
//         private bool _isTestRunning;
//         private float _testTimer;

//         /// <summary>
//         /// 开始测试。
//         /// </summary>
//         [ContextMenu("开始集成测试")]
//         public void StartIntegrationTest()
//         {
//             if (_isTestRunning)
//             {
//                 Log.Warning("[RoguelikeIntegrationTest] 测试已在运行中");
//                 return;
//             }

//             try
//             {
//                 Log.Info("[RoguelikeIntegrationTest] 开始集成测试");
                
//                 // 初始化适配器
//                 InitializeAdapters();
                
//                 // 测试实体创建
//                 TestEntityCreation();
                
//                 // 测试系统功能
//                 TestSystemFunctionality();
                
//                 // 测试事件桥接
//                 TestEventBridging();
                
//                 _isTestRunning = true;
//                 _testTimer = 0f;
                
//                 Log.Info("[RoguelikeIntegrationTest] 集成测试初始化完成");
//             }
//             catch (Exception ex)
//             {
//                 Log.Error($"[RoguelikeIntegrationTest] 集成测试初始化失败: {ex.Message}");
//                 CleanupTest();
//             }
//         }

//         /// <summary>
//         /// 停止测试。
//         /// </summary>
//         [ContextMenu("停止集成测试")]
//         public void StopIntegrationTest()
//         {
//             if (!_isTestRunning)
//             {
//                 Log.Warning("[RoguelikeIntegrationTest] 测试未在运行");
//                 return;
//             }

//             CleanupTest();
//             Log.Info("[RoguelikeIntegrationTest] 集成测试已停止");
//         }

//         /// <summary>
//         /// 初始化适配器。
//         /// </summary>
//         private void InitializeAdapters()
//         {
//             // 创建实体世界适配器
//             _entityWorldAdapter = new RoguelikeEntityWorldAdapter();
//             _entityWorldAdapter.Initialize();
            
//             // 创建事件桥接器
//             _eventBridge = new RoguelikeEntityEventBridge();
//             _eventBridge.Initialize(_entityWorldAdapter.EntityWorld);
            
//             Log.Info("[RoguelikeIntegrationTest] 适配器初始化完成");
//         }

//         /// <summary>
//         /// 测试实体创建。
//         /// </summary>
//         private void TestEntityCreation()
//         {
//             Log.Info("[RoguelikeIntegrationTest] 测试实体创建");
            
//             // 测试玩家实体创建
//             var playerEntity = _entityWorldAdapter.CreateEntity(1);
//             if (playerEntity != null)
//             {
//                 playerEntity.AddComponent(MemoryPool.Acquire<TransformComponent>());
//                 playerEntity.AddComponent(MemoryPool.Acquire<MoveComponent>());
//                 playerEntity.AddComponent(MemoryPool.Acquire<HealthComponent>());
//                 playerEntity.AddComponent(MemoryPool.Acquire<PlayerInputComponent>());
//                 playerEntity.AddComponent(MemoryPool.Acquire<AutoAttackComponent>());
                
//                 // 设置玩家属性
//                 var health = playerEntity.GetComponent<HealthComponent>();
//                 health.MaxHp = 100;
//                 health.CurrentHp = 100;
                
//                 var transform = playerEntity.GetComponent<TransformComponent>();
//                 transform.Position = Vector3.zero;
                
//                 // 通知事件桥接器
//                 _eventBridge.OnEntityCreated(playerEntity);
                
//                 Log.Info($"[RoguelikeIntegrationTest] 玩家实体创建成功: ID={playerEntity.EntityId}");
//             }
            
//             // 测试敌人实体创建
//             var enemyEntity = _entityWorldAdapter.CreateEntity(2);
//             if (enemyEntity != null)
//             {
//                 enemyEntity.AddComponent(MemoryPool.Acquire<TransformComponent>());
//                 enemyEntity.AddComponent(MemoryPool.Acquire<MoveComponent>());
//                 enemyEntity.AddComponent(MemoryPool.Acquire<HealthComponent>());
//                 enemyEntity.AddComponent(MemoryPool.Acquire<EnemyAIComponent>());
                
//                 // 设置敌人属性
//                 var health = enemyEntity.GetComponent<HealthComponent>();
//                 health.MaxHp = 50;
//                 health.CurrentHp = 50;
                
//                 var transform = enemyEntity.GetComponent<TransformComponent>();
//                 transform.Position = new Vector3(5, 0, 0);
                
//                 // 通知事件桥接器
//                 _eventBridge.OnEntityCreated(enemyEntity);
                
//                 Log.Info($"[RoguelikeIntegrationTest] 敌人实体创建成功: ID={enemyEntity.EntityId}");
//             }
            
//             // 测试投射物实体创建
//             var projectileEntity = _entityWorldAdapter.CreateEntity(3);
//             if (projectileEntity != null)
//             {
//                 projectileEntity.AddComponent(MemoryPool.Acquire<TransformComponent>());
//                 projectileEntity.AddComponent(MemoryPool.Acquire<MoveComponent>());
//                 projectileEntity.AddComponent(MemoryPool.Acquire<ProjectileComponent>());
                
//                 // 设置投射物属性
//                 var transform = projectileEntity.GetComponent<TransformComponent>();
//                 transform.Position = Vector3.zero;
                
//                 var projectile = projectileEntity.GetComponent<ProjectileComponent>();
//                 projectile.Type = ProjectileType.Linear;
//                 projectile.OwnerId = playerEntity.EntityId;
//                 projectile.Damage = 10f;
//                 projectile.Direction = Vector3.forward;
                
//                 // 通知事件桥接器
//                 _eventBridge.OnEntityCreated(projectileEntity);
                
//                 Log.Info($"[RoguelikeIntegrationTest] 投射物实体创建成功: ID={projectileEntity.EntityId}");
//             }
//         }

//         /// <summary>
//         /// 测试系统功能。
//         /// </summary>
//         private void TestSystemFunctionality()
//         {
//             Log.Info("[RoguelikeIntegrationTest] 测试系统功能");
            
//             // 测试获取系统
//             var moveSystem = _entityWorldAdapter.GetSystem<MoveSystem>();
//             if (moveSystem != null)
//             {
//                 Log.Info("[RoguelikeIntegrationTest] MoveSystem获取成功");
//             }
//             else
//             {
//                 Log.Error("[RoguelikeIntegrationTest] MoveSystem获取失败");
//             }
            
//             var playerInputSystem = _entityWorldAdapter.GetSystem<PlayerInputSystem>();
//             if (playerInputSystem != null)
//             {
//                 Log.Info("[RoguelikeIntegrationTest] PlayerInputSystem获取成功");
//             }
//             else
//             {
//                 Log.Error("[RoguelikeIntegrationTest] PlayerInputSystem获取失败");
//             }
            
//             var autoAttackSystem = _entityWorldAdapter.GetSystem<AutoAttackSystem>();
//             if (autoAttackSystem != null)
//             {
//                 Log.Info("[RoguelikeIntegrationTest] AutoAttackSystem获取成功");
//             }
//             else
//             {
//                 Log.Error("[RoguelikeIntegrationTest] AutoAttackSystem获取失败");
//             }
            
//             var enemyAISystem = _entityWorldAdapter.GetSystem<EnemyAISystem>();
//             if (enemyAISystem != null)
//             {
//                 Log.Info("[RoguelikeIntegrationTest] EnemyAISystem获取成功");
//             }
//             else
//             {
//                 Log.Error("[RoguelikeIntegrationTest] EnemyAISystem获取失败");
//             }
            
//             var projectileSystem = _entityWorldAdapter.GetSystem<GameLogic.Entity.Roguelike.Systems.ProjectileSystem>();
//             if (projectileSystem != null)
//             {
//                 Log.Info("[RoguelikeIntegrationTest] ProjectileSystem获取成功");
//             }
//             else
//             {
//                 Log.Error("[RoguelikeIntegrationTest] ProjectileSystem获取失败");
//             }
//         }

//         /// <summary>
//         /// 测试事件桥接。
//         /// </summary>
//         private void TestEventBridging()
//         {
//             Log.Info("[RoguelikeIntegrationTest] 测试事件桥接");
            
//             // 测试伤害事件
//             _eventBridge.OnEntityDamage(1, 2, 10f);
            
//             // 测试治疗事件
//             _eventBridge.OnEntityHeal(1, 5);
            
//             // 测试投射物命中事件
//             _eventBridge.OnProjectileHit(3, 2, 10f);
            
//             // 测试玩家血量变化事件
//             _eventBridge.OnPlayerHealthChanged(1, 80, 100);
            
//             Log.Info("[RoguelikeIntegrationTest] 事件桥接测试完成");
//         }

//         /// <summary>
//         /// Update方法。
//         /// </summary>
//         private void Update()
//         {
//             if (!_isTestRunning) return;
            
//             _testTimer += Time.deltaTime;
            
//             // 更新适配器
//             _entityWorldAdapter?.Update(Time.deltaTime);
            
//             // 每5秒输出一次测试状态
//             if (_testTimer >= 5f)
//             {
//                 LogTestStatus();
//                 _testTimer = 0f;
//             }
//         }

//         /// <summary>
//         /// 输出测试状态。
//         /// </summary>
//         private void LogTestStatus()
//         {
//             if (_entityWorldAdapter?.EntityWorld != null)
//             {
//                 var entityCount = _entityWorldAdapter.EntityWorld.EntityCount;
//                 var systemCount = _entityWorldAdapter.EntityWorld.SystemCount;
                
//                 Log.Info($"[RoguelikeIntegrationTest] 测试状态 - 实体数量: {entityCount}, 系统数量: {systemCount}");
//             }
//         }

//         /// <summary>
//         /// 清理测试。
//         /// </summary>
//         private void CleanupTest()
//         {
//             try
//             {
//                 // 清理事件桥接器
//                 _eventBridge?.Cleanup();
//                 _eventBridge = null;
                
//                 // 清理实体世界适配器
//                 _entityWorldAdapter?.Cleanup();
//                 _entityWorldAdapter = null;
                
//                 _isTestRunning = false;
//                 _testTimer = 0f;
                
//                 Log.Info("[RoguelikeIntegrationTest] 测试清理完成");
//             }
//             catch (Exception ex)
//             {
//                 Log.Error($"[RoguelikeIntegrationTest] 测试清理失败: {ex.Message}");
//             }
//         }

//         /// <summary>
//         /// OnDestroy方法。
//         /// </summary>
//         private void OnDestroy()
//         {
//             CleanupTest();
//         }
//     }
// }