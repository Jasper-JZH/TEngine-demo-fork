using System;
using TEngine;
using GameLogic.Entity;
using GameLogic.Entity.Roguelike.Components;
using GameLogic.Roguelike;

namespace GameLogic.Entity.Roguelike.Integration
{
    /// <summary>
    /// Roguelike实体事件桥接器。
    /// 负责Entity系统事件与现有Roguelike事件的桥接。
    /// </summary>
    public class RoguelikeEntityEventBridge : IDisposable
    {
        private EntityWorld _entityWorld;
        private bool _isInitialized;
        private bool _isDisposed;

        /// <summary>
        /// 是否已初始化。
        /// </summary>
        public bool IsInitialized => _isInitialized;

        /// <summary>
        /// 初始化事件桥接器。
        /// </summary>
        /// <param name="entityWorld">实体世界</param>
        public void Initialize(EntityWorld entityWorld)
        {
            if (_isInitialized)
            {
                Log.Warning("[RoguelikeEntityEventBridge] 事件桥接器已初始化，请先调用 Cleanup");
                return;
            }

            if (entityWorld == null)
            {
                Log.Error("[RoguelikeEntityEventBridge] EntityWorld为空，无法初始化事件桥接器");
                return;
            }

            _entityWorld = entityWorld;

            try
            {
                // 注册事件监听
                RegisterEventListeners();

                _isInitialized = true;
                Log.Info("[RoguelikeEntityEventBridge] 事件桥接器初始化完成");
            }
            catch (Exception ex)
            {
                Log.Error($"[RoguelikeEntityEventBridge] 初始化失败: {ex.Message}");
                Cleanup();
                throw;
            }
        }

        /// <summary>
        /// 注册事件监听。
        /// </summary>
        private void RegisterEventListeners()
        {
            // 监听实体创建事件
            // 注意：EntityWorld目前没有直接的事件系统，这里通过其他方式监听

            // 监听实体销毁事件
            // 注意：EntityWorld目前没有直接的事件系统，这里通过其他方式监听

            Log.Info("[RoguelikeEntityEventBridge] 事件监听注册完成");
        }

