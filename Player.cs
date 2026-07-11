using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 10f;

    private float move;
    private bool IsOnFloor;
    private bool IsMoving;

    public Rigidbody2D rb;
    public Animator anim;
    public SpriteRenderer sprite;

    void Update()
    {
        // Movimento horizontal
        move = Input.GetAxis("Horizontal");
        rb.velocity = new Vector2(move * speed, rb.velocity.y);

        // Pulo
        if (Input.GetButtonDown("Jump") && IsOnFloor)
        {
            rb.AddForce(new Vector2(rb.velocity.x, jumpForce), ForceMode2D.Impulse);
            IsOnFloor = false;
        }

        if (move > 0)
        {
            IsMoving = true;
            sprite.flipX = false;
        }
        else if (move < 0)
        {
            IsMoving = true;
            sprite.flipX = true;
        }
        else
        {
            IsMoving = false;
        }

        anim.SetBool("IsMoving", IsMoving);
        anim.SetBool("IsOnFloor", IsOnFloor);

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            // Lógica para quando o jogador colide com um inimigo
            IsOnFloor = true;
        }
    }
}
