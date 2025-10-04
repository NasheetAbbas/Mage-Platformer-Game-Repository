using UnityEngine;

public class CollectableManager : MonoBehaviour
{
    [Header("Values")]
    public float CoinValue = 1;
    public float HealValue = 0;
    public float Keyvalue = 0;
    public bool Is_FinishLine = false;

    [Header("Imports")]
    public GameManager gameManager;
    public UIManager uiManager;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {            
            Destroy(gameObject);
            gameManager.OnCollectingEmer(CoinValue);
            gameManager.OnHealing(HealValue);
            gameManager.OnCollectingKey(Keyvalue);

            if (Is_FinishLine == true) 
            {
                gameManager.OnWin();
            }
        }
        
    }


}
