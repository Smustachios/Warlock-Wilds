using System;
using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System.Diagnostics.Metrics;

public class BoardController : MonoBehaviour
{
    public Action ReelsStopped;

    [SerializeField]
    private GameObject[] Rows;

    [SerializeField]
    private GameObject ClubPrefab, DiamondPrefab, HeartPrefab, SpadePrefab, S1Prefab, S2Prefab, S3Prefab, S4Prefab, BonusPrefab, WildPrefab;

    [SerializeField]
    private GameObject[] Scatters;

    public List<GameObject> Wilds = new List<GameObject>();

    private GameObject[,] symbols = new GameObject[5, 3];


    public void SetBoard(Symbol[,] board)
    {
        // Symbol dropping animation delay for reels
        float delay = 0;

        for (int i = 0; i < board.GetLength(0); i++)
        {
            int yPos = 1;

            for (int j = 0; j < board.GetLength(1); j++)
            {
                Symbol virtualSymbol = board[i, j];
                GameObject prefab = Instantiate(GetSymbolType(virtualSymbol.SymbolType), new Vector2(Rows[i].transform.position.x, yPos + 3), ClubPrefab.transform.rotation, Rows[i].transform);
                GameSymbol gs = prefab.GetComponent<GameSymbol>();
                gs.Type = virtualSymbol.SymbolType;
                gs.Coordinates = new Vector2(virtualSymbol.Coordinates.X, virtualSymbol.Coordinates.Y);
                symbols[i, j] = prefab;
                gs.Mover.Move(yPos, delay);
                yPos--;
            }

            delay += 0.01f;
        }
    }

    public void ShowWins(List<WinningCombo> wins)
    {
        for (int i = 0; i < wins.Count; i++) 
        {
            WinningCombo win = wins[i];

            for (int j = 0; j < win.Coordinates.Count; j++)
            {
                // ANIMATION
                SpriteRenderer renderer = symbols[(int)win.Coordinates[j].X, (int)win.Coordinates[j].Y].GetComponent<SpriteRenderer>();
            }
        }
    }

    public void ShowScatters(List<System.Numerics.Vector2> coords)
    {
        foreach (System.Numerics.Vector2 coord in coords)
        {
            SpriteRenderer symbol = symbols[(int)coord.X, (int)coord.Y].GetComponent<SpriteRenderer>();

            symbol.color = Color.red;
        }
    }

    public void ClearWins(List<WinningCombo> wins)
    {
        for (int i = 0; i < wins.Count; i++) 
        {
            WinningCombo wc = wins[i];

            for (int j = 0; j < wc.Coordinates.Count; j++)
            {
                GameObject symbolToClear = symbols[(int)wc.Coordinates[j].X, (int)wc.Coordinates[j].Y];

                if (symbolToClear.GetComponent<GameSymbol>().Type != Symbols.Wild)
                {
                    Destroy(symbolToClear);

                    symbols[(int)wc.Coordinates[j].X, (int)wc.Coordinates[j].Y] = null;
                }
            }
        }

        ClearWilds();
    }

    public void ClearWilds()
    {
        List<GameObject> wildsToRemove = new List<GameObject>();

        // Take hearth away
        for (int i = 0; i < Wilds.Count; i++)
        {
            GameSymbol wildScript = Wilds[i].GetComponent<GameSymbol>();

            SpriteRenderer[] hearts = wildScript.GetComponentsInChildren<SpriteRenderer>();

            hearts[wildScript.Hearts].enabled = false;

            if (wildScript.Hearts <= 1)
            {
                wildsToRemove.Add(wildScript.gameObject);
            }
            else
            {
                wildScript.Hearts--;
            }
        }

        // Remove wilds with no hearts
        for (int i = 0; i < wildsToRemove.Count; i++)
        {
            Wilds.Remove(wildsToRemove[i]);
            GameSymbol wildScript = wildsToRemove[i].GetComponent<GameSymbol>();
            symbols[(int)wildScript.Coordinates.x, (int)wildScript.Coordinates.y] = null;
            Destroy(wildsToRemove[i]);
        }
    }

