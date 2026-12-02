using NUnit.Framework.Interfaces;
using System;
using UnityEngine;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{
    public Action finishedSpins;

    [SerializeField]
    private CanvasController canvasController;
    private LoopTimer stopper;
    private GameLoop gameLoop;
    private Simulator simulator;
    private BoardController boardController;
    private BankrollManager bankrollManager;
    private SpinData spinData;
    private bool isSpinning = false;
    private bool playingBonus = false;
    private Action finishBonusAnim;
    private Action finishedBonusWin;
    private Action finishedCollectingScatters;
    private Action startNewFreespin;
    private int freespinTracker = 0;
    private int freespinsLeft = 5;
    private int levelScatters = 0;
    private int totalScatters = 0;
    private int bonusLevel = 1;
    private decimal totalWin = 0;
    private decimal spinWin = 0;



    private void Awake()
    {
        simulator = new Simulator();
        boardController = GetComponent<BoardController>();
        bankrollManager = GetComponent<BankrollManager>();
        gameLoop = GetComponent<GameLoop>();
        stopper = GetComponent<LoopTimer>();

        canvasController.SetBankroll($"{decimal.Round(bankrollManager.Bankroll, 2)}");
    }

    private void OnEnable()
    {
        finishedSpins += FinishSpin;
        finishBonusAnim += ShowScatterWin;
        finishedBonusWin += SetUpBonus;
        finishedCollectingScatters += FinishScatterCheck;
        startNewFreespin += Spin;
    }

    public void SpinButton()
    {
       Spin();
    }

    public void Spin()
    {
        canvasController.SetFreespinsMessage("");

        if (!isSpinning && !playingBonus)
        {
            isSpinning = true;

            boardController.ClearBoard();

            bankrollManager.Bankroll -= (decimal)bankrollManager.Bet;
            canvasController.SetBankroll($"{decimal.Round(bankrollManager.Bankroll, 2)}");

            spinData = simulator.Spin();

            gameLoop.PlaySpins(spinData.RegularSpins);
        }
        else if (!isSpinning && playingBonus)
        {
            isSpinning = true;

            canvasController.SetFreespinsMessage("");
            canvasController.SetFreespinsLeft($"{freespinsLeft - freespinTracker - 1}");

            boardController.ClearBoard();

            gameLoop.PlaySpins(spinData.Freespins[freespinTracker].Spins);
        }
    }

    public void ShowTotalWin(decimal spinWin, Action actionToCall)
    {
        this.spinWin = spinWin;
        canvasController.ShowSpinWin(spinWin, actionToCall);
    }

    public void ClearSpinWin()
    {
        canvasController.ClearSpinWin();
        UpdateSpinWin();
    }

    private void UpdateSpinWin()
    {
        bankrollManager.Bankroll += spinWin;
        canvasController.SetBankroll($"{decimal.Round(bankrollManager.Bankroll, 2)}");

        totalWin += spinWin;
        canvasController.SetTotalWin($"{decimal.Round(totalWin, 2)}");

        spinWin = 0;
    }

    private void FinishSpin()
    {
        if (playingBonus)
        {
            CheckBonusScatters();
        }
        else if (spinData.BonusHit)
        {
            StartBonusAnim();
        }
        else
        {
            totalWin = 0;
            canvasController.SetTotalWin("");
            isSpinning = false;
        }
    }

    private void CheckBonusScatters()
    {
        int newScatters = spinData.Freespins[freespinTracker].Scatters.Lenght;

        levelScatters += newScatters;

        if (newScatters > 0 && bonusLevel < 4)
        {
            totalScatters += newScatters;

            boardController.ActivateScatters(spinData.Freespins[freespinTracker].Scatters, finishedCollectingScatters);
        }
        else
        {
            FinishScatterCheck();
        }
    }

    private void FinishScatterCheck()
    {
        if (levelScatters >= 4 && bonusLevel < 4)
        {
            bonusLevel++;
            freespinsLeft += 2;
            levelScatters -= 4;
            canvasController.SetFreespinsMessage("2 extra spins won!");
        }

        freespinTracker++;

        if (freespinTracker == spinData.Freespins.Count)
        {
            FinishBonus();
        }
        else
        {
            isSpinning = false;
            stopper.ActivateTimer(1.0f, startNewFreespin);
        }
    }

    private void StartBonusAnim()
    {
        boardController.ShowScatters(spinData.ScatterPositions, finishBonusAnim);
    }

    private void ShowScatterWin()
    {
        spinWin = spinData.ScatterWin;
        canvasController.ShowSpinWin(spinWin, finishedBonusWin);
    }
    private void SetUpBonus()
    {
        ClearSpinWin();

        canvasController.SetFreespinsMessage("5 freespins won!!");
        freespinsLeft = 5;

        playingBonus = true;
        isSpinning = false;
    }

    private void FinishBonus()
    {
        canvasController.SetFreespinsLeft("");
        canvasController.SetFreespinsMessage($"{spinData.Freespins.Count} freespins won {totalWin}!!");

        totalWin = 0;
        canvasController.SetTotalWin("");

        levelScatters = 0;
        freespinTracker = 0;
        freespinsLeft = 0;
        bonusLevel = 1;

        boardController.DeactivateScatters();
        totalScatters = 0;

        playingBonus = false;
        isSpinning = false;
    }
}
