using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletScript : MonoBehaviour
{
    private Rigidbody2D rb;
    public float speed;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Destroy (gameObject, 5);    
    }

    void Update()
    {
        rb.velocity = transform.up * speed;
    }
}
