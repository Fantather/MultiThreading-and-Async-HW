namespace MultiThreading_and_Async_HW
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.numbersList = new System.Windows.Forms.ListBox();
            this.fibonacciNumbersList = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.StartGenerateNumbers = new System.Windows.Forms.Button();
            this.minValue = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.maxValue = new System.Windows.Forms.TextBox();
            this.StartGenerateFibonacci = new System.Windows.Forms.Button();
            this.PauseGeneratingNumbers = new System.Windows.Forms.Button();
            this.ResumeGeneratingNumbers = new System.Windows.Forms.Button();
            this.RestartGeneratingNumbers = new System.Windows.Forms.Button();
            this.RestartGeneratingFibonaciiNumbers = new System.Windows.Forms.Button();
            this.ResumeGeneratingFibonaciiNumbers = new System.Windows.Forms.Button();
            this.PauseGeneratingFibonaciiNumbers = new System.Windows.Forms.Button();
            this.BreakGenerateNumbers = new System.Windows.Forms.Button();
            this.BreakGenerateFibonacciNumbers = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // numbersList
            // 
            this.numbersList.FormattingEnabled = true;
            this.numbersList.HorizontalScrollbar = true;
            this.numbersList.Location = new System.Drawing.Point(28, 43);
            this.numbersList.MultiColumn = true;
            this.numbersList.Name = "numbersList";
            this.numbersList.Size = new System.Drawing.Size(310, 225);
            this.numbersList.TabIndex = 0;
            // 
            // fibonacciNumbersList
            // 
            this.fibonacciNumbersList.FormattingEnabled = true;
            this.fibonacciNumbersList.HorizontalScrollbar = true;
            this.fibonacciNumbersList.Location = new System.Drawing.Point(364, 43);
            this.fibonacciNumbersList.MultiColumn = true;
            this.fibonacciNumbersList.Name = "fibonacciNumbersList";
            this.fibonacciNumbersList.Size = new System.Drawing.Size(309, 225);
            this.fibonacciNumbersList.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(67, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(227, 18);
            this.label1.TabIndex = 2;
            this.label1.Text = "Генерация случайных значений";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(449, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(134, 18);
            this.label2.TabIndex = 3;
            this.label2.Text = "Числа Фибоначчи";
            // 
            // StartGenerateNumbers
            // 
            this.StartGenerateNumbers.Location = new System.Drawing.Point(52, 340);
            this.StartGenerateNumbers.Name = "StartGenerateNumbers";
            this.StartGenerateNumbers.Size = new System.Drawing.Size(75, 29);
            this.StartGenerateNumbers.TabIndex = 4;
            this.StartGenerateNumbers.Text = "Начать";
            this.StartGenerateNumbers.UseVisualStyleBackColor = true;
            this.StartGenerateNumbers.Click += new System.EventHandler(this.StartGenerateNumbers_Click);
            // 
            // minValue
            // 
            this.minValue.Location = new System.Drawing.Point(52, 300);
            this.minValue.Name = "minValue";
            this.minValue.Size = new System.Drawing.Size(100, 20);
            this.minValue.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(40, 284);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(128, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "Минимальное значение";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(193, 284);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(134, 13);
            this.label4.TabIndex = 8;
            this.label4.Text = "Максимальное значение";
            // 
            // maxValue
            // 
            this.maxValue.Location = new System.Drawing.Point(208, 300);
            this.maxValue.Name = "maxValue";
            this.maxValue.Size = new System.Drawing.Size(100, 20);
            this.maxValue.TabIndex = 7;
            // 
            // StartGenerateFibonacci
            // 
            this.StartGenerateFibonacci.Location = new System.Drawing.Point(384, 340);
            this.StartGenerateFibonacci.Name = "StartGenerateFibonacci";
            this.StartGenerateFibonacci.Size = new System.Drawing.Size(75, 29);
            this.StartGenerateFibonacci.TabIndex = 9;
            this.StartGenerateFibonacci.Text = "Начать";
            this.StartGenerateFibonacci.UseVisualStyleBackColor = true;
            this.StartGenerateFibonacci.Click += new System.EventHandler(this.StartGenerateFibonacci_Click);
            // 
            // PauseGeneratingNumbers
            // 
            this.PauseGeneratingNumbers.Location = new System.Drawing.Point(133, 340);
            this.PauseGeneratingNumbers.Name = "PauseGeneratingNumbers";
            this.PauseGeneratingNumbers.Size = new System.Drawing.Size(98, 29);
            this.PauseGeneratingNumbers.TabIndex = 10;
            this.PauseGeneratingNumbers.Text = "Приостановить";
            this.PauseGeneratingNumbers.UseVisualStyleBackColor = true;
            this.PauseGeneratingNumbers.Click += new System.EventHandler(this.PauseGeneratingNumbers_Click);
            // 
            // ResumeGeneratingNumbers
            // 
            this.ResumeGeneratingNumbers.Location = new System.Drawing.Point(237, 340);
            this.ResumeGeneratingNumbers.Name = "ResumeGeneratingNumbers";
            this.ResumeGeneratingNumbers.Size = new System.Drawing.Size(90, 29);
            this.ResumeGeneratingNumbers.TabIndex = 11;
            this.ResumeGeneratingNumbers.Text = "Возобновить";
            this.ResumeGeneratingNumbers.UseVisualStyleBackColor = true;
            this.ResumeGeneratingNumbers.Click += new System.EventHandler(this.ResumeGeneratingNumbers_Click);
            // 
            // RestartGeneratingNumbers
            // 
            this.RestartGeneratingNumbers.Location = new System.Drawing.Point(187, 375);
            this.RestartGeneratingNumbers.Name = "RestartGeneratingNumbers";
            this.RestartGeneratingNumbers.Size = new System.Drawing.Size(98, 29);
            this.RestartGeneratingNumbers.TabIndex = 12;
            this.RestartGeneratingNumbers.Text = "Перезапустить";
            this.RestartGeneratingNumbers.UseVisualStyleBackColor = true;
            this.RestartGeneratingNumbers.Click += new System.EventHandler(this.RestartGeneratingNumbers_Click);
            // 
            // RestartGeneratingFibonaciiNumbers
            // 
            this.RestartGeneratingFibonaciiNumbers.Location = new System.Drawing.Point(517, 375);
            this.RestartGeneratingFibonaciiNumbers.Name = "RestartGeneratingFibonaciiNumbers";
            this.RestartGeneratingFibonaciiNumbers.Size = new System.Drawing.Size(98, 29);
            this.RestartGeneratingFibonaciiNumbers.TabIndex = 15;
            this.RestartGeneratingFibonaciiNumbers.Text = "Перезапустить";
            this.RestartGeneratingFibonaciiNumbers.UseVisualStyleBackColor = true;
            this.RestartGeneratingFibonaciiNumbers.Click += new System.EventHandler(this.RestartGeneratingFibonaciiNumbers_Click);
            // 
            // ResumeGeneratingFibonaciiNumbers
            // 
            this.ResumeGeneratingFibonaciiNumbers.Location = new System.Drawing.Point(569, 340);
            this.ResumeGeneratingFibonaciiNumbers.Name = "ResumeGeneratingFibonaciiNumbers";
            this.ResumeGeneratingFibonaciiNumbers.Size = new System.Drawing.Size(90, 29);
            this.ResumeGeneratingFibonaciiNumbers.TabIndex = 14;
            this.ResumeGeneratingFibonaciiNumbers.Text = "Возобновить";
            this.ResumeGeneratingFibonaciiNumbers.UseVisualStyleBackColor = true;
            this.ResumeGeneratingFibonaciiNumbers.Click += new System.EventHandler(this.ResumeGeneratingFibonaciiNumbers_Click);
            // 
            // PauseGeneratingFibonaciiNumbers
            // 
            this.PauseGeneratingFibonaciiNumbers.Location = new System.Drawing.Point(465, 340);
            this.PauseGeneratingFibonaciiNumbers.Name = "PauseGeneratingFibonaciiNumbers";
            this.PauseGeneratingFibonaciiNumbers.Size = new System.Drawing.Size(98, 29);
            this.PauseGeneratingFibonaciiNumbers.TabIndex = 13;
            this.PauseGeneratingFibonaciiNumbers.Text = "Приостановить";
            this.PauseGeneratingFibonaciiNumbers.UseVisualStyleBackColor = true;
            this.PauseGeneratingFibonaciiNumbers.Click += new System.EventHandler(this.PauseGeneratingFibonaciiNumbers_Click);
            // 
            // BreakGenerateNumbers
            // 
            this.BreakGenerateNumbers.Location = new System.Drawing.Point(83, 375);
            this.BreakGenerateNumbers.Name = "BreakGenerateNumbers";
            this.BreakGenerateNumbers.Size = new System.Drawing.Size(98, 29);
            this.BreakGenerateNumbers.TabIndex = 16;
            this.BreakGenerateNumbers.Text = "Остановить";
            this.BreakGenerateNumbers.UseVisualStyleBackColor = true;
            this.BreakGenerateNumbers.Click += new System.EventHandler(this.BreakGenerateNumbers_Click);
            // 
            // BreakGenerateFibonacciNumbers
            // 
            this.BreakGenerateFibonacciNumbers.Location = new System.Drawing.Point(413, 375);
            this.BreakGenerateFibonacciNumbers.Name = "BreakGenerateFibonacciNumbers";
            this.BreakGenerateFibonacciNumbers.Size = new System.Drawing.Size(98, 29);
            this.BreakGenerateFibonacciNumbers.TabIndex = 17;
            this.BreakGenerateFibonacciNumbers.Text = "Остановить";
            this.BreakGenerateFibonacciNumbers.UseVisualStyleBackColor = true;
            this.BreakGenerateFibonacciNumbers.Click += new System.EventHandler(this.BreakGenerateFibonacciNumbers_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(699, 434);
            this.Controls.Add(this.BreakGenerateFibonacciNumbers);
            this.Controls.Add(this.BreakGenerateNumbers);
            this.Controls.Add(this.RestartGeneratingFibonaciiNumbers);
            this.Controls.Add(this.ResumeGeneratingFibonaciiNumbers);
            this.Controls.Add(this.PauseGeneratingFibonaciiNumbers);
            this.Controls.Add(this.RestartGeneratingNumbers);
            this.Controls.Add(this.ResumeGeneratingNumbers);
            this.Controls.Add(this.PauseGeneratingNumbers);
            this.Controls.Add(this.StartGenerateFibonacci);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.maxValue);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.minValue);
            this.Controls.Add(this.StartGenerateNumbers);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.fibonacciNumbersList);
            this.Controls.Add(this.numbersList);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox numbersList;
        private System.Windows.Forms.ListBox fibonacciNumbersList;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button StartGenerateNumbers;
        private System.Windows.Forms.TextBox minValue;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox maxValue;
        private System.Windows.Forms.Button StartGenerateFibonacci;
        private System.Windows.Forms.Button PauseGeneratingNumbers;
        private System.Windows.Forms.Button ResumeGeneratingNumbers;
        private System.Windows.Forms.Button RestartGeneratingNumbers;
        private System.Windows.Forms.Button RestartGeneratingFibonaciiNumbers;
        private System.Windows.Forms.Button ResumeGeneratingFibonaciiNumbers;
        private System.Windows.Forms.Button PauseGeneratingFibonaciiNumbers;
        private System.Windows.Forms.Button BreakGenerateNumbers;
        private System.Windows.Forms.Button BreakGenerateFibonacciNumbers;
    }
}

