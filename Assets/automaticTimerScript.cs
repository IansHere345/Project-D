using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class automaticTimerScript : MonoBehaviour
{
    public float timeLeft;
    public TextMeshProUGUI variationText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        variationText.text = "You're entering variation " + GameManager.Instance.score;
    }

    // Update is called once per frame
    void Update()
    {
        if (timeLeft > 0)
        {
            timeLeft -= Time.deltaTime;
            updateTimer(timeLeft); // Timer progresses as timeLeft decreases
        }
        else
        {
            timeLeft = 0;
            GameManager.Instance.NextLevel(); // Calls the NextLevel() function from the GameManager script once the time is up
        }
    }
    void updateTimer(float currentTime)
    {
        currentTime += 1;
    }
}
//Source Used: https://youtube.com/shorts/hxpUk0qiRGs?si=C1-azELwIE4sN_g0
