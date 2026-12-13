using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class automaticMovementScripr : MonoBehaviour
{
    public float speed = 8f;
    public Vector3 direction = Vector3.forward;

    void Start()
    {
        
    }

    void Update()
    {
        transform.position += direction.normalized * speed * Time.deltaTime;
    }
}
