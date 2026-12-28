using UnityEngine;

namespace ShengNv
{
    /// <summary>
    /// 给 UI（成员 D 的 BootMenu/Boot 面板）绑定的稳定入口：
    /// Button → NewGame() / ContinueGame()；界面显隐可读 HasSave。
    /// 未手工挂组件时，GameCombatBootstrap 会自动补一个到常驻对象上。
    /// </summary>
    public class GameFlowBootBridge : MonoBehaviour
    {
        public GameFlowDirector flowDirector;

        public void NewGame()
        {
            if (flowDirector == null)
                flowDirector = GameFlowDirector.Instance;

            flowDirector?.StartNewGame();
        }

        public void ContinueGame()
        {
            if (flowDirector == null)
                flowDirector = GameFlowDirector.Instance;

            flowDirector?.ContinueGame();
        }

        public bool HasSave()
        {
            return SaveService.HasSave;
        }

        /// <summary>给需要布尔返回值的 UI 代码使用；原 ContinueGame() 保持可直接绑定 UnityEvent。</summary>
        public bool TryContinueGame()
        {
            if (flowDirector == null)
                flowDirector = GameFlowDirector.Instance;
            return flowDirector != null && flowDirector.ContinueGame();
        }
    }
}
