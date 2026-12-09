using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using System.Text;

namespace AKvelonAsessesment
{
    public class FizzBuzzOutput
    {
        public FizzBuzzOutput(string outputString, int count)
        {
            OutputString = outputString;
            Count = count;
        }

        public string OutputString { get; }

        public int Count { get; }

        public override string ToString()
        {
            return $"OutputString: {OutputString}, Count: {Count}";
        }
    }
}

