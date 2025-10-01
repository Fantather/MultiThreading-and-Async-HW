using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace MultiThreading_and_Async_HW.ArgsClass
{
    internal class EventArgsFibonacciGenerator : EventArgs
    {
        public BigInteger NewNumber { get; private set; }
        public EventArgsFibonacciGenerator(BigInteger fibonacciNumber)
        {
            NewNumber = fibonacciNumber;
        }
    }
}
