using UnityEngine;
using TEngine;
using GameLogic.Entity.Roguelike.Components;
using GameLogic.Entity.Roguelike.Systems;

namespace GameLogic.Entity.Roguelike.Integration
{
    /// <summary>
    /// Roguelike系统集成测试。
    /// 验证PickupSystem、RoguelikeStatsSystem和RoguelikeSystemOrderConfig的集成正确性。
    /// </summary>
    public class RoguelikeSystemIntegrationTest
    {
        private EntityWorld _testWorld;
        private bool _isInitialized = false;

        /// <summary>
        /// 初始化测试环境。
        /// </summary>
        public void Initialize()
        {
            if (_isInitialized) return;

            Log.Info("[RoguelikeSystemIntegrationTest] 开始初始化测试环境");

            // 创建测试用的EntityWorld
            _testWorld = new EntityWorld();
            
            // 注册所有Roguelike系统
            RoguelikeSystemOrderConfig.RegisterAllRoguelikeSystems(_testWorld);
            
            // 验证系统优先级配置
            RoguelikeSystemOrderConfig.ValidateRoguelikeSystemPriorities(_testWorld);

            _isInitialized = true;
            Log.Info("[RoguelikeSystemIntegrationTest] 测试环境初始化完成");
        }

        /// <summary>
        /// 运行集成测试。
        /// </summary>
        public void RunIntegrationTest()
        {
            if (!_isInitialized)
            {
                Initialize();
            }

            Log.Info("[RoguelikeSystemIntegrationTest] 开始运行集成测试");

            // 测试1：验证系统注册
            TestSystemRegistration();

            // 测试2：验证拾取系统
            TestPickupSystem();

            // 测试3：验证属性系统
            TestStatsSystem();

            // 测试4：验证系统优先级
            TestSystemPriorities();

            Log.Info("[RoguelikeSystemIntegrationTest] 集成测试完成");
        }

        /// <summary>
        /// 测试系统注册。
        /// </summary>
        private void TestSystemRegistration()
        {
            Log.Info("[RoguelikeSystemIntegrationTest] 测试系统注册");

            // 验证关键系统是否已注册
            var pickupSystem = _testWorld.GetSystem<PickupSystem>();
            var statsSystem = _testWorld.GetSystem<RoguelikeStatsSystem>();

            if (pickupSystem != null)
            {
                Log.Info("[RoguelikeSystemIntegrationTest] ✓ PickupSystem 注册成功");
            }
            else
            {
                Log.Error("[RoguelikeSystemIntegrationTest] ✗ PickupSystem 注册失败");
            }

            if (statsSystem != null)
            {
                Log.Info("[RoguelikeSystemIntegrationTest] ✓ RoguelikeStatsSystem 注册成功");
            }
            else
            {
                Log.Error("[RoguelikeSystemIntegrationTest] ✗ RoguelikeStatsSystem 注册失败");
            }
        }

        /// <summary>
        /// 测试拾取系统。
        /// </summary>
        private void TestPickupSystem()
        {
            Log.Info("[RoguelikeSystemIntegrationTest] 测试拾取系统");

            // 创建玩家实体
            var playerEntity = _testWorld.CreateEntity();
            playerEntity.AddComponent(MemoryPool.Acquire<StatsComponent>());
            playerEntity.AddComponent(MemoryPool.Acquire<TransformComponent>());
            
            var playerTransform = playerEntity.GetComponent<TransformComponent>();
            playerTransform.Position = Vector3.zero;

            // 创建拾取物实体
            var pickupEntity = _testWorld.CreateEntity();
            var pickupComponent = MemoryPool.Acquire<PickupComponent>();
            pickupComponent.Initialize(PickupComponent.PickupType.Experience, 50f, 2f, false, Vector3.one);
            pickupEntity.AddComponent(pickupComponent);
            
            var pickupTransform = pickupEntity.GetComponent<TransformComponent>();
            pickupTransform.Position = Vector3.one; // 距离玩家1单位，在拾取范围内

            // 运行一帧更新
            _testWorld.Update(0.016f);

            // 验证拾取效果
            var playerStats = playerEntity.GetComponent<StatsComponent>();
            if (playerStats.CurrentExp >= 50)
            {
                Log.Info("[RoguelikeSystemIntegrationTest] ✓ 拾取系统功能正常");
            }
            else
            {
                Log.Error("[RoguelikeSystemIntegrationTest] ✗ 拾取系统功能异常");
            }

            // 清理测试实体
            _testWorld.DestroyEntity(playerEntity.EntityId);
            _testWorld.DestroyEntity(pickupEntity.EntityId);
        }

