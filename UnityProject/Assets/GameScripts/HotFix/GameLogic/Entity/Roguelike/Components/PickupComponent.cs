using UnityEngine;
using TEngine;

namespace GameLogic.Entity.Roguelike.Components
{
    /// <summary>
    /// 拾取物组件。
    /// 定义拾取物属性和行为。
    /// </summary>
    public class PickupComponent : ComponentBase, IMemory
    {
        /// <summary>
        /// 拾取物类型枚举。
        /// </summary>
        public enum PickupType
        {
            Experience = 0,  // 经验值
            Gold = 1,        // 金币
            Health = 2,      // 治疗
            PowerUp = 3,     // 能量提升
            Shield = 4       // 护盾
        }

        private PickupType _pickupType;
        private float _value;
        private float _pickupRange;
        private bool _autoPickup;
        private Vector3 _position;

        /// <summary>
        /// 拾取物类型。
        /// </summary>
        public PickupType Type
        {
            get => _pickupType;
            private set => _pickupType = value;
        }

        /// <summary>
        /// 数值。
        /// </summary>
        public float Value
        {
            get => _value;
            private set => _value = value;
        }

        /// <summary>
        /// 拾取范围。
        /// </summary>
        public float PickupRange
        {
            get => _pickupRange;
            private set => _pickupRange = value;
        }

        /// <summary>
        /// 是否自动拾取。
        /// </summary>
        public bool AutoPickup
        {
            get => _autoPickup;
            private set => _autoPickup = value;
        }

        /// <summary>
        /// 拾取物位置。
        /// </summary>
        public Vector3 Position
        {
            get => _position;
            set => _position = value;
        }

        /// <summary>
        /// 设置拾取物类型。
        /// </summary>
        /// <param name="type">拾取物类型</param>
        public void SetPickupType(PickupType type)
        {
            _pickupType = type;
        }

        /// <summary>
        /// 获取拾取物类型。
        /// </summary>
        /// <returns>拾取物类型</returns>
        public PickupType GetPickupType()
        {
            return _pickupType;
        }

        /// <summary>
        /// 设置拾取物类型（通过整数）。
        /// </summary>
        /// <param name="type">拾取物类型（整数）</param>
        public void SetPickupType(int type)
        {
            if (type >= 0 && type <= (int)PickupType.Shield)
            {
                _pickupType = (PickupType)type;
            }
        }

        /// <summary>
        /// 获取拾取物类型（整数）。
        /// </summary>
        /// <returns>拾取物类型（整数）</returns>
        public int GetPickupTypeInt()
        {
            return (int)_pickupType;
        }

        /// <summary>
        /// 设置数值。
        /// </summary>
        /// <param name="value">数值</param>
        public void SetValue(float value)
        {
            _value = value;
        }

        /// <summary>
        /// 获取数值。
        /// </summary>
        /// <returns>数值</returns>
        public float GetValue()
        {
            return _value;
        }

        /// <summary>
        /// 设置拾取范围。
        /// </summary>
        /// <param name="range">拾取范围</param>
        public void SetPickupRange(float range)
        {
            _pickupRange = Mathf.Max(0f, range);
        }

        /// <summary>
        /// 获取拾取范围。
        /// </summary>
        /// <returns>拾取范围</returns>
        public float GetPickupRange()
        {
            return _pickupRange;
        }

        /// <summary>
        /// 设置是否自动拾取。
        /// </summary>
        /// <param name="autoPickup">是否自动拾取</param>
        public void SetAutoPickup(bool autoPickup)
        {
            _autoPickup = autoPickup;
        }

        /// <summary>
        /// 获取是否自动拾取。
        /// </summary>
        /// <returns>是否自动拾取</returns>
        public bool GetAutoPickup()
        {
            return _autoPickup;
        }

        /// <summary>
        /// 检查是否在拾取范围内。
        /// </summary>
        /// <param name="targetPosition">目标位置</param>
        /// <returns>是否在拾取范围内</returns>
        public bool IsInRange(Vector3 targetPosition)
        {
            float distance = Vector3.Distance(_position, targetPosition);
            return distance <= _pickupRange;
        }

        /// <summary>
        /// 检查是否在拾取范围内（使用二维距离）。
        /// </summary>
        /// <param name="targetPosition">目标位置</param>
        /// <returns>是否在拾取范围内</returns>
        public bool IsInRange2D(Vector3 targetPosition)
        {
            Vector2 thisPos2D = new Vector2(_position.x, _position.z);
            Vector2 targetPos2D = new Vector2(targetPosition.x, targetPosition.z);
            float distance = Vector2.Distance(thisPos2D, targetPos2D);
            return distance <= _pickupRange;
        }

        /// <summary>
        /// 初始化拾取物。
        /// </summary>
        /// <param name="type">拾取物类型</param>
        /// <param name="value">数值</param>
        /// <param name="pickupRange">拾取范围</param>
        /// <param name="autoPickup">是否自动拾取</param>
        /// <param name="position">位置</param>
        public void Initialize(PickupType type, float value, float pickupRange, bool autoPickup, Vector3 position)
        {
            _pickupType = type;
            _value = value;
            _pickupRange = Mathf.Max(0f, pickupRange);
            _autoPickup = autoPickup;
            _position = position;
        }

        /// <summary>
        /// 清理组件数据，用于内存池回收。
        /// </summary>
        public override void Clear()
        {
            base.Clear();
            
            _pickupType = PickupType.Experience;
            _value = 0f;
            _pickupRange = 1f;
            _autoPickup = false;
            _position = Vector3.zero;
        }
    }
}