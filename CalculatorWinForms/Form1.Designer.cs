namespace CalculatorWinForms
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            txtDisplay = new TextBox();
            tlpButtons = new TableLayoutPanel();
            btnAC = new Button();
            btnDEL = new Button();
            btnSign = new Button();
            btnDiv = new Button();
            btn7 = new Button();
            btn8 = new Button();
            btn9 = new Button();
            btnMul = new Button();
            btn4 = new Button();
            btn5 = new Button();
            btn6 = new Button();
            btnMinus = new Button();
            btn1 = new Button();
            btn2 = new Button();
            btn3 = new Button();
            btnPlus = new Button();
            btn0 = new Button();
            btnDot = new Button();
            btnEq = new Button();
            tlpButtons.SuspendLayout();
            SuspendLayout();
            // 
            // txtDisplay
            // 
            txtDisplay.BorderStyle = BorderStyle.FixedSingle;
            txtDisplay.Dock = DockStyle.Top;
            txtDisplay.Font = new Font("Segoe UI", 26F);
            txtDisplay.Location = new Point(0, 0);
            txtDisplay.Margin = new Padding(12);
            txtDisplay.Name = "txtDisplay";
            txtDisplay.ReadOnly = true;
            txtDisplay.Size = new Size(587, 65);
            txtDisplay.TabIndex = 1;
            txtDisplay.TabStop = false;
            txtDisplay.Text = "0";
            txtDisplay.TextAlign = HorizontalAlignment.Right;
            // 
            // tlpButtons
            // 
            tlpButtons.ColumnCount = 4;
            tlpButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpButtons.Controls.Add(btnAC, 0, 0);
            tlpButtons.Controls.Add(btnDEL, 1, 0);
            tlpButtons.Controls.Add(btnSign, 2, 0);
            tlpButtons.Controls.Add(btnDiv, 3, 0);
            tlpButtons.Controls.Add(btn7, 0, 1);
            tlpButtons.Controls.Add(btn8, 1, 1);
            tlpButtons.Controls.Add(btn9, 2, 1);
            tlpButtons.Controls.Add(btnMul, 3, 1);
            tlpButtons.Controls.Add(btn4, 0, 2);
            tlpButtons.Controls.Add(btn5, 1, 2);
            tlpButtons.Controls.Add(btn6, 2, 2);
            tlpButtons.Controls.Add(btnMinus, 3, 2);
            tlpButtons.Controls.Add(btn1, 0, 3);
            tlpButtons.Controls.Add(btn2, 1, 3);
            tlpButtons.Controls.Add(btn3, 2, 3);
            tlpButtons.Controls.Add(btnPlus, 3, 3);
            tlpButtons.Controls.Add(btn0, 0, 4);
            tlpButtons.Controls.Add(btnDot, 2, 4);
            tlpButtons.Controls.Add(btnEq, 3, 4);
            tlpButtons.Dock = DockStyle.Fill;
            tlpButtons.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            tlpButtons.Location = new Point(0, 65);
            tlpButtons.Name = "tlpButtons";
            tlpButtons.Padding = new Padding(12);
            tlpButtons.RowCount = 5;
            tlpButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpButtons.Size = new Size(587, 588);
            tlpButtons.TabIndex = 0;
            // 
            // btnAC
            // 
            btnAC.Location = new Point(15, 15);
            btnAC.Name = "btnAC";
            btnAC.Size = new Size(134, 106);
            btnAC.TabIndex = 0;
            btnAC.Text = "AC";
            // 
            // btnDEL
            // 
            btnDEL.Location = new Point(155, 15);
            btnDEL.Name = "btnDEL";
            btnDEL.Size = new Size(134, 106);
            btnDEL.TabIndex = 1;
            btnDEL.Text = "DEL";
            // 
            // btnSign
            // 
            btnSign.Location = new Point(295, 15);
            btnSign.Name = "btnSign";
            btnSign.Size = new Size(134, 106);
            btnSign.TabIndex = 2;
            btnSign.Text = "+/-";
            // 
            // btnDiv
            // 
            btnDiv.Location = new Point(435, 15);
            btnDiv.Name = "btnDiv";
            btnDiv.Size = new Size(137, 106);
            btnDiv.TabIndex = 3;
            btnDiv.Text = "÷";
            // 
            // btn7
            // 
            btn7.Location = new Point(15, 127);
            btn7.Name = "btn7";
            btn7.Size = new Size(134, 106);
            btn7.TabIndex = 4;
            btn7.Text = "7";
            // 
            // btn8
            // 
            btn8.Location = new Point(155, 127);
            btn8.Name = "btn8";
            btn8.Size = new Size(134, 106);
            btn8.TabIndex = 5;
            btn8.Text = "8";
            // 
            // btn9
            // 
            btn9.Location = new Point(295, 127);
            btn9.Name = "btn9";
            btn9.Size = new Size(134, 106);
            btn9.TabIndex = 6;
            btn9.Text = "9";
            // 
            // btnMul
            // 
            btnMul.Location = new Point(435, 127);
            btnMul.Name = "btnMul";
            btnMul.Size = new Size(137, 106);
            btnMul.TabIndex = 7;
            btnMul.Text = "×";
            // 
            // btn4
            // 
            btn4.Location = new Point(15, 239);
            btn4.Name = "btn4";
            btn4.Size = new Size(134, 106);
            btn4.TabIndex = 8;
            btn4.Text = "4";
            // 
            // btn5
            // 
            btn5.Location = new Point(155, 239);
            btn5.Name = "btn5";
            btn5.Size = new Size(134, 106);
            btn5.TabIndex = 9;
            btn5.Text = "5";
            // 
            // btn6
            // 
            btn6.Location = new Point(295, 239);
            btn6.Name = "btn6";
            btn6.Size = new Size(134, 106);
            btn6.TabIndex = 10;
            btn6.Text = "6";
            // 
            // btnMinus
            // 
            btnMinus.Location = new Point(435, 239);
            btnMinus.Name = "btnMinus";
            btnMinus.Size = new Size(137, 106);
            btnMinus.TabIndex = 11;
            btnMinus.Text = "−";
            // 
            // btn1
            // 
            btn1.Location = new Point(15, 351);
            btn1.Name = "btn1";
            btn1.Size = new Size(134, 106);
            btn1.TabIndex = 12;
            btn1.Text = "1";
            // 
            // btn2
            // 
            btn2.Location = new Point(155, 351);
            btn2.Name = "btn2";
            btn2.Size = new Size(134, 106);
            btn2.TabIndex = 13;
            btn2.Text = "2";
            // 
            // btn3
            // 
            btn3.Location = new Point(295, 351);
            btn3.Name = "btn3";
            btn3.Size = new Size(134, 106);
            btn3.TabIndex = 14;
            btn3.Text = "3";
            // 
            // btnPlus
            // 
            btnPlus.Location = new Point(435, 351);
            btnPlus.Name = "btnPlus";
            btnPlus.Size = new Size(137, 106);
            btnPlus.TabIndex = 15;
            btnPlus.Text = "+";
            // 
            // btn0
            // 
            tlpButtons.SetColumnSpan(btn0, 2);
            btn0.Location = new Point(15, 463);
            btn0.Name = "btn0";
            btn0.Size = new Size(134, 110);
            btn0.TabIndex = 16;
            btn0.Text = "0";
            // 
            // btnDot
            // 
            btnDot.Location = new Point(295, 463);
            btnDot.Name = "btnDot";
            btnDot.Size = new Size(134, 110);
            btnDot.TabIndex = 17;
            btnDot.Text = ".";
            // 
            // btnEq
            // 
            btnEq.Location = new Point(435, 463);
            btnEq.Name = "btnEq";
            btnEq.Size = new Size(137, 110);
            btnEq.TabIndex = 18;
            btnEq.Text = "=";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(587, 653);
            Controls.Add(tlpButtons);
            Controls.Add(txtDisplay);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Calculator";
            tlpButtons.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtDisplay;
        private TableLayoutPanel tlpButtons;

        private Button btnAC;
        private Button btnDEL;
        private Button btnSign;
        private Button btnDiv;

        private Button btn7;
        private Button btn8;
        private Button btn9;
        private Button btnMul;

        private Button btn4;
        private Button btn5;
        private Button btn6;
        private Button btnMinus;

        private Button btn1;
        private Button btn2;git add README.md
        private Button btn3;
        private Button btnPlus;

        private Button btn0;
        private Button btnDot;
        private Button btnEq;
    }
}
