using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NPC_Dialogue : MonoBehaviour
{
    [Header("Variables")]
    public float DialogueLine = 0f;
    public bool TriggerDisabler = false;

    [Header("Imports")]
    public UIManager ui;
    public TMP_Text Dialogue;
    public Image HappySprite;
    public PlayerController player;
    public PlayerAttackFireBall fb;
    public Elevator elevator;

    private void Start()
    {
        HappySprite.enabled = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            if (!TriggerDisabler)
            {
                ui.ShowDialogueUI();
                DialogueStarter();
                HappySprite.enabled = true;
                Dialogue.text = "Hey! you finally made it!";  //Always the first message
                TriggerDisabler=true;
            }
        }
    }

    public void nextDialogue()
    {
        DialogueLine += 1;
        //this could be done by Switch Case (try it out)
        switch (DialogueLine)
        {
            case 1:
                HappySprite.enabled = false;
                Dialogue.text = "Oh yeah, you might have trouble getting up there by yourself";
                break;
            case 2:

                HappySprite.enabled = true;
                Dialogue.text = "But do not worry! i can help!";
                break;
            case 3:
                HappySprite.enabled = false;
                Dialogue.text = "You might wanna stand still.";
                break;
            case 4:
                ui.ShowOnlyInGameUI();
                HappySprite.enabled = true;
                Dialogue.text = "There you go!";
                break;
            case 5:
                break;
            case >= 6:
                HappySprite.enabled = false;
                DialogueEnder();
                break;
        }
    }

    void DialogueStarter()
    {
        player.rb.linearVelocityX = 0;
        player.rb.linearVelocityY = 0;
        player.enabled = false;
        fb.enabled = false;
    }

    void DialogueEnder()
    {
        ui.ShowOnlyInGameUI();
        player.enabled = true;
        fb.enabled = true;
    }
}


