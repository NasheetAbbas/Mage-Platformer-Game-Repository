using UnityEngine;
using UnityEngine.Rendering;

public class EnemyController : MonoBehaviour
{
    //idea: Make a list where you can put multiple patrol points, to which the enemy will travel to
    public float Speed = 5f;
    public float Damage = 1f;
    public float Health = 1f;
    public float ScoreOnDefeat = 10f;

    public bool facingright;

    public Transform[] PatrolPoints;

    //import
    public GameManager gm;
    public Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }


    void Update()
    {
        //move forward at all time
        moveforward();
    }

    void moveforward()
    {
        rb.linearVelocity = transform.right * Speed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "en_turner")
        {
            flip();
        }

        if (collision.gameObject.tag == "Player")
        {
            gm.OnTakeDamage(Damage);
            flip();
        }

        if (collision.gameObject.tag == "Fire")
        {
            if (Health > 1)
            {
                Health = Health - 1f;
            }
            else if (Health == 1)
            {
                Destroy(gameObject);
                //instantiate fire explosion
                gm.OnDefeatingEnemy(ScoreOnDefeat);

            }
        }

        void flip()
        {
            //Whenever player is flipped, value of flip changes to "Not facing right"
            facingright = !facingright;
            transform.Rotate(0f, 180f, 0f);
        }
    }
}
