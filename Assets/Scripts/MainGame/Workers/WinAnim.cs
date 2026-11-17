using System;
using UnityEngine;

public class WinAnim : MonoBehaviour
{
    [SerializeField]
    private SpriteRenderer renderer;
    private Transform _transform;
    private float timeBetweenFrames = 0.2f;
    private int frameCount = 3;
    private int frameTracker = 0;
    private float timer = 0;
    private Vector3 scaler = new Vector3(0.1f, 0.1f);


    public void StartAnim()
    {
        renderer.enabled = true;
        frameTracker = 0;

        enabled = true;
    }

    private void Awake()
    {
        _transform = GetComponent<Transform>();
    }

    private void FixedUpdate()
    {
        timer += Time.deltaTime;

        if (timer > timeBetweenFrames)
        {
            _transform.localScale += scaler;
            frameTracker++;
            timer = 0;

            if (frameTracker > frameCount)
            {
                _transform.localScale = Vector3.one;
                enabled = false;
            }
        }
    }
}