        /// <summary>
        /// 发送实体创建事件。
        /// </summary>
        /// <param name="entity">创建的实体</param>
        public void OnEntityCreated(IEntity entity)
        {
            if (!_isInitialized || entity == null)
            {
                return;
            }

            try
            {
                // 根据实体类型发送相应的事件
                if (entity.HasComponent<PlayerInputComponent>())
                {
                    // 玩家实体创建
                    ConvertAndSendPlayerEntityCreatedEvent(entity);
                }
                else if (entity.HasComponent<EnemyAIComponent>())
                {
                    // 敌人实体创建
                    ConvertAndSendEnemyEntityCreatedEvent(entity);
                }
                else if (entity.HasComponent<ProjectileComponent>())
                {
                    // 投射物实体创建
                    ConvertAndSendProjectileEntityCreatedEvent(entity);
                }
            }
            catch (Exception ex)
            {
                Log.Error($"[RoguelikeEntityEventBridge] 处理实体创建事件失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 发送实体销毁事件。
        /// </summary>
        /// <param name="entity">销毁的实体</param>
        public void OnEntityDestroyed(IEntity entity)
        {
            if (!_isInitialized || entity == null)
            {
                return;
            }

            try
            {
                // 根据实体类型发送相应的事件
                if (entity.HasComponent<PlayerInputComponent>())
                {
                    // 玩家实体销毁
                    ConvertAndSendPlayerEntityDestroyedEvent(entity);
                }
                else if (entity.HasComponent<EnemyAIComponent>())
                {
                    // 敌人实体销毁
                    ConvertAndSendEnemyEntityDestroyedEvent(entity);
                }
                else if (entity.HasComponent<ProjectileComponent>())
                {
                    // 投射物实体销毁
                    ConvertAndSendProjectileEntityDestroyedEvent(entity);
                }
            }
            catch (Exception ex)
            {
                Log.Error($"[RoguelikeEntityEventBridge] 处理实体销毁事件失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 发送实体伤害事件。
        /// </summary>
        /// <param name="sourceEntityId">源实体ID</param>
        /// <param name="targetEntityId">目标实体ID</param>
        /// <param name="damage">伤害值</param>
        public void OnEntityDamage(int sourceEntityId, int targetEntityId, float damage)
        {
            if (!_isInitialized)
            {
                return;
            }

            try
            {
                // 发送伤害事件
                GameEvent.Send(RoguelikeEventDefined.OnRoguelikeDamageDealt, sourceEntityId, targetEntityId, damage);
                GameEvent.Send(RoguelikeEventDefined.OnRoguelikeDamageTaken, targetEntityId, damage);

                Log.Debug($"[RoguelikeEntityEventBridge] 发送伤害事件: 源={sourceEntityId}, 目标={targetEntityId}, 伤害={damage}");
            }
            catch (Exception ex)
            {
                Log.Error($"[RoguelikeEntityEventBridge] 处理实体伤害事件失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 发送实体治疗事件。
        /// </summary>
        /// <param name="entityId">实体ID</param>
        /// <param name="healAmount">治疗量</param>
        public void OnEntityHeal(int entityId, int healAmount)
        {
            if (!_isInitialized)
            {
                return;
            }

            try
            {
                // 获取实体
                var entity = _entityWorld.GetEntity(entityId);
                if (entity == null || !entity.IsAlive)
                {
                    return;
                }

                // 检查是否是玩家实体
                if (entity.HasComponent<PlayerInputComponent>())
                {
                    // 获取生命值组件
                    var healthComponent = entity.GetComponent<HealthComponent>();
                    if (healthComponent != null)
                    {
                        // 发送玩家血量变化事件
                        GameEvent.Send(RoguelikeEventDefined.OnRoguelikePlayerHpChanged, 
                            healthComponent.CurrentHp, healthComponent.MaxHp);
                    }
                }

                Log.Debug($"[RoguelikeEntityEventBridge] 发送治疗事件: 实体={entityId}, 治疗量={healAmount}");
            }
            catch (Exception ex)
            {
                Log.Error($"[RoguelikeEntityEventBridge] 处理实体治疗事件失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 转换并发送玩家实体创建事件。
        /// </summary>
        /// <param name="entity">玩家实体</param>
        private void ConvertAndSendPlayerEntityCreatedEvent(IEntity entity)
        {
            // 这里可以发送玩家创建事件，如果需要的话
            Log.Debug($"[RoguelikeEntityEventBridge] 玩家实体创建: ID={entity.EntityId}");
        }

        /// <summary>
        /// 转换并发送玩家实体销毁事件。
        /// </summary>
        /// <param name="entity">玩家实体</param>
        private void ConvertAndSendPlayerEntityDestroyedEvent(IEntity entity)
        {
            // 发送玩家死亡事件
            GameEvent.Send(RoguelikeEventDefined.OnRoguelikePlayerDead);
            Log.Debug($"[RoguelikeEntityEventBridge] 玩家实体销毁: ID={entity.EntityId}");
        }

        /// <summary>
        /// 转换并发送敌人实体创建事件。
        /// </summary>
        /// <param name="entity">敌人实体</param>
        private void ConvertAndSendEnemyEntityCreatedEvent(IEntity entity)
        {
            // 发送敌人生成事件
            GameEvent.Send(RoguelikeEventDefined.OnRoguelikeEnemySpawn, entity.EntityId);
            Log.Debug($"[RoguelikeEntityEventBridge] 敌人实体创建: ID={entity.EntityId}");
        }

        /// <summary>
        /// 转换并发送敌人实体销毁事件。
        /// </summary>
        /// <param name="entity">敌人实体</param>
        private void ConvertAndSendEnemyEntityDestroyedEvent(IEntity entity)
        {
            // 发送敌人死亡事件
            // 注意：这里需要获取击杀者ID，可以从实体组件中获取
            int killerId = 0; // 默认值，实际应该从组件中获取
            GameEvent.Send(RoguelikeEventDefined.OnRoguelikeEnemyDead, entity.EntityId, killerId);
            Log.Debug($"[RoguelikeEntityEventBridge] 敌人实体销毁: ID={entity.EntityId}, 击杀者={killerId}");
        }

        /// <summary>
        /// 转换并发送投射物实体创建事件。
        /// </summary>
        /// <param name="entity">投射物实体</param>
        private void ConvertAndSendProjectileEntityCreatedEvent(IEntity entity)
        {
            // 获取投射物组件
            var projectileComponent = entity.GetComponent<ProjectileComponent>();
            if (projectileComponent != null)
            {
                // 发送投射物创建事件
                GameEvent.Send(RoguelikeEventDefined.OnRoguelikeProjectileCreated, entity.EntityId);
                Log.Debug($"[RoguelikeEntityEventBridge] 投射物实体创建: ID={entity.EntityId}, 拥有者={projectileComponent.OwnerId}");
            }
        }

        /// <summary>
        /// 转换并发送投射物实体销毁事件。
        /// </summary>
        /// <param name="entity">投射物实体</param>
        private void ConvertAndSendProjectileEntityDestroyedEvent(IEntity entity)
        {
            // 发送投射物销毁事件
            GameEvent.Send(RoguelikeEventDefined.OnRoguelikeProjectileDestroyed, entity.EntityId);
            Log.Debug($"[RoguelikeEntityEventBridge] 投射物实体销毁: ID={entity.EntityId}");
        }

        /// <summary>
        /// 发送投射物命中事件。
        /// </summary>
        /// <param name="projectileEntityId">投射物实体ID</param>
        /// <param name="targetEntityId">目标实体ID</param>
        /// <param name="damage">伤害值</param>
        public void OnProjectileHit(int projectileEntityId, int targetEntityId, float damage)
        {
            if (!_isInitialized)
            {
                return;
            }

            try
            {
                // 发送投射物命中事件
                GameEvent.Send(RoguelikeEventDefined.OnRoguelikeProjectileHit, projectileEntityId, targetEntityId, damage);
                Log.Debug($"[RoguelikeEntityEventBridge] 投射物命中: 投射物={projectileEntityId}, 目标={targetEntityId}, 伤害={damage}");
            }
            catch (Exception ex)
            {
                Log.Error($"[RoguelikeEntityEventBridge] 处理投射物命中事件失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 发送玩家血量变化事件。
        /// </summary>
        /// <param name="entityId">玩家实体ID</param>
        /// <param name="currentHp">当前血量</param>
        /// <param name="maxHp">最大血量</param>
        public void OnPlayerHealthChanged(int entityId, int currentHp, int maxHp)
        {
            if (!_isInitialized)
            {
                return;
            }

            try
            {
                // 发送玩家血量变化事件
                GameEvent.Send(RoguelikeEventDefined.OnRoguelikePlayerHpChanged, currentHp, maxHp);
                Log.Debug($"[RoguelikeEntityEventBridge] 玩家血量变化: 实体={entityId}, 当前血量={currentHp}, 最大血量={maxHp}");
            }
            catch (Exception ex)
            {
                Log.Error($"[RoguelikeEntityEventBridge] 处理玩家血量变化事件失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 清理事件桥接器。
        /// </summary>
        public void Cleanup()
        {
            if (!_isInitialized)
            {
                return;
            }

            try
            {
                // 注销事件监听
                // 注意：EntityWorld目前没有直接的事件系统，这里不需要注销

                _entityWorld = null;
                _isInitialized = false;
                Log.Info("[RoguelikeEntityEventBridge] 事件桥接器清理完成");
            }
            catch (Exception ex)
            {
                Log.Error($"[RoguelikeEntityEventBridge] 清理失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 释放资源。
        /// </summary>
        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            Cleanup();
            _isDisposed = true;
        }
    }
}