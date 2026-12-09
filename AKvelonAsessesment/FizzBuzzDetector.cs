using System;
using System.Collections.Generic;
using System.Text;

namespace AKvelonAsessesment
{

    public class FizzBuzzDetector
    {
        private const int MinLength = 7;
        private const int MaxLength = 100;


        private static bool IsAlphanumeric(char c)
        {
            return (c >= 'a' && c <= 'z')
                || (c >= 'A' && c <= 'Z')
                || (c >= '0' && c <= '9');
        }

        private static string GetReplacement(int wordNumber)
        {
            bool isFizz = wordNumber % 3 == 0;
            bool isBuzz = wordNumber % 5 == 0;

            if (isFizz && isBuzz)
            {
                return "FizzBuzz";
            }

            if (isFizz)
            {
                return "Fizz";
            }

            return isBuzz ? "Buzz" : null;
        }


        private static bool IsWhitespace(char c)
        {
            return c == ' '
                || c == '\t'
                || c == '\n'
                || c == '\r'
                || c == '\f'
                || c == '\v';
        }


        public FizzBuzzOutput GetOverlappings(string input)
        {


            // that for checking validation of input string,
            // if it is null or length is less than 7 or greater than 100, then throw exception


            if (input == null)
            {
                throw new ArgumentNullException(nameof(input));
            }

            if (input.Length < MinLength || input.Length > MaxLength)
            {
                throw new ArgumentOutOfRangeException(nameof(input));
            }

            
            
            var output = new StringBuilder(input.Length); // for output 
            var wordCounter = 0; // for counting words
            var replacementCounter = 0;
            var position = 0;

            while (position < input.Length)
            {
                var currentChar = input[position];
                if (IsWhitespace(input[position]))
                {
                    output.Append(input[position]);
                    position++;
                    continue;
                }

                var tokenStart = position;
                while (position < input.Length && !IsWhitespace(input[position]))
                {
                    position++;
                }

                var wordStart = tokenStart;
                while (wordStart < position && !IsAlphanumeric(input[wordStart]))
                {
                    wordStart++;
                }

                if (wordStart == position)
                {
                    output.Append(input, tokenStart, position - tokenStart);
                    continue;
                }

                var wordEnd = position;
                while (!IsAlphanumeric(input[wordEnd - 1]))
                {
                    wordEnd--;
                }

                wordCounter++;
                var replacement = GetReplacement(wordCounter);

                output.Append(input, tokenStart, wordStart - tokenStart);

                if (replacement == null)
                {
                    output.Append(input, wordStart, wordEnd - wordStart);
                }
                else
                {
                    output.Append(replacement);
                    replacementCounter++;
                }

                output.Append(input, wordEnd, position - wordEnd);
            }

            return new FizzBuzzOutput(output.ToString(), replacementCounter);
        }
    }
}
