using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    //Note to self: A UI manager doesnt SHOW the UI, it only has functions that the game manager accesses TO show the UI.

    //Access to UI Panels
    [Header("Panels")]
    public GameObject DeathUIPanel;
    public GameObject InGameUIPanel;
    public GameObject WinUIPanel;
    public GameObject DialogueUIPanel;

    //TMP Texts (Texts that will be imported into code)
    [Header("InGame UI")]
    public TMP_Text Ingame_TotalScore;
    public TMP_Text Health;
    public TMP_Text Emeralds;

    [Header("OnDeath UI")]
    public TMP_Text OnDeath_TotalScore;

    [Header("OnWin UI")]
    public TMP_Text OnWin_TotalScore;


    [Header("Imports")]
    public PlayerController playerController;
    public GameManager gameManager;

    public void UpdateHealth()
    {
        Health.text = "" + playerController.HP;
    }

    public void UpdateEmeralds(float emr)
    {
        Emeralds.text = "" + emr;
    }

    public void UpdateScore(float score) {
        Ingame_TotalScore.text = "" + score;
        OnDeath_TotalScore.text = "" + score;
        OnWin_TotalScore.text = "" + score;

    }

    public void ShowOnlyDeathUI()
    {
        DeathUIPanel.SetActive(true);
        InGameUIPanel.SetActive(false);
        WinUIPanel.SetActive(false);
        DialogueUIPanel.SetActive(false);
    }

    public void ShowOnlyInGameUI()
    {
        DeathUIPanel.SetActive(false);
        InGameUIPanel.SetActive(true);
        WinUIPanel.SetActive(false);
        DialogueUIPanel.SetActive(false);
    }
    public void ShowOnlyWinUI()
    {
        DeathUIPanel.SetActive(false);
        InGameUIPanel.SetActive(false);
        WinUIPanel.SetActive(true);
        DialogueUIPanel.SetActive(false);
    }

    public void ShowDialogueUI()
    {
        DeathUIPanel.SetActive(false); //If they somehow fall in a dialogue trigger while dying, overwrite dying UI
        DialogueUIPanel.SetActive(true);
    }

}
    
