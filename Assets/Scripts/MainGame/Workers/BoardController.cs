using System;
using UnityEngine;
using System.Collections.Generic;

public class BoardController : MonoBehaviour
{
    [SerializeField]
    private SpriteRenderer Blackout;

    [SerializeField]
    private GameObject[] Rows;

    [SerializeField]
    private GameObject ClubPrefab, DiamondPrefab, HeartPrefab, SpadePrefab, 
        S1Prefab, S2Prefab, S3Prefab, S4Prefab, BonusPrefab, WildPrefab;

    [SerializeField]
    private GameObject[] Scatters;
    [SerializeField]
    private ScatterLightning ScatterLightning;

    private LoopTimer stopper;
    private Action winAnimsFinished;
    private Action winlineShown;
    private Action scatterCheckFinished;
    private Action finishedLightning;
    private List<GameObject> Wilds = new List<GameObject>();
    private GameObject[,] symbols = new GameObject[5, 3];
    private int winlineTracker = 0;
    private List<WinningCombo> spinWins;
    private WinningCombo scatters;
    private int topScatterTracker;
    private int scatterIndex;


    private void Awake()
    {
        stopper = GetComponent<LoopTimer>();    
    }

    private void OnEnable()
    {
        winlineShown += StartNextWinlineAnim;
        finishedLightning += ActivateLightning;
    }

    public void SetBoard(Symbol[,] board, Action reelsStopped)
    {
        Wilds.Clear();

        // Symbol dropping animation delay for reels
        float delay = 0;

        for (int i = 0; i < 5; i++)
        {
            int yPos = 1;

            for (int j = 0; j < 3; j++)
            {
                Symbol virtualSymbol = board[i, j];
                GameObject prefab = Instantiate(GetSymbolType(virtualSymbol.SymbolType), 
                    new Vector2(Rows[i].transform.position.x, yPos + 3), ClubPrefab.transform.rotation, Rows[i].transform);
                GameSymbol gs = prefab.GetComponent<GameSymbol>();
                gs.Type = virtualSymbol.SymbolType;
                symbols[i, j] = prefab;

                gs.Mover.Move(yPos, delay);
                yPos--;

                if (i == 4 && j == 2)
                {
                    stopper.ActivateTimer(1f, reelsStopped);
                }
            }

            delay += 0.02f;
        }
    }

    public void ShowWins(List<WinningCombo> wins, Action allWinsShown)
    {
        winAnimsFinished = allWinsShown;
        winlineTracker = 0;
        spinWins = wins;

        if (wins.Count > 0)
        {
            Blackout.color = new Color(0, 0, 0, 0.9f);
            Blackout.sortingOrder = 5;
        }

        StartNextWinlineAnim();
    }

    public void StartNextWinlineAnim()
    {
        if (winlineTracker >= spinWins.Count)
        {
            Blackout.color = new Color(0, 0, 0, 0.65f);
            Blackout.sortingOrder = 1;
            winAnimsFinished?.Invoke();
        }
        else
        {
            ShowLineWin(spinWins[winlineTracker]);
        }
    }

    public void ShowLineWin(WinningCombo winline)
    {
        winlineTracker++;

        for (int i = 0; i < winline.Coordinates.Count; i++)
        {
            symbols[(int)winline.Coordinates[i].X, (int)winline.Coordinates[i].Y].
                GetComponent<GameSymbol>().StartWinAnim();

            if (i == winline.Coordinates.Count - 1)
            {
                stopper.ActivateTimer(1f, winlineShown);
            }
        }
    }

    public void ClearWins(List<WinningCombo> wins, Action boardCleared)
    {
        for (int i = 0; i < wins.Count; i++)
        {
            WinningCombo wc = wins[i];

            for (int j = 0; j < wc.Coordinates.Count; j++)
            {
                GameSymbol symbolToClear = symbols[(int)wc.Coordinates[j].X, (int)wc.Coordinates[j].Y].
                    GetComponent<GameSymbol>();

                if (symbolToClear.Type != Symbols.Wild)
                {
                    symbols[(int)wc.Coordinates[j].X, (int)wc.Coordinates[j].Y] = null;

                    symbolToClear.RemoveSymbol(); 

                    if (i == wins.Count - 1 && j == wc.Coordinates.Count - 1)
                    {
                        boardCleared?.Invoke();
                    }
                }
                else
                {
                    if (i == wins.Count - 1 && j == wc.Coordinates.Count - 1)
                    {
                        boardCleared?.Invoke();
                    }
                }
            }
        }
    }

