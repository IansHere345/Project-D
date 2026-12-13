using UnityEngine;

public class playerHealthScript : MonoBehaviour
{
    private Rigidbody rb;
    private bool gameOver = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (transform.position.y < -50f) //Used for when players fall off the map.
        {
        TakeDamage();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Lava"))
        {
            TakeDamage();
        }
    }

    public void TakeDamage()
    {
        if (gameOver)
            return;

        GameManager.Instance.LoseLife();

        if (GameManager.Instance.lives > 0)
        {
            Respawn();
        }
        else
        {
            gameOver = true;
            GameManager.Instance.GameOver();
        }
    }
    void Respawn()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.position = new Vector3(0.0f, 10.0f, 10.0f);
    }
}
//Source Used: https://www.youtube.com/watch?v=Mic9ERhr0HA&t=103s
