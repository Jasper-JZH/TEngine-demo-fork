using TEngine;

namespace GameLogic.Entity.Roguelike
{
    /// <summary>
    /// Roguelike 角色类型枚举。
    /// </summary>
    public enum RoguelikeActorType
    {
        None = 0,
        Player = 1,
        Enemy = 2,
        Projectile = 3,
        Pickup = 4,
        Obstacle = 5
    }

    /// <summary>
    /// Roguelike 角色组件。
    /// 标识实体在 Roguelike 游戏中的角色类型和基础属性。
    /// </summary>
    public class RoguelikeActorComponent : ComponentBase, IMemory
    {
        /// <summary>
        /// 角色类型。
        /// </summary>
        public RoguelikeActorType ActorType { get; set; }

        /// <summary>
        /// 配置ID（对应配置表中的ID）。
        /// </summary>
        public int ConfigId { get; set; }

        /// <summary>
        /// 等级。
        /// </summary>
        public int Level { get; set; } = 1;

        /// <summary>
        /// 经验值。
        /// </summary>
        public int Experience { get; set; }

        /// <summary>
        /// 阵营ID（用于判断敌我关系）。
        /// </summary>
        public int FactionId { get; set; }

        /// <summary>
        /// 是否为玩家控制。
        /// </summary>
        public bool IsPlayerControlled => ActorType == RoguelikeActorType.Player;

        /// <summary>
        /// 是否为敌人。
        /// </summary>
        public bool IsEnemy => ActorType == RoguelikeActorType.Enemy;

        /// <summary>
        /// 是否为投射物。
        /// </summary>
        public bool IsProjectile => ActorType == RoguelikeActorType.Projectile;

        /// <summary>
        /// 清理组件数据。
        /// </summary>
        public override void Clear()
        {
            base.Clear();
            ActorType = RoguelikeActorType.None;
            ConfigId = 0;
            Level = 1;
            Experience = 0;
            FactionId = 0;
        }
    }
}