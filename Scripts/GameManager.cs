using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Variables")]
    public float Score = 0f;
    public float Emeralds = 0f;
    public float Keys = 0f;
    public Vector2 RespawnPoint;

    [Header("Imports")]
    public UIManager ui;
    public PlayerController player;
    public PlayerAttackFireBall fb;
    public FireballProperty fbp;

    void Start()
    {
        ui.ShowOnlyInGameUI();
    }

    public void OnDefeatingEnemy(float ENM_Def_Score)
    {
        Score = Score + ENM_Def_Score;
        ui.UpdateScore(Score);
    }

    public void OnTakeDamage(float damage)
    {
        if (player.HP > 0)
        {
            player.HP = player.HP - damage;
            ui.UpdateHealth();
        }
        if (player.HP == 0)
        {
            OnDeath();
        }
    }
    public void OnHealing(float Heal)
    {
        if (player.HP != player.MaxHP)
        {
            player.HP = player.HP + Heal;
        }
        ui.UpdateHealth();
    }

    public void OnCollectingEmer(float CoinValue)
    {
        Score = Score + CoinValue;
        Emeralds = Emeralds + CoinValue;        
        ui.UpdateEmeralds(Emeralds);
        ui.UpdateScore(Score);
    }

    public void OnCollectingKey(float keyval)
    {
        Keys = Keys + keyval;
    }

    public void OnDeath()
    {
        Debug.Log("You should be dead");
        ui.ShowOnlyDeathUI();
        fb.enabled = false;
        player.animator.SetBool("isHurt", true);
        player.enabled = false;        
    }

    public void Respawn()
    {
        player.transform.position = RespawnPoint;
        ui.UpdateHealth();
        player.AnimTakeDmg();
    }

    public void IceHPSys(float HP)
    {
        HP = HP - fbp.dmg;
    }

    public void YSpringInteraction(float Yspr_pow)
    {
        player.rb.linearVelocity = new Vector2(player.rb.linearVelocityX, Yspr_pow);
    }

    public void XSpringInteraction(float Xspr_pow)
    {
        player.rb.linearVelocity = new Vector2(player.rb.linearVelocityX*Xspr_pow, player.rb.linearVelocityY);
    }
    public void onRestart()
    {
        Debug.Log("It should restart now");
        Scene currentscene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentscene.name);
        ui.ShowOnlyInGameUI();
    }

    public void OnWin()
    {
        ui.ShowOnlyWinUI();
        fb.enabled = false;
        player.enabled = false;
    }
}
