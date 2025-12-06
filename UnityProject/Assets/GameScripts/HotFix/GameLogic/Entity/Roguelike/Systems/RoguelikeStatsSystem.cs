using System.Collections.Generic;
using TEngine;
using GameLogic.Entity.Roguelike.Components;
using GameLogic.Entity;
using GameLogic.Roguelike;

namespace GameLogic.Entity.Roguelike.Systems
{
    /// <summary>
    /// Roguelike属性系统。
    /// 处理属性成长和升级逻辑。
    /// </summary>
    public class RoguelikeStatsSystem : UpdateSystemBase
    {
        private readonly List<EntityBase> _playerEntities = new List<EntityBase>();

        /// <summary>
        /// 系统优先级，数值越小越先执行。
        /// 设置为80，确保在PickupSystem之后执行。
        /// </summary>
        public override int Priority => 80;

        /// <summary>
        /// 初始化系统。
        /// </summary>
        /// <param name="world">所属的实体世界</param>
        public override void Initialize(EntityWorld world)
        {
            base.Initialize(world);
            
            // 监听经验变化事件
            GameEvent.AddEventListener<int>(RoguelikeEventDefined.OnRoguelikePlayerExpChanged, OnExpChanged);
            
            Log.Info($"[RoguelikeStatsSystem] 系统初始化完成，已注册事件监听");
        }

        /// <summary>
        /// 每帧更新。
        /// </summary>
        /// <param name="deltaTime">帧时间间隔</param>
        public override void Update(float deltaTime)
        {
            if (World == null) return;

            // 清空列表
            _playerEntities.Clear();

            // 获取所有具有StatsComponent的玩家实体
            foreach (var entity in World.GetAllEntities())
            {
                if (!entity.IsAlive) continue;
                
                if (entity.HasComponent<StatsComponent>())
                {
                    _playerEntities.Add(entity as EntityBase);
                }
            }

            // 处理玩家属性逻辑
            ProcessPlayerStats();
        }

        /// <summary>
        /// 处理玩家属性逻辑。
        /// </summary>
        private void ProcessPlayerStats()
        {
            foreach (var playerEntity in _playerEntities)
            {
                var statsComponent = playerEntity.GetComponent<StatsComponent>();
                var playerStatsConfig = playerEntity.GetComponent<PlayerStatsConfigRefComponent>();
                
                if (statsComponent == null) continue;

                // 如果有配置组件，根据配置更新属性
                if (playerStatsConfig != null)
                {
                    UpdateStatsFromConfig(statsComponent, playerStatsConfig);
                }

                // 检查升级条件
                CheckLevelUp(playerEntity, statsComponent);
            }
        }

        /// <summary>
        /// 根据配置更新属性。
        /// </summary>
        /// <param name="statsComponent">属性组件</param>
        /// <param name="playerStatsConfig">玩家属性配置组件</param>
        private void UpdateStatsFromConfig(StatsComponent statsComponent, PlayerStatsConfigRefComponent playerStatsConfig)
        {
            // 获取当前等级应该有的属性
            var configStats = playerStatsConfig.GetCurrentStats();
            
            // 更新属性（这里只更新基础属性，不覆盖临时增益）
            statsComponent.Attack = configStats.attack;
            statsComponent.Defense = configStats.defense;
            
            // 移动速度通过倍率更新
            // 注意：MoveComponent中的速度需要单独处理，这里只更新倍率
            statsComponent.MoveSpeedMultiplier = configStats.moveSpeed / 5f; // 假设基础速度为5
        }

        /// <summary>
        /// 检查升级条件。
        /// </summary>
        /// <param name="playerEntity">玩家实体</param>
        /// <param name="statsComponent">属性组件</param>
        private void CheckLevelUp(EntityBase playerEntity, StatsComponent statsComponent)
        {
            // 检查是否满足升级条件
            if (statsComponent.CheckLevelUp())
            {
                // 升级处理
                OnPlayerLevelUp(playerEntity, statsComponent);
            }
        }

