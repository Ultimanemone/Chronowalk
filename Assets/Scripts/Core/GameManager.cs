using System.Collections.Generic;
using ChronowalkGame.Game.Stage;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ChronowalkGame.Core.Managers
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }
        public string CurrentScene { get; private set; }
        public bool IsPaused { get; private set; }
        private LevelData pendingLevel;
        private bool hasPendingTitleScreenRequest;
        private bool pendingShowStageSelect;
        [SerializeField] private List<GameObject> dontDestroyOnLoad;

        private GameManager() { }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Debug.LogError($"Duplicate GameManager on {gameObject.name}!");
                Destroy(gameObject);
                return;
            }

            Instance = this;

            foreach (GameObject obj in dontDestroyOnLoad) DontDestroyOnLoad(obj);

            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDestroy()
        {
            if (Instance == this)
                SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            CurrentScene = scene.name;
            IsPaused = false;
            Time.timeScale = 1f;
        }

        /// <summary>
        /// Load a scene
        /// </summary>
        public void LoadScene(string scene)
        {
            SceneManager.LoadScene(scene);
            Instance.CurrentScene = scene;
        }

        public void LoadScene(string scene, LevelData level)
        {
            if (level == null)
            {
                Debug.LogError("Cannot load a stage without a LevelData asset.", this);
                return;
            }

            pendingLevel = level;
            LoadScene(scene);
        }

        public LevelData ConsumePendingLevel()
        {
            LevelData level = pendingLevel;
            pendingLevel = null;
            return level;
        }

        public void LoadTitleScreen(bool showStageSelect)
        {
            hasPendingTitleScreenRequest = true;
            pendingShowStageSelect = showStageSelect;
            LoadScene("DemoTitle");
        }

        public bool TryConsumeTitleScreenRequest(out bool showStageSelect)
        {
            showStageSelect = pendingShowStageSelect;
            bool hasRequest = hasPendingTitleScreenRequest;
            hasPendingTitleScreenRequest = false;
            pendingShowStageSelect = false;
            return hasRequest;
        }

        /// <summary>
        /// Load the next scene in build settings
        /// </summary>
        public void LoadNextScene()
        {
            int currentIndex = SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene(currentIndex + 1);
        }

        /// <summary>
        /// Reload the current scene
        /// </summary>
        public void ReloadScene()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        /// <summary>
        /// Pause the game
        /// </summary>
        public void SetPaused(bool paused)
        {
            IsPaused = paused;
            //Time.timeScale = paused ? 0f : 1f;
        }

        /// <summary>
        /// Toggle pausing
        /// </summary>
        public void TogglePause()
        {
            IsPaused = !IsPaused;
            Time.timeScale = IsPaused ? 0f : 1f;
        }

        /// <summary>
        /// Quit the game
        /// </summary>
        public void QuitGame()
        {
            Debug.Log("Game Quit");
            Application.Quit();
        }

        private void Update()
        {
            Scene scene = SceneManager.GetActiveScene();
        }
    }
}