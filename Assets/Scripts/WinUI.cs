using UnityEngine;
using UnityEngine.SceneManagement;

public class WinUI : MonoBehaviour
{
    [SerializeField] private GameObject _winPanel;
    [SerializeField] private Aim _aim;

    public void ShowWinPanel()
    {
        Time.timeScale = 0f;
        _aim.SetIsGamePaused(true);
        _winPanel.SetActive(true);
    }

    public void ToNextLevel()
    {
        Time.timeScale = 1f;
        int currentLevelIndex = SceneManager.GetActiveScene().buildIndex;
        if (currentLevelIndex + 1 >= SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene("Menu");
        }
        else
        {
            SceneManager.LoadScene(currentLevelIndex + 1);
        }
    }

    public void ToMainMenu()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        Time.timeScale = 1f;
        _aim.SetIsGamePaused(false);
        SceneManager.LoadScene("Menu");
    }
}
