using UnityEngine;
using System.Collections;

public class jumpScript : MonoBehaviour
{
    public Vector3 jump;
    public float jumpForce = 3.0f;
    public Animator animator;

    public bool isGrounded;
    Rigidbody rb;
    void Start(){
        rb = GetComponent<Rigidbody>();
        jump = new Vector3(0.0f, 2.0f, 0.0f);
    }

    void OnCollisionStay(Collision collision){
        foreach (ContactPoint contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f && !isGrounded)
            {
            isGrounded = true;

            if (Mathf.Abs(rb.linearVelocity.x) > 0.1f ||
                Mathf.Abs(rb.linearVelocity.z) > 0.1f)
            {
                animator.SetTrigger("run");
            }
            else
            {
                animator.SetTrigger("idle");
            }

            break;
            }
        }
    }
    void OnCollisionExit(Collision collision)
    {
        isGrounded = false;
    }

    void Update(){
        if(Input.GetKeyDown(KeyCode.Space) && isGrounded){

            rb.AddForce(jump * jumpForce, ForceMode.Impulse);
            isGrounded = false;
            animator.SetTrigger("jump");
        }
    }
}
//Source Used: https://stackoverflow.com/questions/58377170/how-to-jump-in-unity-3d
// https://docs.unity.com/en-us/engine/6000.0/script-reference/unityengine/animator/settrigger
