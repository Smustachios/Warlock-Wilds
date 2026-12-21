using System;
using UnityEngine;

public class WinAnim : MonoBehaviour
{
    [SerializeField]
    private SpriteRenderer splashRenderer;
    private SpriteRenderer _renderer;
    private Transform _transform;
    private float timeBetweenFrames = 0.2f;
    private int frameCount = 3;
    private int frameTracker = 0;
    private float timer = 0;
    private Vector3 scaler = new Vector3(0.01f, 0.01f);


    public void StartAnim(bool isWild)
    {
        splashRenderer.enabled = true;
        splashRenderer.sortingOrder = 6;
        _renderer.sortingOrder = 7;
        frameTracker = 0;

        if (isWild)
        {
            GetComponent<WildSymbol>().RaiseSortingLayers();
        }

        enabled = true;
    }

    private void Awake()
    {
        _transform = GetComponent<Transform>();
        _renderer = GetComponent<SpriteRenderer>();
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
