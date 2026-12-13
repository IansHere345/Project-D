using UnityEngine;

public class jumpPadScript : MonoBehaviour
{
    public float jumpForce;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.TryGetComponent(out Rigidbody rb))
        {
            rb.AddForce(transform.up * jumpForce);
        }
    }
}
//Source Used: https://www.youtube.com/watch?v=_7aRtBcmR6g
