using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;

public class playerMovementScript : MonoBehaviour
{
    public float speed;
    public float rotationSpeed;
    Rigidbody rb;
    Vector3 moveDirection;

    public Animator animator;
    private bool wasMoving = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        float HorizontalMove = 0f;
        float VerticalMove = 0f;

        if (Input.GetKey(KeyCode.W)||Input.GetKey(KeyCode.UpArrow))
        {
            VerticalMove = 1f;
        }
        if (Input.GetKey(KeyCode.S)||Input.GetKey(KeyCode.DownArrow))
        {
            VerticalMove = -1f;
        }
        if (Input.GetKey(KeyCode.A)||Input.GetKey(KeyCode.LeftArrow))
        {
            HorizontalMove = -1f;
        }
        if (Input.GetKey(KeyCode.D)||Input.GetKey(KeyCode.RightArrow))
        {
            HorizontalMove = 1f;
        }
        
        // This makes it so one player uses WASD and the other uses arrow keys with the press of a button in the inspector
        
        moveDirection = new Vector3(HorizontalMove, 0, VerticalMove);
        moveDirection.Normalize();
        
        bool isMoving = moveDirection != Vector3.zero;
        if (isMoving && !wasMoving)
        {
            animator.ResetTrigger("idle");
            animator.SetTrigger("run");
        }
        else if (!isMoving && wasMoving)
        {
            animator.ResetTrigger("run");
            animator.SetTrigger("idle");
        }
        wasMoving = isMoving;

        if (moveDirection != Vector3.zero)
        {
            Quaternion toRotate = Quaternion.LookRotation(moveDirection, Vector3.up);
            transform.rotation = toRotate;

            //Quaternion toRotate = Quaternion.LookRotation(moveDirection, Vector3.up);
            //transform.rotation = Quaternion.RotateTowards(transform.rotation, toRotate, rotationSpeed * Time.deltaTime);

            //The Quaternion skips the rotation so the player faces the direction they want to insantly.
        }
    }
    void FixedUpdate()
    {
    Vector3 velocity = moveDirection * speed;

    rb.linearVelocity = new Vector3
        (
        velocity.x,
        rb.linearVelocity.y,
        velocity.z
        );
    }   
}
