using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public void LoadEndlessMode()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("EndlessMode");
    }

    public void LoadMaze1()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Maze_1");
    }

    public void LoadMaze2()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Maze_2");
    }

    public void QuitGame()
    {
        Debug.Log("Quit game requested.");
        Application.Quit();
    }
}
