using UnityEngine;
using System.Collections;

public class playerHealthScript : MonoBehaviour
{
    private Rigidbody rb;
    private bool gameOver = false;
    public playerMovementScript playerMovement; // Reference to the PlayerMovement script
    public float respawnDelay; // Delay before respawning the player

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
            TakeDamage(); // Calls TakeDamage() when the tags meet
        }
    }

    public void TakeDamage()
    {
        if (gameOver)
            return;

        GameManager.Instance.LoseLife(); // Calls the LoseLife() function from the GameManager script

        if (GameManager.Instance.lives > 0)
        {
            Respawn(); // Calls the Respawn() function to respawn the player if lives are still avalaible
        }
        else
        {
            gameOver = true;
            GameManager.Instance.GameOver(); //Unless lives are gone
        }
    }
    void Respawn()
    {
        playerMovement.enabled = false; // Disable player movement
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.position = new Vector3(0.0f, 10.0f, 10.0f);
        StartCoroutine(MovementDelay());
    }
    IEnumerator MovementDelay()
    {
        yield return new WaitForSeconds(respawnDelay);
        playerMovement.enabled = true; // Enable player movement after the delay
    }
}
//Sources Used: https://www.youtube.com/watch?v=Mic9ERhr0HA&t=103s
// https://docs.unity.com/en-us/engine/6000.0/script-reference/unityengine/monobehaviour/startcoroutine
