using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    private const string _firstLevel = "Level 1";
    private const string _store = "Store";
    private const string _mainMenu = "Menu";
    public void LoadGame()
    {
        SceneManager.LoadScene(_firstLevel);
    }
    public void LoadStore()
    {
        SceneManager.LoadScene(_store);
    }
    public void LoadMainMenu()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        SceneManager.LoadScene(_mainMenu);
    }
    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("exited the game");
    }
}
