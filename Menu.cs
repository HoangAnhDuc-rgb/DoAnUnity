using UnityEngine;
using UnityEngine.SceneManagement;
public class Menu : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene("game2d");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
