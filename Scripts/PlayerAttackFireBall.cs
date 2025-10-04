using UnityEngine;

public class PlayerAttackFireBall : MonoBehaviour
{

    public Transform firePoint;
    public GameObject s_fballprefab;
    public float fireballcounter = 0f;
    

    //import
    public Animator ply_animator;
    public SpriteRenderer spr;


    private void Start()
    {
        ply_animator = GetComponent<Animator>();    
    }
    private void Update()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            if (fireballcounter < 2f)
            {
                ply_animator.SetBool("isShooting", true);                
                Invoke("Shoot", 0f);
                Invoke("StopShootAnim", 0.5f);
                Invoke("FireballReEnabler", 2f);
                fireballcounter = fireballcounter + 1f;
            }
        }
    }

    void Shoot()
    {
        if (fireballcounter < 3f)
        {
            Instantiate(s_fballprefab, firePoint.position, firePoint.rotation); //Instantiate is Unity's "/summon" command            
        }
    }

    void StopShootAnim()
    {
        ply_animator.SetBool("isShooting", false);
    }

    void FireballReEnabler()
    {
        fireballcounter = 0;
    }

}