        /// <summary>
        /// 处理玩家升级。
        /// </summary>
        /// <param name="playerEntity">玩家实体</param>
        /// <param name="statsComponent">属性组件</param>
        private void OnPlayerLevelUp(EntityBase playerEntity, StatsComponent statsComponent)
        {
            int newLevel = statsComponent.Level;
            
            // 如果有配置组件，根据配置重新计算属性
            if (playerEntity.TryGetComponent<PlayerStatsConfigRefComponent>(out var playerStatsConfig))
            {
                // 更新配置组件的当前等级
                playerStatsConfig.SetCurrentLevel(newLevel);
                
                var configStats = playerStatsConfig.GetStatsByLevel(newLevel);
                statsComponent.Attack = configStats.attack;
                statsComponent.Defense = configStats.defense;
                statsComponent.MoveSpeedMultiplier = configStats.moveSpeed / 5f; // 假设基础速度为5
                
                // 更新 HealthComponent 的 MaxHp（升级时增加最大生命值）
                if (playerEntity.TryGetComponent<HealthComponent>(out var healthComponent))
                {
                    // 计算新的最大生命值：基础100 + 每级增加20
                    int newMaxHp = 100 + (newLevel - 1) * 20;
                    int hpIncrease = newMaxHp - healthComponent.MaxHp;
                    
                    healthComponent.MaxHp = newMaxHp;
                    // 升级时恢复增加的生命值（不强行回满血）
                    if (hpIncrease > 0)
                    {
                        healthComponent.CurrentHp = System.Math.Min(healthComponent.CurrentHp + hpIncrease, newMaxHp);
                    }
                    
                    // 发送生命值变化事件
                    GameEvent.Send(RoguelikeEventDefined.OnRoguelikePlayerHpChanged,
                        healthComponent.CurrentHp, healthComponent.MaxHp);
                }
                
                // 更新 MoveComponent 的速度
                if (playerEntity.TryGetComponent<MoveComponent>(out var moveComponent))
                {
                    moveComponent.Speed = configStats.moveSpeed;
                }
                
                // 更新 CombatComponent 的攻击力和防御力
                if (playerEntity.TryGetComponent<CombatComponent>(out var combatComponent))
                {
                    combatComponent.BaseAttack = configStats.attack;
                    combatComponent.BaseDefense = configStats.defense;
                }
                
                Log.Info($"[RoguelikeStatsSystem] 玩家升级到等级 {newLevel}，属性已根据配置更新: " +
                    $"Attack={configStats.attack:F1}, Defense={configStats.defense:F1}, MoveSpeed={configStats.moveSpeed:F1}");
            }
            
            // 发送升级事件
            GameEvent.Send(RoguelikeEventDefined.OnRoguelikePlayerLevelUp, newLevel);
            
            Log.Info($"[RoguelikeStatsSystem] 玩家升级事件已发送，新等级: {newLevel}");
        }

        /// <summary>
        /// 处理经验变化事件。
        /// </summary>
        /// <param name="expValue">经验值</param>
        private void OnExpChanged(int expValue)
        {
            // 这个方法主要用于监听外部经验变化事件
            // 实际的升级处理在Update中进行
            Log.Debug($"[RoguelikeStatsSystem] 收到经验变化事件: {expValue}");
        }

        /// <summary>
        /// 应用升级效果。
        /// </summary>
        /// <param name="playerEntity">玩家实体</param>
        /// <param name="statsComponent">属性组件</param>
        private void ApplyLevelUpEffects(EntityBase playerEntity, StatsComponent statsComponent)
        {
            // 这里可以添加升级时的特殊效果
            // 例如：恢复生命值、添加临时增益等
            
            // 发送升级特效事件（如果有UI监听）
            GameEvent.Send(RoguelikeEventDefined.OnRoguelikeLevelUp, statsComponent.Level);
            
            Log.Info($"[RoguelikeStatsSystem] 应用升级效果，当前等级: {statsComponent.Level}");
        }

        /// <summary>
        /// 清理系统资源。
        /// </summary>
        public override void Cleanup()
        {
            // 移除事件监听
            GameEvent.RemoveEventListener<int>(RoguelikeEventDefined.OnRoguelikePlayerExpChanged, OnExpChanged);
            
            _playerEntities.Clear();
            base.Cleanup();
            
            Log.Info($"[RoguelikeStatsSystem] 系统清理完成");
        }
    }
}