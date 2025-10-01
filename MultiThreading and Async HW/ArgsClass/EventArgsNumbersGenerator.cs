using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace MultiThreading_and_Async_HW.ArgsClass
{
    internal class EventArgsNumbersGenerator : EventArgs
    {
        public BigInteger NewNumber { get; private set; }
        public EventArgsNumbersGenerator(BigInteger newNumber)
        {
            NewNumber = newNumber;
        }
    }
}
