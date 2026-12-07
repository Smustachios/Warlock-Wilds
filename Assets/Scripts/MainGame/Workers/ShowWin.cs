using System;
using TMPro;
using UnityEngine;

public class ShowWin : MonoBehaviour
{
    [SerializeField]
    private LoopTimer stopper;
    public float speed = 0.5f;
    private decimal amount;
    private float t = 0;
    private Action actionToCall;
    private TextMeshProUGUI textToChange;
    private bool quickShow = false;


    public void Show(decimal win, decimal bet, TextMeshProUGUI text, Action actionToCall)
    {
        t = 0;
        amount = win;
        textToChange = text;
        this.actionToCall = actionToCall;
        quickShow = CalcTime(win, bet);

        if (quickShow)
        {
            textToChange.text = decimal.Round(amount, 2).ToString();
            stopper.ActivateTimer(0.5f, actionToCall);
        }
        else
        {
            enabled = true;
        }
    }

    private void FixedUpdate()
    {
        textToChange.text = Math.Round(Mathf.Lerp(0, (float)amount, t), 2).ToString();
        t += speed * Time.deltaTime;

        if (t > 1)
        {
            enabled = false;
            stopper.ActivateTimer(0.5f, actionToCall);
        }
    }

    private bool CalcTime(decimal win, decimal bet)
    {
        bool b = false;
        decimal result = win / bet;

        if (result < 0.4M)
        {
            b = true;
        }

        return b;
    }
}
