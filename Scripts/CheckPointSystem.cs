using UnityEngine;

public class CheckPointSystem : MonoBehaviour
{
    [Header("Variables")]
    public Vector2 checkpoint;
    private float XAxis;
    private float YAxis;

    [Header("Imports")]
    public GameManager gameManager;
    public Animator animator;

    private void Start()
    {
        XAxis = transform.position.x; 
        YAxis = transform.position.y;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            checkpoint = new Vector2(XAxis,YAxis);           
            gameManager.RespawnPoint = checkpoint;
        }

        animator.SetBool("BurnActive", true);
    }
}