    public void ClearWilds(Action wildCleared)
    {
        if (Wilds.Count > 0)
        {
            int i = Wilds.Count;

            for (int j = i; j > 0; j--)
            {
                WildSymbol wild = Wilds[i - 1].GetComponent<WildSymbol>();
                bool destroied = wild.RemoveHeart();

                if (destroied)
                {
                    Wilds.RemoveAt(i - 1);
                }

                i--;
            }
        }

        stopper.ActivateTimer(0.5f, wildCleared);
    }

    // Key = target, Value = symbol to move
    public void MoveSymbols(Dictionary<System.Numerics.Vector2, System.Numerics.Vector2> symbolsToMove, Action symbolsMoved)
    {
        foreach (var symbol in symbolsToMove)
        {
            GameSymbol objectToMove = symbols[(int)symbol.Value.X, (int)symbol.Value.Y].GetComponent<GameSymbol>();

            symbols[(int)symbol.Key.X, (int)symbol.Key.Y] = objectToMove.gameObject;
            symbols[(int)symbol.Value.X, (int)symbol.Value.Y] = null;

            objectToMove.Mover.Move(GetColumnCoord(symbol.Key.Y));
        }

        stopper.ActivateTimer(0.5f, symbolsMoved);
    }

    public void MakeWild(Symbol wild, Action wildMade)
    {
        GameObject wildPrefab = Instantiate(WildPrefab, new Vector2(GetRowCoord(wild.Coordinates.X), 
            GetColumnCoord(wild.Coordinates.Y)), WildPrefab.transform.rotation, Rows[(int)wild.Coordinates.X].transform);
        GameSymbol wildSymbol = wildPrefab.GetComponent<GameSymbol>();

        symbols[(int)wild.Coordinates.X, (int)wild.Coordinates.Y] = wildPrefab;
        wildSymbol.WildSetup(Symbols.Wild, wild.Hearts, wild.Multiplier, wildMade);
        Wilds.Add(wildPrefab);

        stopper.ActivateTimer(0.5f, wildMade);
    }

    public void ReSpin(Dictionary<System.Numerics.Vector2, Symbols> newSymbols, Action reelsStopped)
    {
        int i = 0;
        int count = newSymbols.Count;

        foreach (var symbol in newSymbols)
        {
            i++;

            GameObject symbolPrefab = Instantiate(GetSymbolType(symbol.Value), new Vector2(GetRowCoord(symbol.Key.X), 
                GetColumnCoord(symbol.Key.Y) + 3), Quaternion.Euler(Vector2.zero), Rows[(int)symbol.Key.X].transform);
            symbols[(int)symbol.Key.X, (int)symbol.Key.Y] = symbolPrefab;

            symbolPrefab.GetComponent<GameSymbol>().Mover.Move(GetColumnCoord(symbol.Key.Y));

            if (i == count)
            {
                stopper.ActivateTimer(1f, reelsStopped);
            }
        }
    }

    public void ShowScatters(List<System.Numerics.Vector2> coords, Action finishedBonusAnim)
    {
        topScatterTracker = 0;

        foreach (System.Numerics.Vector2 coord in coords)
        {
            BonusSymbol symbol = symbols[(int)coord.X, (int)coord.Y].GetComponent<BonusSymbol>();
            symbol.Blink();
        }

        stopper.ActivateTimer(1f, finishedBonusAnim);
    }

    public void ClearBoard()
    {
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                Destroy(symbols[i, j]);
                symbols[i, j] = null; 
            }
        }
    }

    public void ActivateScatters(WinningCombo scatters, Action scatterCheckFinished)
    {
        this.scatters = scatters;
        scatterIndex = 0;
        this.scatterCheckFinished = scatterCheckFinished;

        ActivateLightning();
    }

    private void ActivateLightning()
    {
        ScatterLightning.ActivateLightning(scatters.Coordinates[scatterIndex]);
        BonusSymbol symbol = symbols[(int)scatters.Coordinates[scatterIndex].X, (int)scatters.Coordinates[scatterIndex].Y].GetComponent<BonusSymbol>();
        symbol.Blink();
        Scatters[topScatterTracker].SetActive(true);
        topScatterTracker++;
        scatterIndex++;

        if (topScatterTracker > 11 || scatterIndex >= scatters.Coordinates.Count)
        {
            stopper.ActivateTimer(0.5f, scatterCheckFinished);
        }
        else
        {
            stopper.ActivateTimer(0.5f, finishedLightning);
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
