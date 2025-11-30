using UnityEngine;
using TEngine;
using GameLogic.Entity.Core.Systems;
using GameLogic.Entity.Roguelike.Systems;
using GameLogic.Entity.Roguelike.Components;

namespace GameLogic.Entity.Roguelike
{
    /// <summary>
    /// Roguelike 实体世界。
    /// 预配置了 Roguelike 游戏所需的所有系统。
    /// </summary>
    public class RoguelikeEntityWorld : EntityWorld
    {
        private MoveSystem _moveSystem;
        private HealthSystem _healthSystem;
        private LifetimeSystem _lifetimeSystem;
        private RoguelikeCombatSystem _combatSystem;
        private RoguelikeProjectileSystem _projectileSystem;

        /// <summary>
        /// 获取移动系统。
        /// </summary>
        public MoveSystem MoveSystem => _moveSystem;

        /// <summary>
        /// 获取生命值系统。
        /// </summary>
        public HealthSystem HealthSystem => _healthSystem;

        /// <summary>
        /// 获取生命周期系统。
        /// </summary>
        public LifetimeSystem LifetimeSystem => _lifetimeSystem;

        /// <summary>
        /// 获取战斗系统。
        /// </summary>
        public RoguelikeCombatSystem CombatSystem => _combatSystem;

        /// <summary>
        /// 获取投射物系统。
        /// </summary>
        public RoguelikeProjectileSystem ProjectileSystem => _projectileSystem;

        /// <summary>
        /// 初始化 Roguelike 实体世界。
        /// </summary>
        public new void Initialize()
        {
            base.Initialize();

            // 注册核心系统（按执行顺序）
            _moveSystem = RegisterSystem<MoveSystem>();
            _healthSystem = RegisterSystem<HealthSystem>();
            _lifetimeSystem = RegisterSystem<LifetimeSystem>();

            // 注册 Roguelike 专用系统
            _combatSystem = RegisterSystem<RoguelikeCombatSystem>();
            _projectileSystem = RegisterSystem<RoguelikeProjectileSystem>();

            Log.Info("[RoguelikeEntityWorld] Initialized with all systems.");
        }

        /// <summary>
        /// 创建玩家实体。
        /// </summary>
        /// <param name="position">初始位置</param>
        /// <param name="maxHealth">最大生命值</param>
        /// <param name="attack">攻击力</param>
        /// <param name="defense">防御力</param>
        /// <param name="moveSpeed">移动速度</param>
        /// <returns>玩家实体</returns>
        public EntityBase CreatePlayer(Vector3 position, float maxHealth = 100f, 
            float attack = 10f, float defense = 5f, float moveSpeed = 5f)
        {
            return RoguelikeEntityFactory.CreatePlayer(this, position, maxHealth, attack, defense, moveSpeed);
        }

        /// <summary>
        /// 创建敌人实体。
        /// </summary>
        /// <param name="configId">配置ID</param>
        /// <param name="position">初始位置</param>
        /// <param name="maxHealth">最大生命值</param>
        /// <param name="attack">攻击力</param>
        /// <param name="defense">防御力</param>
        /// <param name="moveSpeed">移动速度</param>
        /// <returns>敌人实体</returns>
        public EntityBase CreateEnemy(int configId, Vector3 position, float maxHealth = 50f,
            float attack = 5f, float defense = 2f, float moveSpeed = 3f)
        {
            return RoguelikeEntityFactory.CreateEnemy(this, configId, position, maxHealth, attack, defense, moveSpeed);
        }

        /// <summary>
        /// 创建投射物实体。
        /// </summary>
        /// <param name="ownerId">发射者实体ID</param>
        /// <param name="position">初始位置</param>
        /// <param name="direction">飞行方向</param>
        /// <param name="damage">伤害值</param>
        /// <param name="speed">飞行速度</param>
        /// <param name="lifetime">存活时间</param>
        /// <returns>投射物实体</returns>
        public EntityBase CreateProjectile(int ownerId, Vector3 position, Vector3 direction,
            float damage, float speed = 15f, float lifetime = 3f)
        {
            return RoguelikeEntityFactory.CreateProjectile(this, ownerId, position, direction, damage, speed, lifetime);
        }

