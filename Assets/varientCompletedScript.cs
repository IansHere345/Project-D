using UnityEngine;

public class variantCompletedScript : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.CompleteLevel();
        }
    }
}
