using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class GameManager : MonoBehaviour
{
    private int score = 0;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private GameObject gameOverUi;
    [SerializeField] private GameObject gameWinUi;
    [SerializeField] private int maxLives = 3;
    [SerializeField] private Image[] hearts;
    [SerializeField] private Sprite fullHeart;
    [SerializeField] private Sprite emptyHeart;
    [SerializeField] private TextMeshProUGUI gameOverGoldText;
    [SerializeField] private Image[] gameOverHearts;
    [SerializeField] private TextMeshProUGUI winGoldText;
    [SerializeField] private Image[] winHearts;
    [Header("Level")]
    [SerializeField] private string nextLevelScene;   
    [SerializeField] private GameObject nextLevelButton;
    [Header("Level Label")]
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private string levelName = "LEVEL 2";
    
    private int lives;
    private bool isGameOver = false;
    private bool isGameWin = false;
    void Start()
    {
        if (levelText != null) levelText.text = levelName;
        if (nextLevelButton != null)
        nextLevelButton.SetActive(!string.IsNullOrEmpty(nextLevelScene));
        lives = maxLives;
        UpdateHearts();
        score = carriedScore;
        UpdateScore();
        gameOverUi.SetActive(false);
        gameWinUi.SetActive(false);
    }

    public void AddScore(int points)
    {
        if (!isGameOver&&!isGameWin)
        {
            score += points;
            UpdateScore();
        }
       
    }

    private void UpdateScore()
    {
        scoreText.text = score.ToString("D3");
    }

    public void GameOver()
    {
        if (isGameOver || isGameWin) return;
        gameOverGoldText.text = score.ToString("D3");
        ApplyHearts(gameOverHearts);
        isGameOver = true;
        Time.timeScale = 0;
        gameOverUi.SetActive(true);
    }

    public void GameWin()
    {
        if (isGameOver || isGameWin) return;
        winGoldText.text = score.ToString("D3");
        ApplyHearts(winHearts);
        isGameWin = true;
        Time.timeScale = 0;
        gameWinUi.SetActive(true);
        carriedScore = score;
    }

    public void RestarGame()
    {
        isGameOver = false;
        isGameWin = false;
        score = 0;
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        carriedScore = 0;
    }

    public void GotoMenu()
    {
        SceneManager.LoadScene("Menu");
        Time.timeScale = 1;
        carriedScore = 0;   
    }

    public bool IsGameOver()
    {
        return isGameOver;
    }

    public bool IsGameWin()
    {
        return isGameWin;
    }

    private void UpdateHearts()
    {
        for (int i = 0; i < hearts.Length; i++)
            hearts[i].sprite = i < lives ? fullHeart : emptyHeart; 
    }

    public bool LoseLife()
    {
        lives--;
        UpdateHearts();

        if (lives <= 0)
        {
            GameOver();
            return false;
        }
        return true;
    }

    private void ApplyHearts(Image[] target)
    {
        if (target == null) return;
        for (int i = 0; i < target.Length; i++)
            target[i].sprite = i < lives ? fullHeart : emptyHeart;
    }

    public void NextLevel()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(nextLevelScene);
    }

    private static int carriedScore = 0;
}
