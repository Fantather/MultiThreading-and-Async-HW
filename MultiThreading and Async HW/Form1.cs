using MultiThreading_and_Async_HW;
using MultiThreading_and_Async_HW.ArgsClass;
using MultiThreading_and_Async_HW.NumbersGenerator;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MultiThreading_and_Async_HW
{
    public partial class Form1 : Form
    {
        private NumbersGenerator.NumbersGenerator _numberGenerator;
        
        private Thread _threadGenerateNumbers;
        private ManualResetEventSlim _generateNumberPause = new ManualResetEventSlim(true);
        private CancellationTokenSource _generateNumberCts;

        private Thread _threadGenerateFibonacci;
        private ManualResetEventSlim _generateFibonacciNumberPause = new ManualResetEventSlim(true);
        private CancellationTokenSource _generateFibonacciNumberCts;

        public Form1()
        {
            InitializeComponent();
            _numberGenerator = new NumbersGenerator.NumbersGenerator();

            _numberGenerator.NumberGenerated += OnNumberGenerated;
            _numberGenerator.FibonacciGenerated += OnFibonacciGenerated;
            _numberGenerator.SSSSS += Asssss;
        }

        public void Asssss(object ss, string s)
        {

        }

        /* === Обработчики === */
        // Принять новое число из NumbersGenerator и добавить его в ListBox
        private void OnNumberGenerated(object sender, EventArgs e)
        {
            if (e is EventArgsNumbersGenerator newNum)
            {
                if (numbersList.InvokeRequired)
                {
                    numbersList.BeginInvoke((MethodInvoker)delegate {
                        numbersList.Items.Add(newNum.NewNumber);
                    });
                }
                else
                {
                    numbersList.Items.Add(newNum.NewNumber);
                }
            }
        }

        private void OnFibonacciGenerated(object sender, EventArgs e)
        {
            if (e is EventArgsFibonacciGenerator newNum)
            {
                if (fibonacciNumbersList.InvokeRequired)
                {
                    fibonacciNumbersList.BeginInvoke((MethodInvoker)delegate {
                        fibonacciNumbersList.Items.Add(newNum.NewNumber);
                    });
                }
                else
                {
                    fibonacciNumbersList.Items.Add(newNum.NewNumber);
                }
            }
        }


        // Запустить генерацию чисел
        private void StartGenerateNumbers_Click(object sender, EventArgs e)
        {
            startWorkWithNumbersList();
        }

        private void StartGenerateFibonacci_Click(object sender, EventArgs e)
        {
            startWorksWithFibonacciNumbersList();
        }


        // Приостановить генерацию чисел
        private void PauseGeneratingNumbers_Click(object sender, EventArgs e)
        {
            _generateNumberPause.Reset(); 
        }

        private void PauseGeneratingFibonaciiNumbers_Click(object sender, EventArgs e)
        {
            _generateFibonacciNumberPause.Reset();
        }


        // Возобновить генерацию чисел
        private void ResumeGeneratingNumbers_Click(object sender, EventArgs e)
        {
            _generateNumberPause.Set();
        }

        private void ResumeGeneratingFibonaciiNumbers_Click(object sender, EventArgs e)
        {
            _generateFibonacciNumberPause.Set();
        }


        // Полностью остановить генерацию чисел
        private void BreakGenerateNumbers_Click(object sender, EventArgs e)
        {
            breakGenerateNumbers(_generateNumberCts);
        }

        private void BreakGenerateFibonacciNumbers_Click(object sender, EventArgs e)
        {
            breakGenerateNumbers(_generateFibonacciNumberCts);
        }


        // Перезапустить генерацию чисел
        private void RestartGeneratingNumbers_Click(object sender, EventArgs e)
        {
            restartListBox(_generateNumberCts, _threadGenerateNumbers);

            numbersList.Items.Clear();

            startWorkWithNumbersList();
        }

        private void RestartGeneratingFibonaciiNumbers_Click(object sender, EventArgs e)
        {
            restartListBox(_generateFibonacciNumberCts, _threadGenerateFibonacci);
            
            fibonacciNumbersList.Items.Clear();

            startWorksWithFibonacciNumbersList();
        }


        /* === Вспомогательные методы === */
        private int? ParseValue(string value, string textBoxName)
        {
            if (int.TryParse(value, out var number))
            {
                return number;
            }

            else
            {
                return null;
            }
        }

        // Запустить генерацию простых чисел
        private void startWorkWithNumbersList()
        {
            if (_threadGenerateNumbers != null && _threadGenerateNumbers.IsAlive) return;

            _generateNumberCts = new CancellationTokenSource();
            _generateNumberPause.Set();

            int? minVal = ParseValue(minValue.Text, minValue.Name);
            int? maxVal = ParseValue(maxValue.Text, maxValue.Name);

            _threadGenerateNumbers = new Thread(() => _numberGenerator.StartGenerating(_generateNumberPause, _generateNumberCts.Token, minVal, maxVal));
            _threadGenerateNumbers.IsBackground = true;
            _threadGenerateNumbers.Start();
        }

        // Запустить генерацию чисел фибоначчи
        private void startWorksWithFibonacciNumbersList()
        {
            if (_threadGenerateFibonacci != null && _threadGenerateFibonacci.IsAlive) return;

            _generateFibonacciNumberCts = new CancellationTokenSource();
            _generateFibonacciNumberPause.Set();

            _threadGenerateFibonacci = new Thread(() => _numberGenerator.StartGenerateFibonacci(_generateFibonacciNumberPause, _generateFibonacciNumberCts.Token));
            _threadGenerateFibonacci.IsBackground = true;
            _threadGenerateFibonacci.Start();
        }

        // Полная остановка генерации
        private void breakGenerateNumbers(CancellationTokenSource cts)
        {
            cts.Cancel();
            cts.Dispose();
        }

        // Перезапуск генерации
        private void restartListBox(CancellationTokenSource cts,Thread thread)
        {
            breakGenerateNumbers(cts);
            thread.Join();
        }
    }
}



