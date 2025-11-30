using System.Collections.Generic;
using UnityEngine;
using TEngine;
using GameLogic.Entity.Roguelike.Components;
using GameLogic.Entity;

namespace GameLogic.Entity.Core.Systems
{
    /// <summary>
    /// 玩家输入系统。
    /// 处理玩家输入并更新实体的移动和攻击状态。
    /// </summary>
    public class PlayerInputSystem : UpdateSystemBase
    {
        private readonly List<EntityBase> _playerEntities = new List<EntityBase>();
        /// <summary>
        /// 系统优先级，数值越小越先执行。
        /// 输入系统应该在逻辑更新之前执行，默认设置为50。
        /// </summary>
        public override int Priority => 50;

        /// <summary>
        /// 每帧更新。
        /// </summary>
        /// <param name="deltaTime">帧时间间隔</param>
        public override void Update(float deltaTime)
        {
            if (World == null) return;
            
            _playerEntities.Clear();

            // 获取所有具有PlayerInputComponent和MoveComponent的实体
            foreach (var entity in World.GetAllEntities())
            {
                if (!entity.IsAlive) continue;
                
                if (entity.HasComponent<PlayerInputComponent>() && 
                    entity.HasComponent<MoveComponent>())
                {
                    _playerEntities.Add(entity as EntityBase);
                }
            }

            // 处理玩家输入
            foreach (var entity in _playerEntities)
            {
                ProcessPlayerInput(entity, deltaTime);
            }
        }

        /// <summary>
        /// 处理玩家输入。
        /// </summary>
        /// <param name="entity">玩家实体</param>
        /// <param name="deltaTime">帧时间间隔</param>
        private void ProcessPlayerInput(EntityBase entity, float deltaTime)
        {
            var playerInput = entity.GetComponent<PlayerInputComponent>();
            var moveComponent = entity.GetComponent<MoveComponent>();

            if (playerInput == null || moveComponent == null) return;

            // 获取输入
            Vector2 moveInput = GetMoveInput();
            bool attackInput = GetAttackInput();

            // 更新输入组件
            playerInput.SetMoveInput(moveInput);
            playerInput.SetAttackState(attackInput);

            // 更新移动组件
            if (moveComponent.CanMove)
            {
                // 将2D输入转换为3D移动方向
                Vector3 moveDirection = new Vector3(moveInput.x, 0, moveInput.y);
                moveComponent.MoveDirection = moveDirection.normalized;
                moveComponent.IsMoving = moveInput.sqrMagnitude > 0.01f;
                
                // 设置速度
                if (moveComponent.IsMoving)
                {
                    moveComponent.Velocity = moveComponent.MoveDirection * moveComponent.Speed;
                }
                else
                {
                    moveComponent.Velocity = Vector3.zero;
                }
            }
        }

        /// <summary>
        /// 获取移动输入。
        /// </summary>
        /// <returns>移动输入向量</returns>
        private Vector2 GetMoveInput()
        {
            float horizontal = Input.GetAxis("Horizontal");
            float vertical = Input.GetAxis("Vertical");
            return new Vector2(horizontal, vertical);
        }

        /// <summary>
        /// 获取攻击输入。
        /// </summary>
        /// <returns>是否按下攻击键</returns>
        private bool GetAttackInput()
        {
            // 使用鼠标左键或空格键作为攻击键
            return Input.GetMouseButton(0) || Input.GetKey(KeyCode.Space);
        }

        /// <summary>
        /// 清理系统资源。
        /// </summary>
        public override void Cleanup()
        {
            _playerEntities.Clear();
            base.Cleanup();
        }
    }
}