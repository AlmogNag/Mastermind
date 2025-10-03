using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex02
{
    internal class Result
    {
        public string m_Result { get; }

        public Result(Pin pin,Pin target)
        {
            m_Result = CalculateResult (pin.m_PinValue,  target.m_PinValue);
        }

        private string CalculateResult(string i_guessValue, string i_targetValue)
        {
            int    correctLetters = 0;
            int    missPlaceLetters = 0; 
            bool[] isUsedInTarget = new bool[i_targetValue.Length];
            bool[] isUsedInGuess = new bool[i_guessValue.Length];

            for (int i = 0; i < i_guessValue.Length; i++)
            {
                if (i_guessValue[i] == i_targetValue[i])
                {
                    correctLetters++;
                    isUsedInGuess[i] = true;
                    isUsedInTarget[i] = true;
                }
            }
            
            for (int i = 0;i < i_guessValue.Length;i++)
            {
                if (!isUsedInGuess[i])
                {
                    for (int j = 0; j < i_guessValue.Length; j++)
                    {
                        if (!isUsedInTarget[j] && i_guessValue[i] == i_targetValue[j])
                        {
                            missPlaceLetters++;
                            isUsedInTarget[j] = true; ;
                            break;
                        }
                    }
                }
            }
            return new string ('V', correctLetters) + new string ('X', missPlaceLetters);
        }

        public string GetResult()
        {
            return m_Result;
        }

    }
}
