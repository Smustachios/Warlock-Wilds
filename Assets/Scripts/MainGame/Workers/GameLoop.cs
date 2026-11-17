using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameLoop : MonoBehaviour
{
    public Action reelsStopped;
    public Action winsShown;
    public Action totalWinShown;
    public Action symbolsMoved;
    public Action wildMade;
    public Action boardCleaned;
    public Action wildCleared;
    private GameManager gm;
    private BoardController boardController;
    private List<FullSpin> spinsToPlay;
    private int respinTracker = 0;
    private decimal totalWin = 0;


    private void Awake()
    {
        boardController = GetComponent<BoardController>();
        gm = gameObject.GetComponent<GameManager>();
    }

    public void OnEnable()
    {
        reelsStopped += ShowWin;
        winsShown += ShowTotalWin;

        totalWinShown += ClearWins;
        boardCleaned += ClearWilds;

        wildCleared += MoveSymbols;

        symbolsMoved += MakeWild;
        wildMade += Respin;
    }

    public void PlaySpins(List<FullSpin> spins)
    {
        respinTracker = 0;

        spinsToPlay = spins;

        boardController.SetBoard(spinsToPlay[0].initBoard, reelsStopped);
    }

    public void ShowWin()
    {
        if (respinTracker >= spinsToPlay.Count)
        {
            gm.finishedSpins?.Invoke();
        }
        else if (spinsToPlay[respinTracker].wins.Count > 0)
        {
            totalWin += spinsToPlay[respinTracker].totalWin;
            boardController.ShowWins(spinsToPlay[respinTracker].wins, winsShown);
        }
        else
        {
            gm.finishedSpins?.Invoke();
        }
    }

    private void ShowTotalWin()
    {
        gm.ShowTotalWin(totalWin, totalWinShown);
    }

    public void ClearWins()
    {
        totalWin = 0;
        gm.ClearSpinWin();
        boardController.ClearWins(spinsToPlay[respinTracker].wins, boardCleaned);
    }

    private void ClearWilds()
    {
        boardController.ClearWilds(wildCleared);
    }

    private void MoveSymbols()
    {
        boardController.MoveSymbols(spinsToPlay[respinTracker].movedSymbols, symbolsMoved);
    }

    private void MakeWild()
    {
        if (spinsToPlay[respinTracker].wild.SymbolType == Symbols.Wild)
        {
            boardController.MakeWild(spinsToPlay[respinTracker].wild, wildMade);
        }
        else
        {
            Respin();
        }
    }

    private void Respin()
    {
        boardController.ReSpin(spinsToPlay[respinTracker].newSymbols, reelsStopped);
        respinTracker++;
    }
}
