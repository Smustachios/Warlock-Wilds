using System;
using UnityEngine;
using UnityEngine.Rendering;

public class MoveSymbol : MonoBehaviour
{
    public bool lastSymbol = false;
    private Action done;

    [SerializeField]
    private float speed = 1f;
    private Transform _transform;
    private float targetPos;
    private bool moving = false;
    private float t = 0;
    private float stopper = 0;

    private void Awake()
    {
        _transform = GetComponent<Transform>();
    }

    public void Move(float endPos, float delay)
    {
        targetPos = endPos;
        this.enabled = true;
        moving = true;
        stopper = delay;
    }

    public void Move(float endPos)
    {
        targetPos = endPos;
        this.enabled = true;
        moving = true;
    }

    public void MoveLast(float endPos, float delay, Action finished)
    {
        targetPos = endPos;
        this.enabled = true;
        moving = true;
        stopper = delay;
        lastSymbol = true;
        done = finished;
    }

    private void Update()
    {
        if (moving)
        {
            stopper -= Time.deltaTime;

            if (stopper <= 0)
            {
                _transform.position = new Vector2(_transform.position.x, Mathf.Lerp(_transform.position.y, targetPos, t));
                t += speed * Time.deltaTime;

                if (_transform.position.y <= targetPos)
                {
                    _transform.position = new Vector2(_transform.position.x, targetPos);
                    moving = false;
                    this.enabled = false;
                }
                if (lastSymbol)
                {
                    lastSymbol = false;
                    done();
                }
            }
        }
    }
}
