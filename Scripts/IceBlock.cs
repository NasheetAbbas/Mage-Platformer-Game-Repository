using UnityEngine;

public class IceBlock : MonoBehaviour
{
    [Header("IceBlock Properties")]
    public float HP = 1f;

    [Header("Imports")]
    public GameManager gm;
    public FireballProperty fbp;
    private void OnTriggerEnter2D (Collider2D collision)
    {
        if (collision.gameObject.tag == "Fire")
        {
            if (HP <= 1f){
                Destroy(gameObject);
            }

            else
            {                
                HP = HP - fbp.dmg;          
            }
        }
    }  


    
}
