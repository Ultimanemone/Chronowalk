using System.Collections.Generic;
using ChronowalkGame.Core.Managers;
using ChronowalkGame.Game.Stage;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace ChronowalkGame.UI
{
    public class StageUIController : MonoBehaviour
    {
        [SerializeField] private GameObject pauseMenuRoot;
        [SerializeField] private GameObject stageCompleteRoot;
        [SerializeField] private Button nextStageButton;
        [SerializeField] private StageProgression stageProgression;
        [SerializeField] private string stageSceneName = "DemoStage";
        [SerializeField] private RectTransform staminaSegmentsRoot;
        [SerializeField] private TMP_Text staminaNumber;
        [SerializeField] private Material staminaSegmentMaterial;

        private StageManager stageManager;
        private readonly List<Image> staminaSegments = new List<Image>();
        private int displayedMaxStamina;

        private void Awake()
        {
            if (pauseMenuRoot == null)
            {
                Debug.LogError("Stage UI controller requires a pause menu root.", this);
            }
            else
                pauseMenuRoot.SetActive(false);

            if (stageCompleteRoot == null)
                Debug.LogError("Stage UI controller requires a stage-complete root.", this);
            else
                stageCompleteRoot.SetActive(false);

            if (nextStageButton == null)
                Debug.LogError("Stage UI controller requires a Next Stage button.", this);

            if (stageProgression == null)
                Debug.LogError("Stage UI controller requires a stage progression asset.", this);

            if (staminaSegmentsRoot == null)
                Debug.LogError("Stage UI controller requires a Stamina Segments RectTransform.", this);

            if (staminaNumber == null)
                Debug.LogError("Stage UI controller requires a Stamina Number text component.", this);

            if (staminaSegmentMaterial == null)
                Debug.LogError("Stage UI controller requires the stamina segment material.", this);

            if (GameManager.Instance != null)
                GameManager.Instance.SetPaused(false);
        }

        private void Start()
        {
            stageManager = StageManager.Instance;
            if (stageManager == null)
            {
                Debug.LogError("Stage UI controller requires a StageManager in the loaded scene.", this);
                UpdateNextStageButton();
                return;
            }

            stageManager.StateChanged += OnStageStateChanged;
            stageManager.StaminaChanged += OnStaminaChanged;
            OnStageStateChanged(stageManager);
            OnStaminaChanged(stageManager.StaminaRemaining, stageManager.MaxStamina);
        }

        private void OnDestroy()
        {
            if (stageManager != null)
            {
                stageManager.StateChanged -= OnStageStateChanged;
                stageManager.StaminaChanged -= OnStaminaChanged;
            }
        }

        private void Update()
        {
            if (stageCompleteRoot != null && stageCompleteRoot.activeSelf)
                return;

            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                TogglePause();
        }

        public void Resume()
        {
            SetPaused(false);
        }

        public void ExitToTitle()
        {
            LoadTitleScreen(false);
        }

        public void StageSelect()
        {
            LoadTitleScreen(true);
        }

        public void NextStage()
        {
            if (!TryGetNextStage(out LevelData nextStage))
            {
                UpdateNextStageButton();
                return;
            }

            if (GameManager.Instance == null)
            {
                Debug.LogError("Cannot load the next stage without a GameManager.", this);
                return;
            }

            if (string.IsNullOrWhiteSpace(stageSceneName))
            {
                Debug.LogError("The stage scene name is not configured.", this);
                return;
            }

            GameManager.Instance.SetPaused(false);
            GameManager.Instance.LoadScene(stageSceneName, nextStage);
        }

        private void TogglePause()
        {
            if (GameManager.Instance == null)
            {
                Debug.LogError("Cannot pause the stage without a GameManager.", this);
                return;
            }

            if (stageCompleteRoot != null && stageCompleteRoot.activeSelf)
                return;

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
                Debug.LogError("Stage UI controller requires a pause menu root.", this);
                return;
            }

            GameManager.Instance.SetPaused(paused);
            pauseMenuRoot.SetActive(paused);
        }

        private void LoadTitleScreen(bool showStageSelect)
        {
            if (GameManager.Instance == null)
            {
                Debug.LogError("Cannot return to the title without a GameManager.", this);
                return;
            }

            GameManager.Instance.SetPaused(false);
            GameManager.Instance.LoadTitleScreen(showStageSelect);
        }

        private void OnStageStateChanged(StageManager stage)
        {
            OnStaminaChanged(stage.StaminaRemaining, stage.MaxStamina);

            bool stageCompleted = stage.State == StageManager.StageState.Completed;
            if (stageCompleteRoot != null)
                stageCompleteRoot.SetActive(stageCompleted);

            if (stageCompleted)
            {
                if (pauseMenuRoot != null)
                    pauseMenuRoot.SetActive(false);

                if (GameManager.Instance != null)
                    GameManager.Instance.SetPaused(false);
            }

            UpdateNextStageButton();
        }

        private void OnStaminaChanged(int currentStamina, int maxStamina)
        {
            if (maxStamina <= 0 ||
                staminaSegmentsRoot == null ||
                staminaNumber == null ||
                staminaSegmentMaterial == null)
                return;

            if (displayedMaxStamina != maxStamina)
                CreateStaminaSegments(maxStamina);

            staminaNumber.text = currentStamina.ToString();
            for (int i = 0; i < staminaSegments.Count; i++)
                staminaSegments[i].enabled = i < currentStamina;
        }

        private void CreateStaminaSegments(int maxStamina)
        {
            foreach (Image segment in staminaSegments)
            {
                if (segment != null)
                    Destroy(segment.gameObject);
            }

            staminaSegments.Clear();
            displayedMaxStamina = maxStamina;

            for (int i = 0; i < maxStamina; i++)
            {
                GameObject segmentObject = new GameObject(
                    $"Stamina Segment {i + 1}",
                    typeof(RectTransform),
                    typeof(CanvasRenderer),
                    typeof(Image));
                RectTransform segmentRect = (RectTransform)segmentObject.transform;
                segmentRect.SetParent(staminaSegmentsRoot, false);

                float segmentStart = (float)i / maxStamina;
                float segmentEnd = (float)(i + 1) / maxStamina;
                segmentRect.anchorMin = new Vector2(segmentStart, 0f);
                segmentRect.anchorMax = new Vector2(segmentEnd, 1f);
                segmentRect.offsetMin = Vector2.zero;
                segmentRect.offsetMax = Vector2.zero;

                Image segment = segmentObject.GetComponent<Image>();
                segment.material = staminaSegmentMaterial;
                segment.raycastTarget = false;
                staminaSegments.Add(segment);
            }
        }

        private bool TryGetNextStage(out LevelData nextStage)
        {
            nextStage = null;
            return stageManager != null &&
                   stageProgression != null &&
                   stageProgression.TryGetNextStage(stageManager.CurrentLevel, out nextStage);
        }

        private void UpdateNextStageButton()
        {
            if (nextStageButton != null)
                nextStageButton.interactable = TryGetNextStage(out _);
        }
    }
}
