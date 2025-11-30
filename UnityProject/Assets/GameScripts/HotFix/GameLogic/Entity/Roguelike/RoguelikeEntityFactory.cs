using TEngine;
using UnityEngine;

namespace GameLogic.Entity.Roguelike
{
    /// <summary>
    /// Roguelike 实体工厂。
    /// 提供创建各种 Roguelike 实体的便捷方法。
    /// </summary>
    public static class RoguelikeEntityFactory
    {
        /// <summary>
        /// 玩家阵营ID。
        /// </summary>
        public const int PlayerFactionId = 1;

        /// <summary>
        /// 敌人阵营ID。
        /// </summary>
        public const int EnemyFactionId = 2;

        /// <summary>
        /// 创建玩家实体。
        /// </summary>
        /// <param name="world">实体世界</param>
        /// <param name="position">初始位置</param>
        /// <param name="maxHealth">最大生命值</param>
        /// <param name="attack">攻击力</param>
        /// <param name="defense">防御力</param>
        /// <param name="moveSpeed">移动速度</param>
        /// <returns>玩家实体</returns>
        public static EntityBase CreatePlayer(EntityWorld world, Vector3 position, 
            float maxHealth = 100f, float attack = 10f, float defense = 5f, float moveSpeed = 5f)
        {
            var entity = world.CreateEntity();

            // 添加变换组件
            var transform = entity.AddComponent<TransformComponent>();
            transform.Position = position;

            // 添加移动组件
            var move = entity.AddComponent<MoveComponent>();
            move.Speed = moveSpeed;

            // 添加生命值组件
            var health = entity.AddComponent<HealthComponent>();
            health.SetMaxHealth(maxHealth);

            // 添加战斗组件
            var combat = entity.AddComponent<CombatComponent>();
            combat.BaseAttack = attack;
            combat.BaseDefense = defense;
            combat.AttackRange = 1.5f;
            combat.AttackInterval = 0.5f;

            // 添加 Roguelike 角色组件
            var actor = entity.AddComponent<RoguelikeActorComponent>();
            actor.ActorType = RoguelikeActorType.Player;
            actor.FactionId = PlayerFactionId;
            actor.Level = 1;

            // 发送实体创建事件
            GameEvent.Send(EntityEventDefined.OnEntityCreated, entity.EntityId);

            return entity;
        }

        /// <summary>
        /// 创建敌人实体。
        /// </summary>
        /// <param name="world">实体世界</param>
        /// <param name="configId">配置ID</param>
        /// <param name="position">初始位置</param>
        /// <param name="maxHealth">最大生命值</param>
        /// <param name="attack">攻击力</param>
        /// <param name="defense">防御力</param>
        /// <param name="moveSpeed">移动速度</param>
        /// <returns>敌人实体</returns>
        public static EntityBase CreateEnemy(EntityWorld world, int configId, Vector3 position,
            float maxHealth = 50f, float attack = 5f, float defense = 2f, float moveSpeed = 3f)
        {
            var entity = world.CreateEntity();

            // 添加变换组件
            var transform = entity.AddComponent<TransformComponent>();
            transform.Position = position;

            // 添加移动组件
            var move = entity.AddComponent<MoveComponent>();
            move.Speed = moveSpeed;

            // 添加生命值组件
            var health = entity.AddComponent<HealthComponent>();
            health.SetMaxHealth(maxHealth);

            // 添加战斗组件
            var combat = entity.AddComponent<CombatComponent>();
            combat.BaseAttack = attack;
            combat.BaseDefense = defense;
            combat.AttackRange = 1.0f;
            combat.AttackInterval = 1.0f;

            // 添加 Roguelike 角色组件
            var actor = entity.AddComponent<RoguelikeActorComponent>();
            actor.ActorType = RoguelikeActorType.Enemy;
            actor.ConfigId = configId;
            actor.FactionId = EnemyFactionId;

            // 发送实体创建事件
            GameEvent.Send(EntityEventDefined.OnEntityCreated, entity.EntityId);

            return entity;
        }

