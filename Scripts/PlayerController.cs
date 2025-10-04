using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Analytics;
using UnityEngine.Animations;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{
    [Header("Player Properties")]
    public float MaxHP = 4f;
    public float HP = 4f;
    public float movespd = 5f;
    public float jumpspd = 10f; //should be 4 blocks high
    public bool facingright;

    [Header("Imports")]
    public Rigidbody2D rb;
    public GameManager gm;
    public SpriteRenderer spr;
    public Animator animator;
    public CapsuleCollider2D capsule;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>(); //gets GameObject's Rigid body in rb
        spr = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        capsule = GetComponent<CapsuleCollider2D>();
    }

    void Update()
    {
        //TEST


        // Constantly Updating Variables
        var grounded = Mathf.Abs(rb.linearVelocityY) < 0.1f; //checks if players on ground


        //Key press defines
        bool jumpDown = Input.GetButtonDown("Jump");
        bool attkPress = Input.GetButtonDown("Fire1"); //detects left click


        // X axis movement:
        var moveX = Input.GetAxisRaw("Horizontal");
        rb.linearVelocity = new Vector2(moveX * movespd, rb.linearVelocityY); // Velocity = Vector( velovity in x, velocity in y )

        // X axis dependent sprite change
        if (moveX > 0 && facingright)
        {
            flip();
        }
        if (moveX < 0 && !facingright)
        {
            flip();
        }

        // Y axis becomes Jump when grounded and jump is pressed
        if (jumpDown && grounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocityX, jumpspd);
        }


        // Jump Animation
        if (rb.linearVelocityY > 0.5f)
        {
            StopAnimTakeDmg();
            animator.SetBool("isJumping", true);
        }
        else if (rb.linearVelocityY == 0f)
        {
            animator.SetBool("isJumping", false);
        }
               

    }
    //Capsule Collide with floor
    void OnTriggerEnter2D(Collider2D collision)
    {
        animator.SetBool("isJumping", false);
        //if touch trigger deathbox
        if (collision.gameObject.tag == "deathbox" || collision.gameObject.tag == "Ice_DeathBox")
        {
            if (HP == 1)
            {
                gm.OnDeath();
            }
            else
            {
                HP = HP - 1f;
                gm.Respawn();

            }
        }
    }

    void flip()
    {
        //Whenever player is flipped, value of flip changes to "Not facing right"
        facingright = !facingright;
        transform.Rotate(0f, 180f, 0f);
    }

    public void AnimTakeDmg()
    {
        animator.SetBool("isHurt", true);
        Invoke("StopAnimTakeDmg", 0.5f);
    }
    void StopAnimTakeDmg()
    {
        animator.SetBool("isHurt", false);
    }
}