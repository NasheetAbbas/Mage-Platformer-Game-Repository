using TMPro;
using UnityEngine;

public class Elevator : MonoBehaviour
{
    [Header("Elevator Properties")]
    public float speed = 5f;    

    [Header("Imports")]    
    public Rigidbody2D rb;
    public NPC_Dialogue dialogue;
    public UIManager ui;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    private void Update()
    {
        if (dialogue.DialogueLine == 4)
        {
            MoveElevator();
        }
    }

    public void MoveElevator()
    {    
        rb.linearVelocity = transform.up * speed;
    }
    public void StopElevator()
    {
        rb.constraints = RigidbodyConstraints2D.FreezeAll;
    }
    

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "ele_stopper")
        {
            Debug.Log("DialogueNumber = "+dialogue.DialogueLine);
            ui.ShowDialogueUI();
            StopElevator();
            dialogue.DialogueLine += 1;
        }
    }
}


