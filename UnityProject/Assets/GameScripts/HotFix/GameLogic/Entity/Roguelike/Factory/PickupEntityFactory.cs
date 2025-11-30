using System;
using UnityEngine;
using TEngine;
using GameLogic.Entity;
using GameLogic.Entity.Roguelike.Components;
using GameLogic.Entity.Core.Systems;

namespace GameLogic.Entity.Roguelike.Factory
{
    /// <summary>
    /// 拾取物实体工厂。
    /// 专门用于创建拾取物实体，与RoguelikeEntityFactory和ObjectModule集成。
    /// </summary>
    public static class PickupEntityFactory
    {
        /// <summary>
        /// 默认拾取范围。
        /// </summary>
        private const float DefaultPickupRange = 1.5f;
        
        /// <summary>
        /// 默认拾取物生命周期。
        /// </summary>
        private const float DefaultLifetime = 30f;

        /// <summary>
        /// 创建拾取物实体。
        /// </summary>
        /// <param name="world">实体世界</param>
        /// <param name="pickupType">拾取物类型</param>
        /// <param name="value">数值</param>
        /// <param name="position">位置</param>
        /// <param name="pickupRange">拾取范围，使用默认值如果为负数</param>
        /// <param name="autoPickup">是否自动拾取</param>
        /// <param name="lifetime">生命周期，使用默认值如果为负数</param>
        /// <returns>拾取物实体</returns>
        public static EntityBase CreatePickup(EntityWorld world, PickupComponent.PickupType pickupType, 
            float value, Vector3 position, float pickupRange = -1f, bool autoPickup = false, float lifetime = -1f)
        {
            if (world == null)
            {
                Log.Error("[PickupEntityFactory] EntityWorld为空，无法创建拾取物实体");
                return null;
            }

            // 使用默认值
            if (pickupRange < 0f)
            {
                pickupRange = DefaultPickupRange;
            }
            
            if (lifetime < 0f)
            {
                lifetime = DefaultLifetime;
            }

            var entity = world.CreateEntity();

            // 添加变换组件
            var transform = MemoryPool.Acquire<TransformComponent>();
            transform.Position = position;
            entity.AddComponent(transform);

            // 添加拾取物组件
            var pickup = MemoryPool.Acquire<PickupComponent>();
            pickup.Initialize(pickupType, value, pickupRange, autoPickup, position);
            entity.AddComponent(pickup);

            // 添加生命周期组件
            var lifetimeComponent = MemoryPool.Acquire<LifetimeComponent>();
            lifetimeComponent.SetLifetime(lifetime);
            entity.AddComponent(lifetimeComponent);

            // 添加Roguelike角色组件
            var actor = MemoryPool.Acquire<RoguelikeActorComponent>();
            actor.ActorType = RoguelikeActorType.Pickup;
            entity.AddComponent(actor);

            // 发送实体创建事件
            GameEvent.Send(EntityEventDefined.OnEntityCreated, entity.EntityId);

            Log.Debug($"[PickupEntityFactory] 创建拾取物实体: 类型={pickupType}, 数值={value}, 位置={position}");

            return (EntityBase)entity;
        }

        /// <summary>
        /// 创建经验拾取物。
        /// </summary>
        /// <param name="world">实体世界</param>
        /// <param name="expValue">经验值</param>
        /// <param name="position">位置</param>
        /// <param name="pickupRange">拾取范围</param>
        /// <param name="autoPickup">是否自动拾取</param>
        /// <returns>经验拾取物实体</returns>
        public static EntityBase CreateExperiencePickup(EntityWorld world, int expValue, Vector3 position, 
            float pickupRange = -1f, bool autoPickup = false)
        {
            return CreatePickup(world, PickupComponent.PickupType.Experience, expValue, position, pickupRange, autoPickup);
        }

        /// <summary>
        /// 创建金币拾取物。
        /// </summary>
        /// <param name="world">实体世界</param>
        /// <param name="goldValue">金币值</param>
        /// <param name="position">位置</param>
        /// <param name="pickupRange">拾取范围</param>
        /// <param name="autoPickup">是否自动拾取</param>
        /// <returns>金币拾取物实体</returns>
        public static EntityBase CreateGoldPickup(EntityWorld world, int goldValue, Vector3 position, 
            float pickupRange = -1f, bool autoPickup = false)
        {
            return CreatePickup(world, PickupComponent.PickupType.Gold, goldValue, position, pickupRange, autoPickup);
        }

