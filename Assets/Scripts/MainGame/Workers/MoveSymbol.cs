using System;
using UnityEngine;
using UnityEngine.Events;

public class MoveSymbol : MonoBehaviour
{
    [SerializeField]
    private float speed = 1f;

    private Transform _transform;
    private float targetPos;
    private float t = 0;
    private float stopper = 0;
    private float offSet = -0.1f;


    private void Awake()
    {
        _transform = GetComponent<Transform>();
    }

    public void Move(float endPos, float delay)
    {
        targetPos = endPos + offSet;
        this.enabled = true;
        stopper = delay;
    }

    public void Move(float endPos)
    {
        targetPos = endPos + offSet;
        this.enabled = true;
    }

    private void FixedUpdate()
    {   
        stopper -= Time.deltaTime;

        if (stopper <= 0)
        {
            _transform.position = new Vector2(_transform.position.x, Mathf.Lerp(_transform.position.y, targetPos, t));
            t += speed * Time.deltaTime;

            if (_transform.position.y <= targetPos - offSet)
            {
                _transform.position = new Vector2(_transform.position.x, targetPos - offSet);
                stopper = 0;
                this.enabled = false;
            }
        }
    }
}
