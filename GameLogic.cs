using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex02
{
    internal class GameLogic
    {
        public GameLogic()
        {
            StartGame();
        }

        public void StartGame()
        {
            GameUI       gameUI = new GameUI();
            bool         isKeepPlaying = true;
            bool         isGameWon;
            int          numberOfGuesses;
            List<Pin>    historyOfPins;
            List<Result> historyOfFeedbacks;
            Pin          targetPin;
            Pin          currentPin;
            Result       currentResult;
            int          guessCount = 0;

            while (isKeepPlaying) 
            {
                isGameWon = false;
                numberOfGuesses = gameUI.getNumberOfGuesses();
                historyOfPins = new List<Pin>();
                historyOfFeedbacks = new List<Result>();
                targetPin = Pin.GenerateTargetPin();

                for (int i = 0; i < numberOfGuesses; i++)
                {
                    gameUI.ClearScreen();
                    gameUI.PrintTheBoard(historyOfPins,historyOfFeedbacks); 
                    currentPin = gameUI.GetUserGuess();

                    if (currentPin.m_PinValue == "Q")
                    {
                        gameUI.ClearScreen();
                        gameUI.ShowExit();
                        return;
                    }

                    currentResult = new Result(currentPin, targetPin);
                    historyOfFeedbacks.Add(currentResult);
                    historyOfPins.Add(currentPin);

                    if (currentResult.GetResult() == GameConstants.k_WinResult)
                    {
                        guessCount = i + 1;
                        isGameWon = true;
                        break;
                    }
                }

                gameUI.ClearScreen();
                gameUI.PrintTheBoard(historyOfPins, historyOfFeedbacks);

                if (!isGameWon)
                {
                    gameUI.ShowLose(targetPin.m_PinValue);
                }

                else
                {
                    gameUI.ShowWin(guessCount);
                }

                gameUI.ShowPlayAgain(ref isKeepPlaying);
                if (isKeepPlaying)
                {
                    gameUI.ClearScreen();
                }
                else
                {
                    gameUI.ShowExit();
                }

            }

        }
    }
}
