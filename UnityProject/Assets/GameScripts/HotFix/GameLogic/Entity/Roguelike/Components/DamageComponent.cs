using UnityEngine;
using TEngine;

namespace GameLogic.Entity.Roguelike.Components
{
    /// <summary>
    /// 伤害组件。
    /// 定义伤害属性和计算方法。
    /// </summary>
    public class DamageComponent : ComponentBase, IMemory
    {
        private float _damageValue;
        private int _damageType;
        private bool _isCritical;
        private float _criticalMultiplier;

        /// <summary>
        /// 伤害值。
        /// </summary>
        public float DamageValue
        {
            get => _damageValue;
            set => _damageValue = Mathf.Max(0, value);
        }

        /// <summary>
        /// 伤害类型。
        /// 0: 物理, 1: 魔法, 2: 真实伤害
        /// </summary>
        public int DamageType
        {
            get => _damageType;
            set => _damageType = Mathf.Max(0, value);
        }

        /// <summary>
        /// 是否暴击。
        /// </summary>
        public bool IsCritical
        {
            get => _isCritical;
            private set => _isCritical = value;
        }

        /// <summary>
        /// 暴击倍率。
        /// </summary>
        public float CriticalMultiplier
        {
            get => _criticalMultiplier;
            set => _criticalMultiplier = Mathf.Max(1f, value);
        }

        /// <summary>
        /// 计算最终伤害。
        /// </summary>
        /// <returns>最终伤害值</returns>
        public float CalculateFinalDamage()
        {
            float finalDamage = _damageValue;
            
            // 如果是暴击，应用暴击倍率
            if (_isCritical)
            {
                finalDamage *= _criticalMultiplier;
            }
            
            return finalDamage;
        }

        /// <summary>
        /// 设置暴击状态。
        /// </summary>
        /// <param name="isCritical">是否暴击</param>
        public void SetCritical(bool isCritical)
        {
            _isCritical = isCritical;
        }

        /// <summary>
        /// 设置伤害类型。
        /// </summary>
        /// <param name="damageType">伤害类型</param>
        public void SetDamageType(int damageType)
        {
            _damageType = Mathf.Max(0, damageType);
        }

        /// <summary>
        /// 清理组件数据，用于内存池回收。
        /// </summary>
        public override void Clear()
        {
            base.Clear();
            
            _damageValue = 0f;
            _damageType = 0;
            _isCritical = false;
            _criticalMultiplier = 2f; // 默认暴击倍率为2倍
        }
    }
}