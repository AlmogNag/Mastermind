using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex02
{
    internal class Pin
    {
        public string m_PinValue { get; }

        public Pin(string Pin)
        {
            m_PinValue = Pin; 
        }

        public static Pin GenerateTargetPin()
        {
            Random     rng = new Random();
            string     allowedLetters = GameConstants.k_AllowedLetters;  
            int        SequenceLength = GameConstants.k_ExpectedLength;
            List<char> poolOfLettersList = allowedLetters.ToList();
            char[]     charsOfGeneratedCode = new char[SequenceLength];
            int        randomIndex;
            string     generatedCode;

            for (int i = 0; i < SequenceLength; i++)
            {
                randomIndex = rng.Next(poolOfLettersList.Count);
                charsOfGeneratedCode[i] = poolOfLettersList[randomIndex];
                poolOfLettersList.RemoveAt(randomIndex);
            }

            generatedCode = new string(charsOfGeneratedCode);
            return new Pin(generatedCode);
        }

    }
}
