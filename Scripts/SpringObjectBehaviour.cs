using UnityEngine;

public class SpringObjectBehaviour : MonoBehaviour
{
    [Header("Spring Properties")]
    public float SpringPower = 20f;
    public bool IsAimingX = false;

    [Header("Imports")]
    public GameManager gm;
    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.tag == "Player")
        {
            if (IsAimingX == true)
            {
                gm.XSpringInteraction(SpringPower);
            }
            else if (IsAimingX == false)
            {
                gm.YSpringInteraction(SpringPower);
            }
        }        
    }

}
