using System;
using UnityEngine;

public class DestroySymbol : MonoBehaviour
{
    public void Remove()
    {
        Destroy(this.gameObject);
    }
}
