using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed;
    private Rigidbody2D rb;
    private Animator anim;
    public bool isGamePlayable = true;
    public bool playerCanMove = true;
    private float moveHorizontal;
    private float moveVertical;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }
    
    void Update()
    {
        if (isGamePlayable == true)
        {
            if (playerCanMove == true)
            {
                moveHorizontal = Input.GetAxisRaw("Horizontal");
                moveVertical = Input.GetAxisRaw("Vertical");

                rb.velocity = new Vector2 (moveHorizontal * speed, moveVertical * speed);

                if (moveHorizontal <= -0.1 || moveHorizontal >= 0.1 || moveVertical <= -0.1 || moveVertical >= 0.1)
                {
                    anim.SetBool("isWalking", true);
                }

                else
                {
                    anim.SetBool("isWalking", false);
                }
            }

            else
            {
                moveHorizontal = 0;
                moveVertical = 0;
                rb.velocity = new Vector2 (0, 0);
                anim.SetBool("isWalking", false);
            }

            Vector3 mouseScreen = Input.mousePosition;
            Vector3 mouse = Camera.main.ScreenToWorldPoint(mouseScreen);
            transform.rotation = Quaternion.Euler (0,0,Mathf.Atan2(mouse.y - transform.position.y, mouse.x - transform.position.x) * Mathf.Rad2Deg - 90);
        }
    }
}
