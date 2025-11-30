using UnityEngine;
using TEngine;

namespace GameLogic.Entity.Roguelike.Components
{
    /// <summary>
    /// 投射物配置引用组件。
    /// 引用投射物配置，提供投射物属性计算方法。
    /// </summary>
    public class ProjectileConfigRefComponent : ComponentBase, IMemory
    {
        private int _projectileConfigId;
        private float _speed;
        private float _maxDistance;
        private float _collisionRadius;
        private Vector3 _spawnPosition;
        private float _traveledDistance;

        /// <summary>
        /// 投射物配置ID。
        /// </summary>
        public int ProjectileConfigId
        {
            get => _projectileConfigId;
            private set => _projectileConfigId = value;
        }

        /// <summary>
        /// 速度。
        /// </summary>
        public float Speed
        {
            get => _speed;
            private set => _speed = Mathf.Max(0f, value);
        }

        /// <summary>
        /// 最大距离。
        /// </summary>
        public float MaxDistance
        {
            get => _maxDistance;
            private set => _maxDistance = Mathf.Max(0f, value);
        }

        /// <summary>
        /// 碰撞半径。
        /// </summary>
        public float CollisionRadius
        {
            get => _collisionRadius;
            private set => _collisionRadius = Mathf.Max(0f, value);
        }

        /// <summary>
        /// 生成位置。
        /// </summary>
        public Vector3 SpawnPosition
        {
            get => _spawnPosition;
            private set => _spawnPosition = value;
        }

        /// <summary>
        /// 已移动距离。
        /// </summary>
        public float TraveledDistance
        {
            get => _traveledDistance;
            private set => _traveledDistance = Mathf.Max(0f, value);
        }

        /// <summary>
        /// 设置投射物配置。
        /// </summary>
        /// <param name="configId">投射物配置ID</param>
        /// <param name="speed">速度</param>
        /// <param name="maxDistance">最大距离</param>
        /// <param name="collisionRadius">碰撞半径</param>
        public void SetConfig(int configId, float speed, float maxDistance, float collisionRadius)
        {
            _projectileConfigId = configId;
            _speed = Mathf.Max(0f, speed);
            _maxDistance = Mathf.Max(0f, maxDistance);
            _collisionRadius = Mathf.Max(0f, collisionRadius);
        }

        /// <summary>
        /// 获取投射物配置。
        /// </summary>
        /// <returns>投射物配置ID</returns>
        public int GetConfig()
        {
            return _projectileConfigId;
        }

        /// <summary>
        /// 设置速度。
        /// </summary>
        /// <param name="speed">速度</param>
        public void SetSpeed(float speed)
        {
            _speed = Mathf.Max(0f, speed);
        }

        /// <summary>
        /// 获取速度。
        /// </summary>
        /// <returns>速度</returns>
        public float GetSpeed()
        {
            return _speed;
        }

        /// <summary>
        /// 设置最大距离。
        /// </summary>
        /// <param name="maxDistance">最大距离</param>
        public void SetMaxDistance(float maxDistance)
        {
            _maxDistance = Mathf.Max(0f, maxDistance);
        }

        /// <summary>
        /// 获取最大距离。
        /// </summary>
        /// <returns>最大距离</returns>
        public float GetMaxDistance()
        {
            return _maxDistance;
        }

        /// <summary>
        /// 设置碰撞半径。
        /// </summary>
        /// <param name="collisionRadius">碰撞半径</param>
        public void SetCollisionRadius(float collisionRadius)
        {
            _collisionRadius = Mathf.Max(0f, collisionRadius);
        }

        /// <summary>
        /// 获取碰撞半径。
        /// </summary>
        /// <returns>碰撞半径</returns>
        public float GetCollisionRadius()
        {
            return _collisionRadius;
        }

        /// <summary>
        /// 根据速度和最大距离计算最大生命周期。
        /// </summary>
        /// <returns>最大生命周期（秒）</returns>
        public float GetMaxLifetime()
        {
            if (_speed <= 0f)
            {
                return 0f;
            }
            
            return _maxDistance / _speed;
        }

        /// <summary>
        /// 设置生成位置。
        /// </summary>
        /// <param name="position">生成位置</param>
        public void SetSpawnPosition(Vector3 position)
        {
            _spawnPosition = position;
            _traveledDistance = 0f;
        }

        /// <summary>
        /// 更新移动距离。
        /// </summary>
        /// <param name="currentPosition">当前位置</param>
        /// <returns>是否超过最大距离</returns>
        public bool UpdateDistance(Vector3 currentPosition)
        {
            _traveledDistance = Vector3.Distance(_spawnPosition, currentPosition);
            return _traveledDistance >= _maxDistance;
        }

        /// <summary>
        /// 检查是否超过最大距离。
        /// </summary>
        /// <returns>是否超过最大距离</returns>
        public bool IsExceededMaxDistance()
        {
            return _traveledDistance >= _maxDistance;
        }

        /// <summary>
        /// 获取剩余距离。
        /// </summary>
        /// <returns>剩余距离</returns>
        public float GetRemainingDistance()
        {
            return Mathf.Max(0f, _maxDistance - _traveledDistance);
        }

        /// <summary>
        /// 获取距离进度（0-1）。
        /// </summary>
        /// <returns>距离进度</returns>
        public float GetDistanceProgress()
        {
            if (_maxDistance <= 0f)
            {
                return 1f;
            }
            
            return Mathf.Clamp01(_traveledDistance / _maxDistance);
        }

        /// <summary>
        /// 初始化投射物。
        /// </summary>
        /// <param name="configId">投射物配置ID</param>
        /// <param name="speed">速度</param>
        /// <param name="maxDistance">最大距离</param>
        /// <param name="collisionRadius">碰撞半径</param>
        /// <param name="spawnPosition">生成位置</param>
        public void Initialize(int configId, float speed, float maxDistance, float collisionRadius, Vector3 spawnPosition)
        {
            _projectileConfigId = configId;
            _speed = Mathf.Max(0f, speed);
            _maxDistance = Mathf.Max(0f, maxDistance);
            _collisionRadius = Mathf.Max(0f, collisionRadius);
            _spawnPosition = spawnPosition;
            _traveledDistance = 0f;
        }

        /// <summary>
        /// 清理组件数据，用于内存池回收。
        /// </summary>
        public override void Clear()
        {
            base.Clear();
            
            _projectileConfigId = 0;
            _speed = 10f;
            _maxDistance = 50f;
            _collisionRadius = 0.5f;
            _spawnPosition = Vector3.zero;
            _traveledDistance = 0f;
        }
    }
}