        /// <summary>
        /// 创建追踪投射物实体。
        /// </summary>
        /// <param name="ownerId">发射者实体ID</param>
        /// <param name="targetId">目标实体ID</param>
        /// <param name="position">初始位置</param>
        /// <param name="damage">伤害值</param>
        /// <param name="speed">飞行速度</param>
        /// <param name="lifetime">存活时间</param>
        /// <returns>追踪投射物实体</returns>
        public EntityBase CreateHomingProjectile(int ownerId, int targetId, Vector3 position,
            float damage, float speed = 10f, float lifetime = 5f)
        {
            return RoguelikeEntityFactory.CreateHomingProjectile(this, ownerId, targetId, position, damage, speed, lifetime);
        }

        /// <summary>
        /// 获取玩家实体。
        /// </summary>
        /// <returns>玩家实体，如果不存在则返回null</returns>
        public EntityBase GetPlayerEntity()
        {
            var allEntities = GetAllEntities();
            foreach (var entity in allEntities)
            {
                var actor = entity.GetComponent<RoguelikeActorComponent>();
                if (actor != null && actor.ActorType == RoguelikeActorType.Player)
                {
                    return entity as EntityBase;
                }
            }
            return null;
        }

        /// <summary>
        /// 获取所有敌人实体。
        /// </summary>
        /// <returns>敌人实体列表</returns>
        public System.Collections.Generic.List<EntityBase> GetAllEnemies()
        {
            var result = new System.Collections.Generic.List<EntityBase>();
            var allEntities = GetAllEntities();
            foreach (var entity in allEntities)
            {
                var actor = entity.GetComponent<RoguelikeActorComponent>();
                if (actor != null && actor.ActorType == RoguelikeActorType.Enemy)
                {
                    result.Add(entity as EntityBase);
                }
            }
            return result;
        }

        /// <summary>
        /// 获取存活的敌人数量。
        /// </summary>
        /// <returns>存活敌人数量</returns>
        public int GetAliveEnemyCount()
        {
            int count = 0;
            var allEntities = GetAllEntities();
            foreach (var entity in allEntities)
            {
                var actor = entity.GetComponent<RoguelikeActorComponent>();
                if (actor != null && actor.ActorType == RoguelikeActorType.Enemy)
                {
                    var health = entity.GetComponent<HealthComponent>();
                    if (health != null && !health.IsDead)
                    {
                        count++;
                    }
                }
            }
            return count;
        }

        /// <summary>
        /// 对实体造成伤害。
        /// </summary>
        /// <param name="entityId">实体ID</param>
        /// <param name="damage">伤害值</param>
        /// <param name="attackerId">攻击者ID</param>
        /// <returns>实际伤害值</returns>
        public float DealDamage(int entityId, float damage, int attackerId = 0)
        {
            return _healthSystem?.DealDamage(entityId, damage, attackerId) ?? 0f;
        }

        /// <summary>
        /// 治疗实体。
        /// </summary>
        /// <param name="entityId">实体ID</param>
        /// <param name="amount">治疗量</param>
        /// <param name="healerId">治疗者ID</param>
        /// <returns>实际治疗量</returns>
        public float Heal(int entityId, float amount, int healerId = 0)
        {
            return _healthSystem?.Heal(entityId, amount, healerId) ?? 0f;
        }

        /// <summary>
        /// 执行攻击。
        /// </summary>
        /// <param name="attackerId">攻击者ID</param>
        /// <param name="targetId">目标ID</param>
        /// <returns>是否成功</returns>
        public bool PerformAttack(int attackerId, int targetId)
        {
            return _combatSystem?.PerformAttack(attackerId, targetId) ?? false;
        }

        /// <summary>
        /// 获取最近的敌对实体。
        /// </summary>
        /// <param name="entityId">中心实体ID</param>
        /// <param name="maxRange">最大范围</param>
        /// <returns>最近的敌对实体</returns>
        public EntityBase GetNearestHostile(int entityId, float maxRange = float.MaxValue)
        {
            return _combatSystem?.GetNearestHostile(entityId, maxRange);
        }

        /// <summary>
        /// 销毁实体世界。
        /// </summary>
        public new void Destroy()
        {
            _moveSystem = null;
            _healthSystem = null;
            _lifetimeSystem = null;
            _combatSystem = null;
            _projectileSystem = null;

            Cleanup();

            Log.Info("[RoguelikeEntityWorld] Destroyed.");
        }
    }
}