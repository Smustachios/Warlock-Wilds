using System;
using TMPro;
using UnityEngine;

public class WildSymbol : MonoBehaviour
{
    [SerializeField]
    public TextMeshPro MultiplierText;
    [SerializeField]
    public SpriteRenderer SplashRenderer;

    public int Hearts { get; set; }
    public int Multiplier { get; set; }

    private SpriteRenderer[] hearts;
    private SpriteRenderer renderer;


    public void WildSetup(int hearts, int multiplier, Action wildMade)
    {
        Hearts = hearts;
        Multiplier = multiplier;
        ActivateWild();
    }

    public bool RemoveHeart()
    {
        hearts[Hearts].enabled = false;
        Hearts--;

        if (Hearts > 0)
        {
            DisableSplash();
            return false;
        }
        else
        {
            RemoveWild();
            return true;
        }
    }

    public void RemoveWild()
    {
        Destroy(this.gameObject);
    }

    public void DisableSplash()
    {
        renderer.sortingOrder = 4;
        SplashRenderer.enabled = false;
    }

    private void Awake()
    {
        renderer = GetComponent<SpriteRenderer>();
        hearts = GetComponentsInChildren<SpriteRenderer>();
    }

    private void ActivateWild()
    {
        for (int i = 0; i < Hearts; i++)
        {
            hearts[i + 1].GetComponent<SpriteRenderer>().enabled = true;
        }

        renderer.enabled = true;
        MultiplierText.text = $"x{Multiplier}";
    }
}
