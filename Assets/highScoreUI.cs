using UnityEngine;
using TMPro;

public class highScoreUI : MonoBehaviour
{
    public TextMeshProUGUI highScoreText;

    void Start()
    {
        if (highScoreText == null)
            return;

        highScoreText.text = "High Score: " +
            PlayerPrefs.GetInt("HighScore", 0);
    }
}