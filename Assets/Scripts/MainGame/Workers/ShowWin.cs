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


    public void Show(decimal win, float speed, TextMeshProUGUI text, Action actionToCall)
    {
        t = 0;
        this.speed = speed;
        amount = win;
        textToChange = text;
        this.actionToCall = actionToCall;
        enabled = true;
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
}
