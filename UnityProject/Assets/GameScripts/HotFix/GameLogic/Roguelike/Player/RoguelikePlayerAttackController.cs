using System.Collections.Generic;
using TEngine;
using UnityEngine;
using GameLogic.Entity;
using GameLogic.Entity.Roguelike;
using GameLogic.Entity.Roguelike.Factory;
using GameLogic.Entity.Roguelike.Integration;
using GameLogic.Entity.Roguelike.Components;

namespace GameLogic.Roguelike.Player
{
    /// <summary>
    /// Roguelike 玩家攻击控制器。
    /// 负责自动攻击最近的敌人。
    /// </summary>
    public class RoguelikePlayerAttackController : MonoBehaviour
    {
        private RoguelikeRuntimeData _runtimeData;
        private EntityBase _playerEntity;
        private RoguelikeEntityWorld _entityWorld;
        private RoguelikeEntityIntegrationManager _integrationManager;
        private bool _isInitialized;
        private bool _useEntityModule;

        private float _attackTimer;
        private Transform _projectileContainer;

        // 活跃的子弹列表
        private List<RoguelikeProjectile> _activeProjectiles = new List<RoguelikeProjectile>();

        /// <summary>
        /// 初始化攻击控制器。
        /// </summary>
        /// <param name="runtimeData">运行时数据</param>
        /// <param name="projectileContainer">子弹容器 Transform</param>
        /// <param name="playerEntity">玩家实体</param>
        public void Initialize(RoguelikeRuntimeData runtimeData, Transform projectileContainer, EntityBase playerEntity, bool useEntityModule = true)
        {
            _runtimeData = runtimeData;
            _projectileContainer = projectileContainer;
            _playerEntity = playerEntity;
            _attackTimer = 0f;
            _isInitialized = true;
            _useEntityModule = useEntityModule;

            // 获取 Entity World 引用
            if (useEntityModule)
            {
                // 尝试获取集成管理器
                if (RoguelikeEntityIntegrationManager.IsValid)
                {
                    _integrationManager = RoguelikeEntityIntegrationManager.Instance;
                    if (_integrationManager.IsIntegrationEnabled)
                    {
                        Log.Info("[RoguelikePlayerAttackController] 使用Entity模块模式");
                        return;
                    }
                }

                // 回退到原有方式获取 Entity World
                if (playerEntity != null && playerEntity.OwnerWorld is RoguelikeEntityWorld entityWorld)
                {
                    _entityWorld = entityWorld;
                }
            }
            else
            {
                Log.Info("[RoguelikePlayerAttackController] 使用传统模式");
            }

            Log.Info("[RoguelikePlayerAttackController] 初始化完成");
        }

        private void Update()
        {
            if (!_isInitialized || _runtimeData == null) return;
            if (_runtimeData.IsStageFinished) return;

            // 更新攻击计时器
            _attackTimer += Time.deltaTime;

            // 检查是否可以攻击
            if (_attackTimer >= _runtimeData.AttackInterval)
            {
                _attackTimer = 0f;
                TryAttack();
            }

            // 更新所有子弹
            UpdateProjectiles();
        }

        /// <summary>
        /// 尝试攻击最近的敌人。
        /// </summary>
        private void TryAttack()
        {
            // 查找最近的敌人
            var nearestEnemy = FindNearestEnemy();
            if (nearestEnemy == null) return;

            // 计算攻击方向
            Vector3 direction = (nearestEnemy.Position - transform.position).normalized;

            // 发射子弹
            FireProjectile(direction, nearestEnemy);
        }

        /// <summary>
        /// 查找最近的敌人。
        /// </summary>
        /// <returns>最近的敌人实例，如果没有则返回 null</returns>
        private RoguelikeEnemyInstance FindNearestEnemy()
        {
            if (_runtimeData.AliveEnemies.Count == 0) return null;

            RoguelikeEnemyInstance nearest = null;
            float nearestDistance = float.MaxValue;
            Vector3 playerPos = transform.position;

            foreach (var enemy in _runtimeData.AliveEnemies)
            {
                if (enemy.IsDead || enemy.GameObject == null) continue;

                float distance = Vector3.Distance(playerPos, enemy.Position);
                
                // 检查是否在攻击范围内
                if (distance <= _runtimeData.AttackRange && distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearest = enemy;
                }
            }

            return nearest;
        }

        /// <summary>
        /// 发射子弹。
        /// </summary>
        /// <param name="direction">发射方向</param>
        /// <param name="target">目标敌人</param>
        private void FireProjectile(Vector3 direction, RoguelikeEnemyInstance target)
        {
            // 使用 Entity 模块创建投射物
            if (_useEntityModule && _integrationManager != null && _integrationManager.IsIntegrationEnabled)
            {
                FireProjectileWithEntityModule(direction);
            }
            // 使用原有 Entity 系统创建投射物
            else if (_entityWorld != null && _playerEntity != null)
            {
                FireProjectileWithEntityWorld(direction);
            }
            // 使用传统方式创建投射物
            else
            {
                FireProjectileTraditional(direction);
            }
        }

