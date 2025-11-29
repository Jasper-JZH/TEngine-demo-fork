using TEngine;
using UnityEngine;
using GameLogic.Roguelike;
using ProcedureOwner = TEngine.IFsm<TEngine.IProcedureModule>;

namespace Procedure
{
    /// <summary>
    /// Roguelike 肉鸽模式流程。
    /// 负责 Roguelike 战斗的初始化、运行和清理。
    /// </summary>
    public class ProcedureRoguelike : ProcedureBase
    {
        private int _levelId = 1;
        private ProcedureOwner _procedureOwner;

        /// <summary>
        /// 是否使用原生对话框。
        /// </summary>
        public override bool UseNativeDialog => false;

        /// <summary>
        /// 进入流程时调用。
        /// </summary>
        /// <param name="procedureOwner">流程持有者。</param>
        protected override void OnEnter(ProcedureOwner procedureOwner)
        {
            base.OnEnter(procedureOwner);
            _procedureOwner = procedureOwner;
            Log.Info("[ProcedureRoguelike] 进入 Roguelike 流程");

            // 创建战斗驱动器
            RoguelikeBattleDriver.Create();

            // 初始化战斗系统
            RoguelikeBattleSystem.Instance.Initialize(_levelId);

            // 开始战斗
            RoguelikeBattleSystem.Instance.StartBattle();

            // TODO: 显示战斗 HUD
            // GameModule.UI.ShowUI<RoguelikeBattleHUD>();
        }

        /// <summary>
        /// 流程更新时调用。
        /// </summary>
        /// <param name="procedureOwner">流程持有者。</param>
        /// <param name="elapseSeconds">逻辑流逝时间，以秒为单位。</param>
        /// <param name="realElapseSeconds">真实流逝时间，以秒为单位。</param>
        protected override void OnUpdate(ProcedureOwner procedureOwner, float elapseSeconds, float realElapseSeconds)
        {
            base.OnUpdate(procedureOwner, elapseSeconds, realElapseSeconds);

            // 战斗系统的 Update 由 RoguelikeBattleDriver 驱动
            // 此处可处理流程级别的逻辑

            // 检测退出条件（例如按 ESC 键）
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                // TODO: 显示暂停菜单
                RoguelikeBattleSystem.Instance.Pause();
            }
        }

        /// <summary>
        /// 离开流程时调用。
        /// </summary>
        /// <param name="procedureOwner">流程持有者。</param>
        /// <param name="isShutdown">是否是关闭状态机时触发。</param>
        protected override void OnLeave(ProcedureOwner procedureOwner, bool isShutdown)
        {
            Log.Info("[ProcedureRoguelike] 离开 Roguelike 流程");

            // 清理战斗系统
            RoguelikeBattleSystem.Instance.Cleanup();

            // 销毁战斗驱动器
            RoguelikeBattleDriver.DestroyInstance();

            // TODO: 关闭战斗 HUD
            // GameModule.UI.CloseUI<RoguelikeBattleHUD>();

            base.OnLeave(procedureOwner, isShutdown);
        }

        /// <summary>
        /// 设置关卡 ID。
        /// 应在进入流程前调用。
        /// </summary>
        /// <param name="levelId">关卡 ID</param>
        public void SetLevelId(int levelId)
        {
            _levelId = levelId;
        }
    }
}