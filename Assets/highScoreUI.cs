using UnityEngine;
using TMPro;

public class highScoreUI : MonoBehaviour
{
    public TextMeshProUGUI highScoreText;

    void Start()
    {
        RefreshHighScore();
    }

    public void RefreshHighScore()
    {
        if (highScoreText == null)
            return;

        highScoreText.text = "High Score: " +
            PlayerPrefs.GetInt("HighScore", 0);
    }

    public void ResetHighScore()
    {
        GameManager.Instance.ResetHighScore();
        RefreshHighScore();
    }
}