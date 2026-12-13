using UnityEngine;
using TMPro;

public class finalScoreUI : MonoBehaviour
{
    public TextMeshProUGUI finalScoreText;

    void Start()
    {
        if (GameManager.Instance == null || finalScoreText == null)
            return;

        finalScoreText.text = "Final Score: " + GameManager.Instance.score;
    }
}
