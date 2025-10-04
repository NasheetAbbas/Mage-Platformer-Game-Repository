using UnityEngine;

public class FireballProperty : MonoBehaviour
{
    [Header("FireBall Properties")]
    public float speed = 15f;
    public float dmg = 1f;
    public float alive_time = 2f;

    [Header("Imports")]
    public Rigidbody2D rb;

    void Start()
    {
        Invoke("MoveAfterSummon",0.25f);
        Invoke("DestroyFireball", alive_time);
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.tag == "enemy")
        {
            Debug.Log(collider.name);
            Destroy(gameObject);
            
        }

        if (collider.gameObject.tag == "Ice" || collider.gameObject.tag == "Ice_DeathBox")
        {
            Destroy(collider);
        }
    }

    public void DestroyFireball()
    {
        Destroy(gameObject);
    }

    private void MoveAfterSummon()
    {
        rb.linearVelocity = transform.right * speed; // Where ever the "right" of the object is, its gonna go in Speed in that direction
    }
}

