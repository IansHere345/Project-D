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

    void Awake() // Ensures that the GameManager persists across scenes and updates the high score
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
    public void StartGame() // Starts the game, which resets score and lives, and loads the Cutscene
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

    public void CompleteLevel() // Completes the level, which increments the score, updates the high score if necessary, and loads the TransitionScene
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
    public void NextLevel() // After CompleteLevel() is called, which circles back to the Level
    {
        transitioning = false;
        SceneManager.LoadScene("LevelScene");
    }
    public void LoseLife() // Reduces the player's lives by one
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
    public void UpdateHighScore() // Updates the high score if the current score is higher
    {
    if (score > highScore)
        {
            highScore = score;

            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
        }
    }
    public void ResetHighScore() // Resets the high score to zero

    {
        highScore = 0;

        PlayerPrefs.SetInt("HighScore", 0);
        PlayerPrefs.Save();
    }

    public void GameOver() //Loads the GameOverScene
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

    public void MainMenu() // Resets the score and transitioning state
    {
        score = 0;
        transitioning = false;
        SceneManager.LoadScene("MainMenu");
    }
}