        /// <summary>
        /// 测试属性系统。
        /// </summary>
        private void TestStatsSystem()
        {
            Log.Info("[RoguelikeSystemIntegrationTest] 测试属性系统");

            // 创建玩家实体
            var playerEntity = _testWorld.CreateEntity();
            var statsComponent = MemoryPool.Acquire<StatsComponent>();
            playerEntity.AddComponent(statsComponent);
            playerEntity.AddComponent(MemoryPool.Acquire<TransformComponent>());

            // 添加配置组件
            var configComponent = MemoryPool.Acquire<PlayerStatsConfigRefComponent>();
            configComponent.Initialize(1, 10f, 5f, 5f, 0.1f, 1);
            playerEntity.AddComponent(configComponent);

            // 添加足够经验触发升级
            statsComponent.AddExp(100);

            // 运行一帧更新
            _testWorld.Update(0.016f);

            // 验证升级效果
            if (statsComponent.Level > 1)
            {
                Log.Info("[RoguelikeSystemIntegrationTest] ✓ 属性系统升级功能正常");
            }
            else
            {
                Log.Error("[RoguelikeSystemIntegrationTest] ✗ 属性系统升级功能异常");
            }

            // 清理测试实体
            _testWorld.DestroyEntity(playerEntity.EntityId);
        }

        /// <summary>
        /// 测试系统优先级。
        /// </summary>
        private void TestSystemPriorities()
        {
            Log.Info("[RoguelikeSystemIntegrationTest] 测试系统优先级");

            // 验证系统优先级设置
            int pickupPriority = RoguelikeSystemOrderConfig.GetRoguelikeSystemPriority<PickupSystem>();
            int statsPriority = RoguelikeSystemOrderConfig.GetRoguelikeSystemPriority<RoguelikeStatsSystem>();

            if (pickupPriority == 410) // GrowthAndPickupPriority + PriorityOffset
            {
                Log.Info("[RoguelikeSystemIntegrationTest] ✓ PickupSystem 优先级设置正确");
            }
            else
            {
                Log.Error($"[RoguelikeSystemIntegrationTest] ✗ PickupSystem 优先级设置错误: {pickupPriority}");
            }

            if (statsPriority == 420) // GrowthAndPickupPriority + PriorityOffset * 2
            {
                Log.Info("[RoguelikeSystemIntegrationTest] ✓ RoguelikeStatsSystem 优先级设置正确");
            }
            else
            {
                Log.Error($"[RoguelikeSystemIntegrationTest] ✗ RoguelikeStatsSystem 优先级设置错误: {statsPriority}");
            }

            // 验证PickupSystem在RoguelikeStatsSystem之前执行
            if (pickupPriority < statsPriority)
            {
                Log.Info("[RoguelikeSystemIntegrationTest] ✓ 系统执行顺序正确");
            }
            else
            {
                Log.Error("[RoguelikeSystemIntegrationTest] ✗ 系统执行顺序错误");
            }
        }

        /// <summary>
        /// 清理测试环境。
        /// </summary>
        public void Cleanup()
        {
            if (_testWorld != null)
            {
                _testWorld.Cleanup();
                _testWorld = null;
            }

            _isInitialized = false;
            Log.Info("[RoguelikeSystemIntegrationTest] 测试环境清理完成");
        }
    }
}