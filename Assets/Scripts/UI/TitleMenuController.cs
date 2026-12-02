using ChronowalkGame.Core.Managers;
using ChronowalkGame.Game.Stage;
using UnityEngine;

public class TitleMenuController : MonoBehaviour
{
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject levelSelect;
    [SerializeField] private StageProgression stageProgression;
    [SerializeField] private string stageSceneName = "DemoStage";

    private void Awake()
    {
        ShowMainMenu();
    }

    private void Start()
    {
        if (GameManager.Instance != null && GameManager.Instance.TryConsumeTitleScreenRequest(out bool showStageSelect))
        {
            if (showStageSelect)
                ShowLevelSelect();
            else
                ShowMainMenu();
        }
    }

    public void ShowLevelSelect()
    {
        if (Validate())
        {
            mainMenu.SetActive(false);
            levelSelect.SetActive(true);
        }
    }

    public void ShowMainMenu()
    {
        if (Validate())
        {
            levelSelect.SetActive(false);
            mainMenu.SetActive(true);
        }
    }

    public void QuitGame()
    {
        GameManager.Instance.QuitGame();
    }

    public void LoadLevel(int levelIndex)
    {
        if (GameManager.Instance == null)
        {
            Debug.LogError("Cannot load a level without a GameManager.", this);
            return;
        }

        if (stageProgression == null)
        {
            Debug.LogError("No stage progression is assigned to the title menu.", this);
            return;
        }

        if (!stageProgression.TryGetStage(levelIndex, out LevelData level))
        {
            Debug.LogError($"No level is configured at index {levelIndex} in the stage progression.", this);
            return;
        }

        if (string.IsNullOrWhiteSpace(stageSceneName))
        {
            Debug.LogError("The stage scene name is not configured.", this);
            return;
        }

        GameManager.Instance.LoadScene(stageSceneName, level);
    }

    private bool Validate()
    {
        return mainMenu != null && levelSelect != null;
    }
}