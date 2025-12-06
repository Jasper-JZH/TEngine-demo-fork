using UnityEngine;
using TEngine;

namespace GameLogic.Entity
{
    /// <summary>
    /// 渲染句柄组件。
    /// 管理实体与Unity GameObject的关联。
    /// </summary>
    public class RenderHandleComponent : ComponentBase, IMemory
    {
        /// <summary>
        /// Unity GameObject引用。
        /// </summary>
        public GameObject GameObjectRef { get; private set; }

        /// <summary>
        /// Unity Transform引用。
        /// </summary>
        public Transform TransformRef { get; private set; }

        /// <summary>
        /// 对象池键。
        /// </summary>
        public string ObjectPoolKey { get; private set; }

        /// <summary>
        /// 是否可见。
        /// </summary>
        public bool IsVisible { get; private set; } = true;

        /// <summary>
        /// 设置GameObject引用。
        /// </summary>
        /// <param name="gameObject">Unity GameObject</param>
        /// <param name="objectPoolKey">对象池键</param>
        public void SetGameObject(GameObject gameObject, string objectPoolKey = null)
        {
            GameObjectRef = gameObject;
            TransformRef = gameObject?.transform;
            ObjectPoolKey = objectPoolKey;
            
            if (gameObject != null)
            {
                SetVisible(IsVisible);
            }
        }

        /// <summary>
        /// 获取GameObject引用。
        /// </summary>
        /// <returns>Unity GameObject</returns>
        public GameObject GetGameObject()
        {
            return GameObjectRef;
        }

        /// <summary>
        /// 获取Transform引用。
        /// </summary>
        /// <returns>Unity Transform</returns>
        public Transform GetTransform()
        {
            return TransformRef;
        }

        /// <summary>
        /// 设置可见性。
        /// </summary>
        /// <param name="visible">是否可见</param>
        public void SetVisible(bool visible)
        {
            IsVisible = visible;
            if (GameObjectRef != null)
            {
                GameObjectRef.SetActive(visible);
            }
        }

        /// <summary>
        /// 获取可见性。
        /// </summary>
        /// <returns>是否可见</returns>
        public bool GetVisible()
        {
            return IsVisible;
        }

        /// <summary>
        /// 设置位置。
        /// </summary>
        /// <param name="position">位置</param>
        public void SetPosition(Vector3 position)
        {
            if (TransformRef != null)
            {
                TransformRef.position = position;
            }
        }

        /// <summary>
        /// 获取位置。
        /// </summary>
        /// <returns>位置</returns>
        public Vector3 GetPosition()
        {
            return TransformRef != null ? TransformRef.position : Vector3.zero;
        }

        /// <summary>
        /// 设置旋转。
        /// </summary>
        /// <param name="rotation">旋转</param>
        public void SetRotation(Quaternion rotation)
        {
            if (TransformRef != null)
            {
                TransformRef.rotation = rotation;
            }
        }

        /// <summary>
        /// 获取旋转。
        /// </summary>
        /// <returns>旋转</returns>
        public Quaternion GetRotation()
        {
            return TransformRef != null ? TransformRef.rotation : Quaternion.identity;
        }

        /// <summary>
        /// 清理组件数据。
        /// </summary>
        public override void Clear()
        {
            base.Clear();
            
            // 释放Unity对象
            if (GameObjectRef != null)
            {
                // 如果有对象池键，则回收到对象池
                if (!string.IsNullOrEmpty(ObjectPoolKey))
                {
                    // 这里应该调用对象池模块的回收方法
                    // GameModule.ObjectPool.Release(ObjectPoolKey, GameObjectRef);
                }
                else
                {
                    // 否则直接销毁
                    Object.Destroy(GameObjectRef);
                }
            }
            
            GameObjectRef = null;
            TransformRef = null;
            ObjectPoolKey = null;
            IsVisible = true;
        }
    }
}