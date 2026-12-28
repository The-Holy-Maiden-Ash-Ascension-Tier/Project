using UnityEngine;

namespace ShengNv.Core
{
    /// <summary>
    /// 表现层提示通道（静态）：交互提示、拾取提示、对话/结局横幅。
    /// 由交互/传送/检查点系统写入，GameHud 负责绘制；不依赖任何 UI 组件。
    /// </summary>
    public static class Hud
    {
        static string prompt;
        static int promptFrame = -10;
        static string toast;
        static float toastUntil;
        static string banner;
        static float bannerUntil;

        public static void SetPrompt(string text)
        {
            prompt = text;
            promptFrame = Time.frameCount;
        }

        public static void Clear()
        {
            prompt = null;
            promptFrame = -10;
        }

        public static void Toast(string text, float duration = 2.5f)
        {
            toast = text;
            toastUntil = Time.unscaledTime + duration;
        }

        public static void ShowBanner(string text, float duration = 4.5f)
        {
            banner = text;
            bannerUntil = Time.unscaledTime + duration;
        }

        public static string CurrentPrompt
        {
            get { return (Time.frameCount - promptFrame <= 2) ? prompt : null; }
        }

        public static string CurrentToast
        {
            get { return Time.unscaledTime < toastUntil ? toast : null; }
        }

        public static string CurrentBanner
        {
            get { return Time.unscaledTime < bannerUntil ? banner : null; }
        }
    }
}