        /// <summary>
        /// 创建投射物实体。
        /// </summary>
        /// <param name="world">实体世界</param>
        /// <param name="ownerId">发射者实体ID</param>
        /// <param name="position">初始位置</param>
        /// <param name="direction">飞行方向</param>
        /// <param name="damage">伤害值</param>
        /// <param name="speed">飞行速度</param>
        /// <param name="lifetime">存活时间</param>
        /// <param name="type">投射物类型</param>
        /// <returns>投射物实体</returns>
        public static EntityBase CreateProjectile(EntityWorld world, int ownerId, Vector3 position,
            Vector3 direction, float damage, float speed = 15f, float lifetime = 3f,
            ProjectileType type = ProjectileType.Linear)
        {
            var entity = world.CreateEntity();

            // 添加变换组件
            var transform = entity.AddComponent<TransformComponent>();
            transform.Position = position;
            if (direction.sqrMagnitude > 0.01f)
            {
                transform.Rotation = Quaternion.LookRotation(direction);
            }

            // 添加移动组件
            var move = entity.AddComponent<MoveComponent>();
            move.Speed = speed;
            move.Velocity = direction.normalized * speed;

            // 添加生命周期组件
            var lifetimeComp = entity.AddComponent<LifetimeComponent>();
            lifetimeComp.SetLifetime(lifetime);

            // 添加投射物组件
            var projectile = entity.AddComponent<ProjectileComponent>();
            projectile.Type = type;
            projectile.OwnerId = ownerId;
            projectile.Damage = damage;
            projectile.Speed = speed;
            projectile.Direction = direction.normalized;

            // 添加 Roguelike 角色组件
            var actor = entity.AddComponent<RoguelikeActorComponent>();
            actor.ActorType = RoguelikeActorType.Projectile;

            // 继承发射者的阵营
            var owner = world.GetEntity(ownerId);
            if (owner != null)
            {
                var ownerActor = owner.GetComponent<RoguelikeActorComponent>();
                if (ownerActor != null)
                {
                    actor.FactionId = ownerActor.FactionId;
                }
            }

            // 发送投射物发射事件
            GameEvent.Send(RoguelikeProjectileEventDefined.OnProjectileFired, entity.EntityId, ownerId);

            return entity;
        }

        /// <summary>
        /// 创建追踪投射物实体。
        /// </summary>
        /// <param name="world">实体世界</param>
        /// <param name="ownerId">发射者实体ID</param>
        /// <param name="targetId">目标实体ID</param>
        /// <param name="position">初始位置</param>
        /// <param name="damage">伤害值</param>
        /// <param name="speed">飞行速度</param>
        /// <param name="lifetime">存活时间</param>
        /// <param name="turnSpeed">转向速度（度/秒）</param>
        /// <returns>追踪投射物实体</returns>
        public static EntityBase CreateHomingProjectile(EntityWorld world, int ownerId, int targetId,
            Vector3 position, float damage, float speed = 10f, float lifetime = 5f, float turnSpeed = 180f)
        {
            var target = world.GetEntity(targetId);
            Vector3 direction = Vector3.forward;

            if (target != null)
            {
                var targetTransform = target.GetComponent<TransformComponent>();
                if (targetTransform != null)
                {
                    direction = (targetTransform.Position - position).normalized;
                }
            }

            var entity = CreateProjectile(world, ownerId, position, direction, damage, speed, lifetime, ProjectileType.Homing);

            // 设置追踪参数
            var projectile = entity.GetComponent<ProjectileComponent>();
            if (projectile != null)
            {
                projectile.TargetId = targetId;
                projectile.HomingTurnSpeed = turnSpeed;
            }

            return entity;
        }

        /// <summary>
        /// 创建穿透投射物实体。
        /// </summary>
        /// <param name="world">实体世界</param>
        /// <param name="ownerId">发射者实体ID</param>
        /// <param name="position">初始位置</param>
        /// <param name="direction">飞行方向</param>
        /// <param name="damage">伤害值</param>
        /// <param name="maxPierceCount">最大穿透次数</param>
        /// <param name="speed">飞行速度</param>
        /// <param name="lifetime">存活时间</param>
        /// <returns>穿透投射物实体</returns>
        public static EntityBase CreatePiercingProjectile(EntityWorld world, int ownerId, Vector3 position,
            Vector3 direction, float damage, int maxPierceCount = 3, float speed = 15f, float lifetime = 3f)
        {
            var entity = CreateProjectile(world, ownerId, position, direction, damage, speed, lifetime);

            // 设置穿透参数
            var projectile = entity.GetComponent<ProjectileComponent>();
            if (projectile != null)
            {
                projectile.IsPiercing = true;
                projectile.MaxPierceCount = maxPierceCount;
            }

            return entity;
        }

        /// <summary>
        /// 绑定 Unity GameObject 到实体。
        /// </summary>
        /// <param name="entity">实体</param>
        /// <param name="gameObject">Unity GameObject</param>
        public static void BindGameObject(EntityBase entity, GameObject gameObject)
        {
            if (entity == null || gameObject == null) return;

            var transform = entity.GetComponent<TransformComponent>();
            if (transform != null)
            {
                transform.UnityTransform = gameObject.transform;
                transform.Position = gameObject.transform.position;
                transform.Rotation = gameObject.transform.rotation;
                transform.Scale = gameObject.transform.localScale;
            }
        }
    }
}