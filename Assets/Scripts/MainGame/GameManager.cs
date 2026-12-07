using NUnit.Framework.Interfaces;
using System;
using UnityEngine;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{
    public Action finishedSpins;

    [SerializeField]
    private CanvasController canvasController;
    [SerializeField]
    private GameObject FakeBoard;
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
    private int bonusLevel = 1;
    private decimal totalWin = 0;
    private decimal spinWin = 0;
    private bool autoSpinEnabled = false;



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
        FakeBoard.SetActive(false);
    }

    public void AutoSpinButton()
    {
        autoSpinEnabled = !autoSpinEnabled;
        canvasController.AutoSpin(autoSpinEnabled);
    }

    public void Spin()
    {
        canvasController.DeactivateSplashes();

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
            canvasController.SetFreespinsLeft($"{freespinsLeft - freespinTracker - 1}");

            boardController.ClearBoard();

            gameLoop.PlaySpins(spinData.Freespins[freespinTracker].Spins);
        }
    }

    public void ShowTotalWin(decimal spinWin, Action actionToCall)
    {
        this.spinWin = spinWin;
        canvasController.ShowSpinWin(spinWin, bankrollManager.Bet, actionToCall);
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

            if (autoSpinEnabled)
            {
                stopper.ActivateTimer(0.25f, Spin);
            }
        }
    }

    private void CheckBonusScatters()
    {
        int newScatters = spinData.Freespins[freespinTracker].Scatters.Lenght;

        levelScatters += newScatters;

        if (newScatters > 0 && bonusLevel < 4)
        {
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
            canvasController.ActivateExtraFsSplash();
        }

        freespinTracker++;

        if (freespinTracker == spinData.Freespins.Count)
        {
            FinishBonus();
        }
        else
        {
            isSpinning = false;

            if (canvasController.ExtraSpinsSplash.activeSelf)
            {
                stopper.ActivateTimer(2f, startNewFreespin);
            }
            else
            {
                stopper.ActivateTimer(0.5f, startNewFreespin);
            }
        }
    }

    private void StartBonusAnim()
    {
        boardController.ShowScatters(spinData.ScatterPositions, finishBonusAnim);
    }

    private void ShowScatterWin()
    {
        spinWin = spinData.ScatterWin;
        canvasController.ShowSpinWin(spinWin, bankrollManager.Bet, finishedBonusWin);
    }
    private void SetUpBonus()
    {
        ClearSpinWin();

        canvasController.ActivateFreespinsSplash();
        freespinsLeft = 5;

        playingBonus = true;
        isSpinning = false;
    }

    private void FinishBonus()
    {
        canvasController.SetFreespinsLeft("");
        canvasController.ActivateFinishFsSplash(freespinTracker, totalWin);

        totalWin = 0;
        canvasController.SetTotalWin("");

        levelScatters = 0;
        freespinTracker = 0;
        freespinsLeft = 0;
        bonusLevel = 1;

        boardController.DeactivateScatters();

        playingBonus = false;
        isSpinning = false;
    }
}