    // Key = target, Value = symbol to move
    public void MoveSymbols(Dictionary<System.Numerics.Vector2, System.Numerics.Vector2> symbolsToMove)
    {
        foreach (var symbol in symbolsToMove)
        {
            if (symbol.Value == symbol.Key)
            {
                continue;
            }

            GameObject objectToMove = symbols[(int)symbol.Value.X, (int)symbol.Value.Y];
            symbols[(int)symbol.Value.X, (int)symbol.Value.Y] = null;
            symbols[(int)symbol.Key.X, (int)symbol.Key.Y] = objectToMove;

            if (objectToMove != null)
            {
                objectToMove.GetComponent<GameSymbol>().Mover.Move(GetColumnCoord(symbol.Key.Y));
            }
        }
    }

    public void MakeWild(Symbol wild)
    {
        Debug.Log("Inside MakeWild");
        GameObject wildPrefab = Instantiate(WildPrefab, new Vector2(GetRowCoord(wild.Coordinates.X), GetColumnCoord(wild.Coordinates.Y)), WildPrefab.transform.rotation, Rows[(int)wild.Coordinates.X].transform);
        Transform[] hearts = wildPrefab.GetComponentsInChildren<Transform>();
        GameSymbol wildSymbol = wildPrefab.GetComponent<GameSymbol>();

        symbols[(int)wild.Coordinates.X, (int)wild.Coordinates.Y] = wildPrefab;
        wildSymbol.WildSetup(Symbols.Wild, wild.Hearts, wild.Multiplier, new Vector2(wild.Coordinates.X, wild.Coordinates.Y));
        Wilds.Add(wildPrefab);

        for (int i = 0; i < wild.Hearts; i++)
        {
            hearts[i+1].GetComponent<SpriteRenderer>().enabled = true;
        }
    }

    public void ReSpin(Dictionary<System.Numerics.Vector2, Symbols> newSymbols)
    {
        foreach (var symbol in newSymbols)
        {
            GameObject symbolPrefab = Instantiate(GetSymbolType(symbol.Value), new Vector2(GetRowCoord(symbol.Key.X), GetColumnCoord(symbol.Key.Y) + 3), Quaternion.Euler(Vector2.zero), Rows[(int)symbol.Key.X].transform);
            symbolPrefab.GetComponent<GameSymbol>().Mover.Move(GetColumnCoord(symbol.Key.Y));
            symbols[(int)symbol.Key.X, (int)symbol.Key.Y] = symbolPrefab;
        }
    }

    public void ClearBoard()
    {
        for (int i = 0; i < symbols.GetLength(0); i++)
        {
            for (int j = 0; j < symbols.GetLength(1); j++)
            {
                Destroy(symbols[i, j]);
                symbols[i, j] = null; 
            }
        }
    }

    public IEnumerator ActivateScatters(int place, int amount)
    {
        for (int i = place; i < place + amount; i++)
        {
            if (place + amount > 12)
            {
                break;
            }

            Scatters[i].SetActive(true);

            yield return new WaitForSeconds(0.5f);
        }
    }

    public void DeactivateScatters()
    {
        for (int i = 0; i < Scatters.Length; i++)
        {
            Scatters[i].SetActive(false);
        }
    }

    private GameObject GetSymbolType(Symbols symbol)
    {
        switch (symbol)
        {
            case Symbols.Club:
                return ClubPrefab;
            case Symbols.Diamond:
                return DiamondPrefab;
            case Symbols.Heart:
                return HeartPrefab;
            case Symbols.Spade:
                return SpadePrefab;
            case Symbols.S1:
                return S1Prefab;
            case Symbols.S2:
                return S2Prefab;
            case Symbols.S3:
                return S3Prefab;
            case Symbols.S4:
                return S4Prefab;
            case Symbols.Bonus:
                return BonusPrefab;
            case Symbols.Wild:
                return WildPrefab;

            default:
                return ClubPrefab;
        }
    }

    private int GetColumnCoord(float boardCoord)
    {
        if (boardCoord == 0)
        {
            return 1;
        }
        else if (boardCoord == 1)
        {
            return 0;
        }
        else
        {
            return -1;
        }
    }

    private int GetRowCoord(float boardCoord)
    {
        if (boardCoord == 0)
        {
            return -2;
        }
        else if (boardCoord == 1)
        {
            return -1;
        }
        else if (boardCoord == 2)
        {
            return 0;
        }
        else if (boardCoord == 3)
        {
            return 1;
        }
        else
        {
            return 2;
        }
    }
}
