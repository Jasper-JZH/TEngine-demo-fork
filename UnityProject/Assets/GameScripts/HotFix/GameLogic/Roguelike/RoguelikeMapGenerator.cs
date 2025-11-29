using TEngine;
using UnityEngine;

namespace GameLogic.Roguelike
{
    /// <summary>
    /// Roguelike 地图生成器（阶段二骨架版）。
    /// 负责生成/布置地图和刷怪区域。
    /// 阶段三将实现完整的随机地图生成。
    /// </summary>
    public class RoguelikeMapGenerator
    {
        private RoguelikeRuntimeData _runtimeData;
        private bool _isInitialized;

        private Vector3 _mapCenter;
        private float _mapRadius;

        /// <summary>
        /// 初始化地图生成器。
        /// </summary>
        /// <param name="runtimeData">运行时数据</param>
        public void Initialize(RoguelikeRuntimeData runtimeData)
        {
            _runtimeData = runtimeData;
            _isInitialized = true;

            // 默认地图参数
            _mapCenter = Vector3.zero;
            _mapRadius = 50f;

            Log.Info("[RoguelikeMapGenerator] 初始化完成");
        }

        /// <summary>
        /// 生成地图。
        /// </summary>
        /// <param name="levelId">关卡 ID</param>
        public void GenerateMap(int levelId)
        {
            if (!_isInitialized) return;

            // TODO: 阶段三实现
            // 1. 从配置表读取关卡地图配置
            // 2. 加载场景或生成地图块
            // 3. 布置障碍物和装饰物
            // 4. 设置刷怪区域

            Log.Info($"[RoguelikeMapGenerator] 生成地图: 关卡 {levelId}（阶段二使用默认空地图）");

            // 阶段二：创建简单的地面
            CreateSimpleGround();
        }

        /// <summary>
        /// 创建简单地面（MVP 阶段）。
        /// </summary>
        private void CreateSimpleGround()
        {
            // TODO: 【待补充地图 Prefab】
            // 正式版本应从资源加载地图 Prefab

            // MVP 阶段：创建一个大平面作为地面
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "RoguelikeGround";
            ground.transform.position = _mapCenter;
            ground.transform.localScale = new Vector3(_mapRadius / 5f, 1f, _mapRadius / 5f);

            // 设置地面颜色
            var renderer = ground.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = new Color(0.3f, 0.5f, 0.3f); // 草地绿色
            }

            Log.Info("[RoguelikeMapGenerator] 创建简单地面完成");
        }

        /// <summary>
        /// 获取随机刷怪位置。
        /// </summary>
        /// <returns>刷怪位置</returns>
        public Vector3 GetRandomSpawnPosition()
        {
            if (!_isInitialized || _runtimeData == null)
            {
                return Vector3.zero;
            }

            Vector3 playerPos = _runtimeData.PlayerPosition;
            float spawnRadius = 15f; // 默认刷怪半径

            // 在玩家周围圆环上随机生成
            float minRadius = spawnRadius * 0.7f;
            float actualRadius = Random.Range(minRadius, spawnRadius);
            float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;

            float x = playerPos.x + actualRadius * Mathf.Cos(angle);
            float z = playerPos.z + actualRadius * Mathf.Sin(angle);

            // 确保在地图范围内
            Vector3 spawnPos = new Vector3(x, playerPos.y, z);
            spawnPos = ClampToMapBounds(spawnPos);

            return spawnPos;
        }

        /// <summary>
        /// 将位置限制在地图范围内。
        /// </summary>
        /// <param name="position">原始位置</param>
        /// <returns>限制后的位置</returns>
        private Vector3 ClampToMapBounds(Vector3 position)
        {
            float distanceFromCenter = Vector3.Distance(new Vector3(position.x, 0, position.z), 
                                                         new Vector3(_mapCenter.x, 0, _mapCenter.z));
            
            if (distanceFromCenter > _mapRadius)
            {
                Vector3 direction = (position - _mapCenter).normalized;
                position = _mapCenter + direction * _mapRadius;
            }

            return position;
        }

        /// <summary>
        /// 检查位置是否在地图范围内。
        /// </summary>
        /// <param name="position">位置</param>
        /// <returns>是否在范围内</returns>
        public bool IsInMapBounds(Vector3 position)
        {
            float distanceFromCenter = Vector3.Distance(new Vector3(position.x, 0, position.z),
                                                         new Vector3(_mapCenter.x, 0, _mapCenter.z));
            return distanceFromCenter <= _mapRadius;
        }

        /// <summary>
        /// 获取地图中心。
        /// </summary>
        public Vector3 GetMapCenter()
        {
            return _mapCenter;
        }

        /// <summary>
        /// 获取地图半径。
        /// </summary>
        public float GetMapRadius()
        {
            return _mapRadius;
        }

        /// <summary>
        /// 重置地图。
        /// </summary>
        public void Reset()
        {
            // TODO: 阶段三实现
            // 清理动态生成的地图元素

            Log.Info("[RoguelikeMapGenerator] 重置完成");
        }

        /// <summary>
        /// 清理资源。
        /// </summary>
        public void Cleanup()
        {
            _runtimeData = null;
            _isInitialized = false;
        }
    }
}