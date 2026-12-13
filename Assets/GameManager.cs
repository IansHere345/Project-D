using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int score = 0;
    public int highScore = 0;
    public int lives = 0;
    public int startingLives = 3;

    private bool transitioning = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            highScore = PlayerPrefs.GetInt("HighScore", 0);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void StartGame()
    {
        score = 1;
        lives = startingLives;
        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
        }
        transitioning = false;
        SceneManager.LoadScene("Cutscene");
    }

    public void CompleteLevel()
    {
        if (transitioning)
            return;

        transitioning = true;

        score++;

        if (score > highScore)
        {
            highScore = score;

            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
        }
        SceneManager.LoadScene("TransitionScene");
    }
    public void NextLevel()
    {
        transitioning = false;
        SceneManager.LoadScene("LevelScene");
    }
    public void LoseLife()
    {
        if (transitioning || lives <= 0)
            return;
        
        lives--;

        if (lives <= 0)
        {
            lives = 0;
            GameOver();
        }
    }
    public void UpdateHighScore()
    {
    if (score > highScore)
        {
            highScore = score;

            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
        }
    }

    public void GameOver()
    {
        if (transitioning)
            return;

        transitioning = true;

        UpdateHighScore();

        SceneManager.LoadScene("GameOverScene");
    }

    public void ResetTransition()
    {
        transitioning = false;
    }

    public void MainMenu()
    {
        score = 0;
        transitioning = false;
        SceneManager.LoadScene("MainMenu");
    }
}
