using ChronowalkGame.Core.Managers;
using UnityEngine;

public class TitleMenuController : MonoBehaviour
{
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject levelSelect;

    private void Awake()
    {
        ShowMainMenu();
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

    private bool Validate()
    {
        return mainMenu != null && levelSelect != null;
    }
}