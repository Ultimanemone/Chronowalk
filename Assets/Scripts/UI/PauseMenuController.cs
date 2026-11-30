using ChronowalkGame.Core.Managers;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ChronowalkGame.UI
{
    public class PauseMenuController : MonoBehaviour
    {
        private const string TitleSceneName = "DemoTitle";

        [SerializeField] private GameObject pauseMenuRoot;

        private void Awake()
        {
            if (pauseMenuRoot == null)
            {
                Debug.LogError("Pause menu controller requires a pause menu root.", this);
                return;
            }

            pauseMenuRoot.SetActive(false);
            if (GameManager.Instance != null)
                GameManager.Instance.SetPaused(false);
        }

        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                TogglePause();
        }

        public void Resume()
        {
            SetPaused(false);
        }

        public void QuitToTitle()
        {
            if (GameManager.Instance == null)
            {
                Debug.LogError("Cannot return to the title without a GameManager.", this);
                return;
            }

            GameManager.Instance.SetPaused(false);
            GameManager.Instance.LoadScene(TitleSceneName);
        }

        private void TogglePause()
        {
            if (GameManager.Instance == null)
            {
                Debug.LogError("Cannot pause the stage without a GameManager.", this);
                return;
            }

            SetPaused(!GameManager.Instance.IsPaused);
        }

        private void SetPaused(bool paused)
        {
            if (GameManager.Instance == null)
            {
                Debug.LogError("Cannot change the pause state without a GameManager.", this);
                return;
            }

            if (pauseMenuRoot == null)
            {
                Debug.LogError("Pause menu controller requires a pause menu root.", this);
                return;
            }

            GameManager.Instance.SetPaused(paused);
            pauseMenuRoot.SetActive(paused);
        }
    }
}