        /// <summary>
        /// 创建治疗拾取物。
        /// </summary>
        /// <param name="world">实体世界</param>
        /// <param name="healAmount">治疗量</param>
        /// <param name="position">位置</param>
        /// <param name="pickupRange">拾取范围</param>
        /// <param name="autoPickup">是否自动拾取</param>
        /// <returns>治疗拾取物实体</returns>
        public static EntityBase CreateHealthPickup(EntityWorld world, float healAmount, Vector3 position, 
            float pickupRange = -1f, bool autoPickup = false)
        {
            return CreatePickup(world, PickupComponent.PickupType.Health, healAmount, position, pickupRange, autoPickup);
        }

        /// <summary>
        /// 创建能量提升拾取物。
        /// </summary>
        /// <param name="world">实体世界</param>
        /// <param name="powerUpAmount">能量提升量</param>
        /// <param name="position">位置</param>
        /// <param name="pickupRange">拾取范围</param>
        /// <param name="autoPickup">是否自动拾取</param>
        /// <returns>能量提升拾取物实体</returns>
        public static EntityBase CreatePowerUpPickup(EntityWorld world, float powerUpAmount, Vector3 position, 
            float pickupRange = -1f, bool autoPickup = false)
        {
            return CreatePickup(world, PickupComponent.PickupType.PowerUp, powerUpAmount, position, pickupRange, autoPickup);
        }

        /// <summary>
        /// 创建护盾拾取物。
        /// </summary>
        /// <param name="world">实体世界</param>
        /// <param name="shieldAmount">护盾量</param>
        /// <param name="position">位置</param>
        /// <param name="pickupRange">拾取范围</param>
        /// <param name="autoPickup">是否自动拾取</param>
        /// <returns>护盾拾取物实体</returns>
        public static EntityBase CreateShieldPickup(EntityWorld world, float shieldAmount, Vector3 position, 
            float pickupRange = -1f, bool autoPickup = false)
        {
            return CreatePickup(world, PickupComponent.PickupType.Shield, shieldAmount, position, pickupRange, autoPickup);
        }

        /// <summary>
        /// 创建随机拾取物。
        /// </summary>
        /// <param name="world">实体世界</param>
        /// <param name="position">位置</param>
        /// <param name="minValue">最小数值</param>
        /// <param name="maxValue">最大数值</param>
        /// <param name="pickupRange">拾取范围</param>
        /// <param name="autoPickup">是否自动拾取</param>
        /// <returns>随机拾取物实体</returns>
        public static EntityBase CreateRandomPickup(EntityWorld world, Vector3 position, 
            float minValue = 10f, float maxValue = 50f, float pickupRange = -1f, bool autoPickup = false)
        {
            // 随机选择拾取物类型
            var pickupTypes = new[]
            {
                PickupComponent.PickupType.Experience,
                PickupComponent.PickupType.Gold,
                PickupComponent.PickupType.Health,
                PickupComponent.PickupType.PowerUp,
                PickupComponent.PickupType.Shield
            };

            var randomType = pickupTypes[UnityEngine.Random.Range(0, pickupTypes.Length)];
            var randomValue = UnityEngine.Random.Range(minValue, maxValue);

            return CreatePickup(world, randomType, randomValue, position, pickupRange, autoPickup);
        }

        /// <summary>
        /// 根据敌人配置创建拾取物。
        /// </summary>
        /// <param name="world">实体世界</param>
        /// <param name="enemyPosition">敌人位置</param>
        /// <param name="enemyLevel">敌人等级</param>
        /// <param name="dropChance">掉落概率（0-1）</param>
        /// <returns>拾取物实体，如果没有掉落则返回null</returns>
        public static EntityBase CreatePickupFromEnemy(EntityWorld world, Vector3 enemyPosition, 
            int enemyLevel = 1, float dropChance = 0.5f)
        {
            // 检查是否掉落
            if (UnityEngine.Random.value > dropChance)
            {
                return null;
            }

            // 根据敌人等级计算拾取物数值
            float baseValue = 10f + enemyLevel * 5f;
            float variance = baseValue * 0.5f;
            float value = baseValue + UnityEngine.Random.Range(-variance, variance);

            // 偏移位置，避免与敌人尸体重叠
            Vector3 pickupPosition = enemyPosition + new Vector3(
                UnityEngine.Random.Range(-0.5f, 0.5f),
                0f,
                UnityEngine.Random.Range(-0.5f, 0.5f)
            );

            // 根据概率决定拾取物类型
            float random = UnityEngine.Random.value;
            PickupComponent.PickupType pickupType;

            if (random < 0.4f) // 40% 概率掉落经验
            {
                pickupType = PickupComponent.PickupType.Experience;
            }
            else if (random < 0.7f) // 30% 概率掉落金币
            {
                pickupType = PickupComponent.PickupType.Gold;
            }
            else if (random < 0.85f) // 15% 概率掉落治疗
            {
                pickupType = PickupComponent.PickupType.Health;
            }
            else if (random < 0.95f) // 10% 概率掉落能量提升
            {
                pickupType = PickupComponent.PickupType.PowerUp;
            }
            else // 5% 概率掉落护盾
            {
                pickupType = PickupComponent.PickupType.Shield;
            }

            return CreatePickup(world, pickupType, value, pickupPosition);
        }