        /// <summary>
        /// 使用Entity模块发射投射物。
        /// </summary>
        private void FireProjectileWithEntityModule(Vector3 direction)
        {
            Vector3 spawnPos = transform.position + Vector3.up * 0.5f; // 从玩家中心偏上发射
            var projectileEntity = _integrationManager.CreateProjectile(
                _playerEntity.EntityId,
                spawnPos,
                direction,
                _runtimeData.BaseAttackDamage,
                _runtimeData.ProjectileSpeed,
                3f // 3秒生命周期
            );

            // 创建 Unity GameObject 用于显示
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = $"Projectile_{_activeProjectiles.Count}";
            go.transform.SetParent(_projectileContainer);
            go.transform.position = spawnPos;
            go.transform.localScale = Vector3.one * 0.3f;

            // 设置子弹颜色
            var renderer = go.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = Color.yellow;
            }

            // 移除默认碰撞体，使用 Entity 系统的碰撞检测
            var collider = go.GetComponent<Collider>();
            if (collider != null)
            {
                Object.Destroy(collider);
            }

            // 绑定 GameObject 到 Entity
            _integrationManager.BindGameObjectToEntity(projectileEntity, go);

            // 创建子弹数据（用于显示和追踪）
            var projectile = new RoguelikeProjectile
            {
                GameObject = go,
                Direction = direction,
                Speed = _runtimeData.ProjectileSpeed,
                Damage = _runtimeData.BaseAttackDamage,
                MaxDistance = _runtimeData.AttackRange * 1.5f,
                TraveledDistance = 0f,
                EntityId = projectileEntity.EntityId // 添加EntityId引用
            };

            _activeProjectiles.Add(projectile);

            Log.Debug($"[RoguelikePlayerAttackController] 发射子弹(Entity模块), 方向: {direction}, 伤害: {projectile.Damage}");
        }

        /// <summary>
        /// 使用EntityWorld发射投射物。
        /// </summary>
        private void FireProjectileWithEntityWorld(Vector3 direction)
        {
            Vector3 spawnPos = transform.position + Vector3.up * 0.5f; // 从玩家中心偏上发射
            var projectileEntity = _entityWorld.CreateProjectile(
                _playerEntity.EntityId,
                spawnPos,
                direction,
                _runtimeData.BaseAttackDamage,
                _runtimeData.ProjectileSpeed,
                3f // 3秒生命周期
            );

            // 创建 Unity GameObject 用于显示
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = $"Projectile_{_activeProjectiles.Count}";
            go.transform.SetParent(_projectileContainer);
            go.transform.position = spawnPos;
            go.transform.localScale = Vector3.one * 0.3f;

            // 设置子弹颜色
            var renderer = go.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = Color.yellow;
            }

            // 移除默认碰撞体，使用 Entity 系统的碰撞检测
            var collider = go.GetComponent<Collider>();
            if (collider != null)
            {
                Object.Destroy(collider);
            }

            // 绑定 GameObject 到 Entity
            RoguelikeEntityFactory.BindGameObject(projectileEntity, go);

            // 创建子弹数据（用于显示和追踪）
            var projectile = new RoguelikeProjectile
            {
                GameObject = go,
                Direction = direction,
                Speed = _runtimeData.ProjectileSpeed,
                Damage = _runtimeData.BaseAttackDamage,
                MaxDistance = _runtimeData.AttackRange * 1.5f,
                TraveledDistance = 0f,
                EntityId = projectileEntity.EntityId // 添加EntityId引用
            };

            _activeProjectiles.Add(projectile);

