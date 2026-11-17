using System;
using UnityEngine;

public class LoopTimer : MonoBehaviour
{
    private Action actionToCall;
    private float delay;


    public void ActivateTimer(float delay, Action actionToCall)
    {
        this.actionToCall = actionToCall;
        this.delay = delay;
        enabled = true;
    }

    private void FixedUpdate()
    {
        delay -= Time.deltaTime;

        if (delay < 0)
        {
            enabled = false;
            actionToCall?.Invoke();
        }
    }
}
