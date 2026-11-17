using UnityEngine;

public class BonusSymbol : MonoBehaviour
{
    private Animator animator;


    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void Blink()
    {
        animator.SetBool("Open", true);
    }
}
