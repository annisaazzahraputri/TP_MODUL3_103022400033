namespace TP_MODUL3_103022400033
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            labelOutput = new Label();
            btn1 = new Button();
            btn4 = new Button();
            btn7 = new Button();
            btnPlus = new Button();
            btn2 = new Button();
            btn5 = new Button();
            btn8 = new Button();
            btn0 = new Button();
            btn3 = new Button();
            btn6 = new Button();
            btn9 = new Button();
            btnEqual = new Button();
            SuspendLayout();
            // 
            // labelOutput
            // 
            labelOutput.AutoSize = true;
            labelOutput.Font = new Font("Segoe UI", 20F);
            labelOutput.Location = new Point(46, 63);
            labelOutput.Name = "labelOutput";
            labelOutput.Size = new Size(45, 54);
            labelOutput.TabIndex = 0;
            labelOutput.Text = "0";
            labelOutput.Click += label1_Click;
            // 
            // btn1
            // 
            btn1.Location = new Point(57, 131);
            btn1.Name = "btn1";
            btn1.Size = new Size(112, 34);
            btn1.TabIndex = 1;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = true;
            // 
            // btn4
            // 
            btn4.Location = new Point(57, 171);
            btn4.Name = "btn4";
            btn4.Size = new Size(112, 34);
            btn4.TabIndex = 2;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = true;
            // 
            // btn7
            // 
            btn7.Location = new Point(57, 211);
            btn7.Name = "btn7";
            btn7.Size = new Size(112, 34);
            btn7.TabIndex = 3;
            btn7.Text = "7";
            btn7.UseVisualStyleBackColor = true;
            // 
            // btnPlus
            // 
            btnPlus.Location = new Point(57, 251);
            btnPlus.Name = "btnPlus";
            btnPlus.Size = new Size(112, 34);
            btnPlus.TabIndex = 4;
            btnPlus.Text = "+";
            btnPlus.UseVisualStyleBackColor = true;
            // 
            // btn2
            // 
            btn2.Location = new Point(206, 131);
            btn2.Name = "btn2";
            btn2.Size = new Size(112, 34);
            btn2.TabIndex = 5;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = true;
            // 
            // btn5
            // 
            btn5.Location = new Point(206, 172);
            btn5.Name = "btn5";
            btn5.Size = new Size(112, 34);
            btn5.TabIndex = 6;
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = true;
            // 
            // btn8
            // 
            btn8.Location = new Point(206, 212);
            btn8.Name = "btn8";
            btn8.Size = new Size(112, 34);
            btn8.TabIndex = 7;
            btn8.Text = "8";
            btn8.UseVisualStyleBackColor = true;
            // 
            // btn0
            // 
            btn0.Location = new Point(206, 253);
            btn0.Name = "btn0";
            btn0.Size = new Size(112, 34);
            btn0.TabIndex = 8;
            btn0.Text = "0";
            btn0.UseVisualStyleBackColor = true;
            btn0.Click += button8_Click;
            // 
            // btn3
            // 
            btn3.Location = new Point(354, 131);
            btn3.Name = "btn3";
            btn3.Size = new Size(112, 34);
            btn3.TabIndex = 9;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = true;
            // 
            // btn6
            // 
            btn6.Location = new Point(354, 172);
            btn6.Name = "btn6";
            btn6.Size = new Size(112, 34);
            btn6.TabIndex = 10;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = true;
            // 
            // btn9
            // 
            btn9.Location = new Point(354, 212);
            btn9.Name = "btn9";
            btn9.Size = new Size(112, 34);
            btn9.TabIndex = 11;
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = true;
            btn9.Click += button11_Click;
            // 
            // btnEqual
            // 
            btnEqual.Location = new Point(354, 253);
            btnEqual.Name = "btnEqual";
            btnEqual.Size = new Size(112, 34);
            btnEqual.TabIndex = 12;
            btnEqual.Text = "=";
            btnEqual.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnEqual);
            Controls.Add(btn9);
            Controls.Add(btn6);
            Controls.Add(btn3);
            Controls.Add(btn0);
            Controls.Add(btn8);
            Controls.Add(btn5);
            Controls.Add(btn2);
            Controls.Add(btnPlus);
            Controls.Add(btn7);
            Controls.Add(btn4);
            Controls.Add(btn1);
            Controls.Add(labelOutput);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelOutput;
        private Button btn1;
        private Button btn4;
        private Button btn7;
        private Button btnPlus;
        private Button btn2;
        private Button btn5;
        private Button btn8;
        private Button btn0;
        private Button btn3;
        private Button btn6;
        private Button btn9;
        private Button btnEqual;
    }
}