            Log.Debug($"[RoguelikePlayerAttackController] 发射子弹(EntityWorld), 方向: {direction}, 伤害: {projectile.Damage}");
        }

        /// <summary>
        /// 使用传统方式发射投射物。
        /// </summary>
        private void FireProjectileTraditional(Vector3 direction)
        {
            Vector3 spawnPos = transform.position + Vector3.up * 0.5f; // 从玩家中心偏上发射

            // 创建 Unity GameObject 用于显示
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = $"Projectile_{_activeProjectiles.Count}";
            go.transform.SetParent(_projectileContainer);
            go.transform.position = spawnPos;
            go.transform.localScale = Vector3.one * 0.3f;

            // 设置子弹颜色
            var renderer = go.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = Color.yellow;
            }

            // 移除默认碰撞体，使用自定义碰撞检测
            var collider = go.GetComponent<Collider>();
            if (collider != null)
            {
                Object.Destroy(collider);
            }

            // 创建子弹数据（用于显示和追踪）
            var projectile = new RoguelikeProjectile
            {
                GameObject = go,
                Direction = direction,
                Speed = _runtimeData.ProjectileSpeed,
                Damage = _runtimeData.BaseAttackDamage,
                MaxDistance = _runtimeData.AttackRange * 1.5f,
                TraveledDistance = 0f,
                EntityId = 0 // 传统模式下没有EntityId
            };

            _activeProjectiles.Add(projectile);

            Log.Debug($"[RoguelikePlayerAttackController] 发射子弹(传统), 方向: {direction}, 伤害: {projectile.Damage}");
        }

        /// <summary>
        /// 更新所有子弹。
        /// </summary>
        private void UpdateProjectiles()
        {
            for (int i = _activeProjectiles.Count - 1; i >= 0; i--)
            {
                var projectile = _activeProjectiles[i];
                if (projectile.GameObject == null)
                {
                    _activeProjectiles.RemoveAt(i);
                    continue;
                }

                // 移动子弹
                float moveDistance = projectile.Speed * Time.deltaTime;
                projectile.GameObject.transform.position += projectile.Direction * moveDistance;
                projectile.TraveledDistance += moveDistance;

                // 检查是否超出最大距离
                if (projectile.TraveledDistance >= projectile.MaxDistance)
                {
                    DestroyProjectile(projectile, i);
                    continue;
                }

                // 检查是否命中敌人
                if (CheckProjectileHit(projectile))
                {
                    DestroyProjectile(projectile, i);
                }
            }
        }

        /// <summary>
        /// 检查子弹是否命中敌人。
        /// </summary>
        /// <param name="projectile">子弹数据</param>
        /// <returns>是否命中</returns>
        private bool CheckProjectileHit(RoguelikeProjectile projectile)
        {
            if (projectile.GameObject == null) return false;

            Vector3 projectilePos = projectile.GameObject.transform.position;
            float hitRadius = 0.5f; // 命中检测半径

            foreach (var enemy in _runtimeData.AliveEnemies)
            {
                if (enemy.IsDead || enemy.GameObject == null) continue;

                float distance = Vector3.Distance(projectilePos, enemy.Position);
                if (distance <= hitRadius)
                {
                    // 命中敌人
                    OnProjectileHitEnemy(projectile, enemy);
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// 子弹命中敌人回调。
        /// </summary>
        /// <param name="projectile">子弹数据</param>
        /// <param name="enemy">敌人实例</param>
        private void OnProjectileHitEnemy(RoguelikeProjectile projectile, RoguelikeEnemyInstance enemy)
        {
            // 对敌人造成伤害
            var enemyBehaviour = enemy.GameObject?.GetComponent<RoguelikeEnemyBehaviour>();
            if (enemyBehaviour != null)
            {
                enemyBehaviour.TakeDamage(projectile.Damage);
                
                // 记录造成的伤害
                _runtimeData.TotalDamageDealt += projectile.Damage;

                // 发送投射物命中事件
                if (_useEntityModule && _integrationManager != null && projectile.EntityId != 0)
                {
                    _integrationManager.SendProjectileHitEvent(projectile.EntityId, enemy.EntityId, projectile.Damage);
                }

                Log.Debug($"[RoguelikePlayerAttackController] 子弹命中敌人, 伤害: {projectile.Damage}");
            }
        }

        /// <summary>
        /// 销毁子弹。
        /// </summary>
        /// <param name="projectile">子弹数据</param>
        /// <param name="index">在列表中的索引</param>
        private void DestroyProjectile(RoguelikeProjectile projectile, int index)
        {
            if (projectile.GameObject != null)
            {
                Object.Destroy(projectile.GameObject);
            }
            _activeProjectiles.RemoveAt(index);
        }

        /// <summary>
        /// 清理所有子弹。
        /// </summary>
        public void ClearAllProjectiles()
        {
            foreach (var projectile in _activeProjectiles)
            {
                if (projectile.GameObject != null)
                {
                    Object.Destroy(projectile.GameObject);
                }
            }
            _activeProjectiles.Clear();
        }

        /// <summary>
        /// 清理资源。
        /// </summary>
        public void Cleanup()
        {
            ClearAllProjectiles();
            _runtimeData = null;
            _playerEntity = null;
            _entityWorld = null;
            _integrationManager = null;
            _projectileContainer = null;
            _isInitialized = false;
        }

        private void OnDestroy()
        {
            Cleanup();
        }
    }

    /// <summary>
    /// 子弹数据结构。
    /// </summary>
    public class RoguelikeProjectile
    {
        public GameObject GameObject { get; set; }
        public Vector3 Direction { get; set; }
        public float Speed { get; set; }
        public int Damage { get; set; }
        public float MaxDistance { get; set; }
        public float TraveledDistance { get; set; }
        public int EntityId { get; set; } // Entity模块集成
    }
}