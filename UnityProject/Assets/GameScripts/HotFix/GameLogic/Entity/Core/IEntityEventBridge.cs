using System;

namespace GameLogic.Entity.Core
{
    /// <summary>
    /// 实体事件桥接接口。
    /// 用于解耦Core层与具体业务层的事件依赖。
    /// </summary>
    public interface IEntityEventBridge
    {
        /// <summary>
        /// 实体死亡事件。
        /// </summary>
        /// <param name="entityId">实体ID</param>
        void OnEntityDeath(int entityId);

        /// <summary>
        /// 实体销毁事件。
        /// </summary>
        /// <param name="entity">实体实例</param>
        void OnEntityDestroyed(IEntity entity);

        /// <summary>
        /// 实体受伤事件。
        /// </summary>
        /// <param name="entityId">实体ID</param>
        /// <param name="damage">伤害值</param>
        /// <param name="attackerId">攻击者ID</param>
        void OnEntityDamaged(int entityId, float damage, int attackerId);

        /// <summary>
        /// 实体治疗事件。
        /// </summary>
        /// <param name="entityId">实体ID</param>
        /// <param name="healAmount">治疗量</param>
        /// <param name="healerId">治疗者ID</param>
        void OnEntityHealed(int entityId, float healAmount, int healerId);

        /// <summary>
        /// 实体创建事件。
        /// </summary>
        /// <param name="entity">创建的实体</param>
        void OnEntityCreated(IEntity entity);

        /// <summary>
        /// 实体伤害事件。
        /// </summary>
        /// <param name="sourceEntityId">源实体ID</param>
        /// <param name="targetEntityId">目标实体ID</param>
        /// <param name="damage">伤害值</param>
        void OnEntityDamage(int sourceEntityId, int targetEntityId, float damage);

        /// <summary>
        /// 实体治疗事件。
        /// </summary>
        /// <param name="entityId">实体ID</param>
        /// <param name="healAmount">治疗量</param>
        void OnEntityHeal(int entityId, int healAmount);

        /// <summary>
        /// 投射物命中事件。
        /// </summary>
        /// <param name="projectileEntityId">投射物实体ID</param>
        /// <param name="targetEntityId">目标实体ID</param>
        /// <param name="damage">伤害值</param>
        void OnProjectileHit(int projectileEntityId, int targetEntityId, float damage);

        /// <summary>
        /// 玩家血量变化事件。
        /// </summary>
        /// <param name="entityId">玩家实体ID</param>
        /// <param name="currentHp">当前血量</param>
        /// <param name="maxHp">最大血量</param>
        void OnPlayerHealthChanged(int entityId, int currentHp, int maxHp);
    }
}