        /// <summary>
        /// 创建拾取物GameObject并绑定到实体。
        /// </summary>
        /// <param name="entity">拾取物实体</param>
        /// <param name="pickupType">拾取物类型</param>
        /// <param name="parent">父Transform</param>
        /// <returns>创建的GameObject</returns>
        public static GameObject CreatePickupGameObject(EntityBase entity, PickupComponent.PickupType pickupType, Transform parent = null)
        {
            if (entity == null)
            {
                Log.Error("[PickupEntityFactory] 实体为空，无法创建GameObject");
                return null;
            }

            // 根据拾取物类型创建不同的GameObject
            GameObject go = null;
            Color pickupColor = Color.white;

            switch (pickupType)
            {
                case PickupComponent.PickupType.Experience:
                    go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    pickupColor = Color.cyan;
                    break;
                case PickupComponent.PickupType.Gold:
                    go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    pickupColor = Color.yellow;
                    break;
                case PickupComponent.PickupType.Health:
                    go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                    pickupColor = Color.red;
                    break;
                case PickupComponent.PickupType.PowerUp:
                    go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    pickupColor = Color.magenta;
                    break;
                case PickupComponent.PickupType.Shield:
                    go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    pickupColor = Color.blue;
                    break;
            }

            if (go != null)
            {
                // 设置GameObject属性
                go.name = $"Pickup_{pickupType}_{entity.EntityId}";
                go.transform.SetParent(parent);
                
                // 设置颜色
                var renderer = go.GetComponent<Renderer>();
                if (renderer != null)
                {
                    renderer.material.color = pickupColor;
                }

                // 设置大小
                go.transform.localScale = Vector3.one * 0.5f;

                // 绑定到实体
                RoguelikeEntityFactory.BindGameObject(entity, go);

                Log.Debug($"[PickupEntityFactory] 创建拾取物GameObject: 类型={pickupType}, 实体ID={entity.EntityId}");
            }

            return go;
        }

        /// <summary>
        /// 批量创建拾取物。
        /// </summary>
        /// <param name="world">实体世界</param>
        /// <param name="pickupConfigs">拾取物配置数组</param>
        /// <returns>创建的拾取物实体数组</returns>
        public static EntityBase[] CreatePickups(EntityWorld world, PickupConfig[] pickupConfigs)
        {
            if (pickupConfigs == null || pickupConfigs.Length == 0)
            {
                Log.Warning("[PickupEntityFactory] 拾取物配置数组为空");
                return new EntityBase[0];
            }

            var entities = new EntityBase[pickupConfigs.Length];

            for (int i = 0; i < pickupConfigs.Length; i++)
            {
                var config = pickupConfigs[i];
                entities[i] = CreatePickup(world, config.Type, config.Value, config.Position, 
                    config.PickupRange, config.AutoPickup, config.Lifetime);
            }

            Log.Info($"[PickupEntityFactory] 批量创建拾取物完成，数量: {entities.Length}");
            return entities;
        }
    }

    /// <summary>
    /// 拾取物配置结构。
    /// 用于批量创建拾取物。
    /// </summary>
    [Serializable]
    public struct PickupConfig
    {
        public PickupComponent.PickupType Type;
        public float Value;
        public Vector3 Position;
        public float PickupRange;
        public bool AutoPickup;
        public float Lifetime;

        /// <summary>
        /// 构造函数。
        /// </summary>
        /// <param name="type">拾取物类型</param>
        /// <param name="value">数值</param>
        /// <param name="position">位置</param>
        /// <param name="pickupRange">拾取范围</param>
        /// <param name="autoPickup">是否自动拾取</param>
        /// <param name="lifetime">生命周期</param>
        public PickupConfig(PickupComponent.PickupType type, float value, Vector3 position, 
            float pickupRange = -1f, bool autoPickup = false, float lifetime = -1f)
        {
            Type = type;
            Value = value;
            Position = position;
            PickupRange = pickupRange;
            AutoPickup = autoPickup;
            Lifetime = lifetime;
        }
    }
}