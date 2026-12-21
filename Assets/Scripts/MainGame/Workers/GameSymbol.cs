using System;
using TMPro;
using UnityEngine;

public class GameSymbol : MonoBehaviour
{
    public MoveSymbol Mover { get; private set; }
    private WinAnim winAnim;
    private DestroySymbol destroySymbol;
    public Symbols Type {  get; set; }

    public void Awake()
    {
        Mover = GetComponent<MoveSymbol>();
        winAnim = GetComponent<WinAnim>();
        destroySymbol = GetComponent<DestroySymbol>();
    }

    public void WildSetup(Symbols type, int hearts, int multiplier, Action wildMade)
    {
        Type = type;
        GetComponent<WildSymbol>().WildSetup(hearts, multiplier, wildMade);
    }

    public void StartWinAnim()
    {
        winAnim.StartAnim(Type == Symbols.Wild);
    }

    public void RemoveSymbol()
    {
        destroySymbol.Remove();
    }
}
