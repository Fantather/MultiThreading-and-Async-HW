using MultiThreading_and_Async_HW.ArgsClass;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;
using System.Numerics;
using System.Windows.Forms;

namespace MultiThreading_and_Async_HW.NumbersGenerator
{
    internal class NumbersGenerator
    {
        public bool IsNumbersGeneratingPause { get; set; } = false;
        public bool IsNumberFibonacciGeneratingPause { get; set; } = false;

        public event EventHandler<EventArgsNumbersGenerator> NumberGenerated;
        public event EventHandler<EventArgsFibonacciGenerator> FibonacciGenerated;
        public event EventHandler<string> SSSSS;

        public void StartGenerating(ManualResetEventSlim pauseEvent, CancellationToken token, int? min = 2, int? max = null)
        {
            BigInteger num = min ?? 2;
            try
            {
                while (max == null || num <= max)
                {
                    token.ThrowIfCancellationRequested();
                    pauseEvent.Wait(token);
                    NumberGenerated?.Invoke(this, new EventArgsNumbersGenerator(num));
                    Thread.Sleep(500);
                    num++;
                }
            }
            catch (OperationCanceledException) { }
        }

        public void StartGenerateFibonacci(ManualResetEventSlim pauseEvent, CancellationToken token)
        {
            BigInteger a = 0;
            BigInteger b = 1;
            try
            {
                while (true)
                {
                    token.ThrowIfCancellationRequested();
                    pauseEvent.Wait(token);

                    FibonacciGenerated?.Invoke(this, new EventArgsFibonacciGenerator(a));
                    BigInteger next = a + b;
                    a = b;
                    b = next;
                    Thread.Sleep(500);
                }
            }
            catch (OperationCanceledException) { }
        }
    }
}
