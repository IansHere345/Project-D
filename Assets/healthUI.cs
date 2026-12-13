using UnityEngine;
using TMPro;

public class healthUI : MonoBehaviour
{
    public TextMeshProUGUI livesText;

    void Update()
    {
        if (GameManager.Instance == null || livesText == null)
            return;

        livesText.text = "Lives: " +
            GameManager.Instance.lives;
    }
}