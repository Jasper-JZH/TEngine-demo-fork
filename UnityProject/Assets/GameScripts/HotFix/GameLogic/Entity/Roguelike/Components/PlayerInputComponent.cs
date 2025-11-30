using UnityEngine;
using TEngine;

namespace GameLogic.Entity.Roguelike.Components
{
    /// <summary>
    /// 玩家输入组件。
    /// 处理玩家输入，包括移动和攻击。
    /// </summary>
    public class PlayerInputComponent : ComponentBase, IMemory
    {
        private Vector2 _moveInput;
        private bool _isAttacking;
        private bool _inputEnabled;

        /// <summary>
        /// 移动输入。
        /// </summary>
        public Vector2 MoveInput
        {
            get => _moveInput;
            private set => _moveInput = value;
        }

        /// <summary>
        /// 是否正在攻击。
        /// </summary>
        public bool IsAttacking
        {
            get => _isAttacking;
            private set => _isAttacking = value;
        }

        /// <summary>
        /// 输入是否启用。
        /// </summary>
        public bool InputEnabled
        {
            get => _inputEnabled;
            private set => _inputEnabled = value;
        }

        /// <summary>
        /// 设置移动输入。
        /// </summary>
        /// <param name="input">移动输入向量</param>
        public void SetMoveInput(Vector2 input)
        {
            if (!_inputEnabled) return;
            
            _moveInput = input;
            // 确保输入向量在合理范围内
            if (_moveInput.magnitude > 1f)
            {
                _moveInput = _moveInput.normalized;
            }
        }

        /// <summary>
        /// 获取移动输入。
        /// </summary>
        /// <returns>移动输入向量</returns>
        public Vector2 GetMoveInput()
        {
            return _moveInput;
        }

        /// <summary>
        /// 设置攻击状态。
        /// </summary>
        /// <param name="attacking">是否正在攻击</param>
        public void SetAttackState(bool attacking)
        {
            if (!_inputEnabled) return;
            
            _isAttacking = attacking;
        }

        /// <summary>
        /// 获取攻击状态。
        /// </summary>
        /// <returns>是否正在攻击</returns>
        public bool GetAttackState()
        {
            return _isAttacking;
        }

        /// <summary>
        /// 设置输入启用状态。
        /// </summary>
        /// <param name="enabled">是否启用输入</param>
        public void SetInputEnabled(bool enabled)
        {
            _inputEnabled = enabled;
            
            // 禁用输入时重置状态
            if (!enabled)
            {
                _moveInput = Vector2.zero;
                _isAttacking = false;
            }
        }

        /// <summary>
        /// 获取输入启用状态。
        /// </summary>
        /// <returns>输入是否启用</returns>
        public bool GetInputEnabled()
        {
            return _inputEnabled;
        }

        /// <summary>
        /// 清理组件数据，用于内存池回收。
        /// </summary>
        public override void Clear()
        {
            base.Clear();
            
            _moveInput = Vector2.zero;
            _isAttacking = false;
            _inputEnabled = false;
        }
    }
}