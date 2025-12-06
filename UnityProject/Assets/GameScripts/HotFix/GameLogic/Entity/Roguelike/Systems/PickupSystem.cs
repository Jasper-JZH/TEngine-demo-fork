using System.Collections.Generic;
using UnityEngine;
using TEngine;
using GameLogic.Entity.Roguelike.Components;
using GameLogic.Entity;
using GameLogic.Roguelike;

namespace GameLogic.Entity.Roguelike.Systems
{
    /// <summary>
    /// 拾取物系统。
    /// 处理拾取物检测和效果应用。
    /// </summary>
    public class PickupSystem : UpdateSystemBase
    {
        private readonly List<EntityBase> _pickupEntities = new List<EntityBase>();
        private readonly List<EntityBase> _playerEntities = new List<EntityBase>();

        /// <summary>
        /// 系统优先级，数值越小越先执行。
        /// 设置为70，确保在碰撞与命中阶段之后执行。
        /// </summary>
        public override int Priority => 70;

        /// <summary>
        /// 每帧更新。
        /// </summary>
        /// <param name="deltaTime">帧时间间隔</param>
        public override void Update(float deltaTime)
        {
            if (World == null) return;

            // 清空列表
            _pickupEntities.Clear();
            _playerEntities.Clear();

            // 获取所有具有PickupComponent、TransformComponent和LifetimeComponent的拾取物实体
            foreach (var entity in World.GetAllEntities())
            {
                if (!entity.IsAlive) continue;

                if (entity.HasComponent<PickupComponent>() && 
                    entity.HasComponent<TransformComponent>())
                {
                    _pickupEntities.Add(entity as EntityBase);
                }

                // 获取玩家实体（具有StatsComponent和TransformComponent）
                if (entity.HasComponent<StatsComponent>() && 
                    entity.HasComponent<TransformComponent>())
                {
                    _playerEntities.Add(entity as EntityBase);
                }
            }

            // 处理拾取逻辑
            ProcessPickups(deltaTime);
        }

        /// <summary>
        /// 处理拾取逻辑。
        /// </summary>
        /// <param name="deltaTime">帧时间间隔</param>
        private void ProcessPickups(float deltaTime)
        {
            // 如果没有玩家或拾取物，直接返回
            if (_playerEntities.Count == 0 || _pickupEntities.Count == 0) return;

            // 对每个玩家，检查与所有拾取物的距离
            foreach (var playerEntity in _playerEntities)
            {
                var playerTransform = playerEntity.GetComponent<TransformComponent>();
                var playerStats = playerEntity.GetComponent<StatsComponent>();
                
                if (playerTransform == null || playerStats == null) continue;

                foreach (var pickupEntity in _pickupEntities)
                {
                    var pickupComponent = pickupEntity.GetComponent<PickupComponent>();
                    var pickupTransform = pickupEntity.GetComponent<TransformComponent>();
                    
                    if (pickupComponent == null || pickupTransform == null) continue;

                    // 检查是否在拾取范围内
                    if (pickupComponent.IsInRange2D(playerTransform.Position))
                    {
                        // 应用拾取效果
                        ApplyPickupEffect(playerEntity, pickupEntity, pickupComponent);
                        
                        // 标记拾取物为已拾取状态（通过移除LifetimeComponent或设置过期）
                        MarkPickupAsCollected(pickupEntity);
                    }
                }
            }
        }

        /// <summary>
        /// 应用拾取效果。
        /// </summary>
        /// <param name="playerEntity">玩家实体</param>
        /// <param name="pickupEntity">拾取物实体</param>
        /// <param name="pickupComponent">拾取物组件</param>
        private void ApplyPickupEffect(EntityBase playerEntity, EntityBase pickupEntity, PickupComponent pickupComponent)
        {
            var playerStats = playerEntity.GetComponent<StatsComponent>();
            if (playerStats == null) return;

            float pickupValue = pickupComponent.GetValue();
            PickupComponent.PickupType pickupType = pickupComponent.GetPickupType();

            switch (pickupType)
            {
                case PickupComponent.PickupType.Experience:
                    // 增加经验值
                    bool leveledUp = playerStats.AddExp((int)pickupValue);
                    if (leveledUp)
                    {
                        // 发送升级事件
                        GameEvent.Send(RoguelikeEventDefined.OnRoguelikePlayerLevelUp, playerStats.Level);
                        Log.Info($"[PickupSystem] 玩家升级到等级 {playerStats.Level}");
                    }
                    
                    // 发送经验变化事件
                    GameEvent.Send(RoguelikeEventDefined.OnRoguelikePlayerExpChanged, (int)pickupValue);
                    Log.Info($"[PickupSystem] 玩家获得经验值: {pickupValue}");
                    break;

                case PickupComponent.PickupType.Health:
                    // 治疗效果（这里简化处理，实际应该通过HealthComponent）
                    // 暂时通过日志记录，实际实现需要与HealthComponent集成
                    Log.Info($"[PickupSystem] 玩家获得治疗: {pickupValue}");
                    // TODO: 与HealthComponent集成，实现实际的治疗效果
                    break;

                case PickupComponent.PickupType.PowerUp:
                    // 能量提升，增加攻击力
                    playerStats.Attack += pickupValue;
                    Log.Info($"[PickupSystem] 玩家攻击力增加: {pickupValue}, 当前攻击力: {playerStats.Attack}");
                    break;

                case PickupComponent.PickupType.Shield:
                    // 护盾效果，增加防御力
                    playerStats.Defense += pickupValue;
                    Log.Info($"[PickupSystem] 玩家防御力增加: {pickupValue}, 当前防御力: {playerStats.Defense}");
                    break;

                case PickupComponent.PickupType.Gold:
                    // 金币效果（暂时通过日志记录）
                    Log.Info($"[PickupSystem] 玩家获得金币: {pickupValue}");
                    // TODO: 与金币系统集成
                    break;
            }

            // 发送拾取事件（如果需要的话）
            // GameEvent.Send(RoguelikeEventDefined.OnRoguelikePickupCollected, pickupType, pickupValue);
        }

        /// <summary>
        /// 标记拾取物为已拾取状态。
        /// </summary>
        /// <param name="pickupEntity">拾取物实体</param>
        private void MarkPickupAsCollected(EntityBase pickupEntity)
        {
            // 方法1：如果有LifetimeComponent，直接设置为过期
            if (pickupEntity.TryGetComponent<LifetimeComponent>(out var lifetimeComponent))
            {
                lifetimeComponent.SetLifetime(0f);
            }
            else
            {
                // 方法2：添加一个过期的LifetimeComponent
                var newLifetimeComponent = MemoryPool.Acquire<LifetimeComponent>();
                newLifetimeComponent.SetLifetime(0f);
                pickupEntity.AddComponent(newLifetimeComponent);
            }

            Log.Debug($"[PickupSystem] 拾取物已标记为已收集: 实体ID={pickupEntity.EntityId}");
        }

        /// <summary>
        /// 清理系统资源。
        /// </summary>
        public override void Cleanup()
        {
            _pickupEntities.Clear();
            _playerEntities.Clear();
            base.Cleanup();
        }
    }
}