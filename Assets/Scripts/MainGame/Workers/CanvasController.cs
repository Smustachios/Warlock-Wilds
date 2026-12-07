using System;
using TMPro;
using UnityEngine;

public class CanvasController : MonoBehaviour
{
    public GameObject ExtraSpinsSplash;

    [SerializeField]
    private TextMeshProUGUI SpinWin;
    [SerializeField]
    private TextMeshProUGUI TotalWin;
    [SerializeField]
    private TextMeshProUGUI Bankroll;
    [SerializeField]
    private TextMeshProUGUI FreespinsLeft;
    [SerializeField]
    private GameObject FreespinsSplash;
    [SerializeField]
    private GameObject FinishFsSplash;
    [SerializeField]
    private TextMeshProUGUI FsPlayedText;
    [SerializeField]
    private TextMeshProUGUI AmountWonText;
    [SerializeField]
    private GameObject FsLeft;
    [SerializeField]
    private TextMeshProUGUI AutoSpinText;
    private ShowWin showWin;


    private void Awake()
    {
        showWin = GetComponent<ShowWin>();
    }

    public void ShowSpinWin(decimal win, decimal bet, Action actionToCall)
    {
        showWin.Show(win, bet, SpinWin, actionToCall);
    }

    public void ClearSpinWin()
    {
        SpinWin.text = "";
    }

    public void SetTotalWin(string text)
    {
        TotalWin.text = text;
    }

    public void SetBankroll(string text)
    {
        Bankroll.text = text;
    }

    public void ActivateFreespinsSplash()
    {
        FreespinsSplash.SetActive(true);
        FsLeft.SetActive(true);
    }

    public void ActivateExtraFsSplash()
    {
        ExtraSpinsSplash.SetActive(true);
    }

    public void ActivateFinishFsSplash(int fsAmount, decimal win)
    {
        FsPlayedText.text = fsAmount.ToString();
        AmountWonText.text = decimal.Round(win, 2).ToString();
        FinishFsSplash.SetActive(true);
        FsLeft.SetActive(false);
    }

    public void DeactivateSplashes()
    {
        FreespinsSplash.SetActive(false);
        ExtraSpinsSplash.SetActive(false);
        FinishFsSplash.SetActive(false);
    }

    public void SetFreespinsLeft(string text) 
    {
        FreespinsLeft.text = text;
    }

    public void AutoSpin(bool enabled)
    {
        if (enabled) 
        {
            AutoSpinText.text = "ON";
        }
        else
        {
            AutoSpinText.text = "AUTO";
        }
    }
}
