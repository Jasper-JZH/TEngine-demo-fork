using UnityEngine;
using TEngine;

namespace GameLogic.Roguelike
{
    /// <summary>
    /// Roguelike 战斗驱动器。
    /// MonoBehaviour 组件，负责驱动战斗系统的 Update 循环。
    /// </summary>
    public class RoguelikeBattleDriver : MonoBehaviour
    {
        private static RoguelikeBattleDriver _instance;
        public static RoguelikeBattleDriver Instance => _instance;

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
        }

        private void Update()
        {
            // 驱动战斗系统更新
            RoguelikeBattleSystem.Instance?.Update(Time.deltaTime);
        }

        private void OnDestroy()
        {
            if (_instance == this)
            {
                _instance = null;
            }
        }

        /// <summary>
        /// 创建驱动器实例。
        /// </summary>
        public static RoguelikeBattleDriver Create()
        {
            if (_instance != null) return _instance;

            GameObject driverObj = new GameObject("RoguelikeBattleDriver");
            DontDestroyOnLoad(driverObj);
            return driverObj.AddComponent<RoguelikeBattleDriver>();
        }

        /// <summary>
        /// 销毁驱动器实例。
        /// </summary>
        public static void DestroyInstance()
        {
            if (_instance != null)
            {
                Destroy(_instance.gameObject);
                _instance = null;
            }
        }
    }
}