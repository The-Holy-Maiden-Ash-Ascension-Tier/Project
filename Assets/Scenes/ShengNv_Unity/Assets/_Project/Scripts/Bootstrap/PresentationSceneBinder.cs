using UnityEngine;
using UnityEngine.SceneManagement;

namespace ShengNv
{
    // D 的 Adapter 每场景挂一个即可；加载后自动重新绑定
    public class PresentationSceneBinder : MonoBehaviour
    {
        private void Awake()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
            Bind();
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            Bind();
        }

        private void Bind()
        {
            foreach (var mb in FindObjectsOfType<MonoBehaviour>(true))
            {
                if (mb is ICombatPresentation combat)
                    CombatServices.PlayerPresentation = combat;

                if (mb is IStoryPresentation story)
                    CombatServices.Story = story;

                if (mb is IUIPresenter ui)
                    CombatServices.UI = ui;
            }
        }
    }
}
