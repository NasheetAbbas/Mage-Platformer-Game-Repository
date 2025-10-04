using UnityEngine;

public class KeyBlock : MonoBehaviour
{
    public GameManager gm;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            if (gm.Keys != 0 ){
                gm.Keys = gm.Keys - 1;
                Destroy(gameObject);
            }
        }
    }
}
