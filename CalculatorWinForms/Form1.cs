using System.Globalization;
using System.Windows.Forms;

namespace CalculatorWinForms
{
    public partial class Form1 : Form
    {
        private decimal _currentValue = 0m;
        private string? _pendingOp = null;
        private bool _isNewEntry = true;
        private decimal _lastRight = 0m;

        public Form1()
        {
            InitializeComponent();
            ApplyUiStyle();
            BindEvents();
        }
        private void ApplyUiStyle()
        {
            txtDisplay.ReadOnly = true;
            txtDisplay.TextAlign = HorizontalAlignment.Right;
            txtDisplay.Text = "0";
            foreach (var ctrl in tlpButtons.Controls)
            {
                if (ctrl is not Button b) continue;

                b.Dock = DockStyle.Fill;
                b.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point);
                b.Margin = new Padding(6);
                b.UseVisualStyleBackColor = true;
                b.TabStop = false;
            }
        }

        private void BindEvents()
        {
            btn0.Click += BtnNumber_Click;
            btn1.Click += BtnNumber_Click;
            btn2.Click += BtnNumber_Click;
            btn3.Click += BtnNumber_Click;
            btn4.Click += BtnNumber_Click;
            btn5.Click += BtnNumber_Click;
            btn6.Click += BtnNumber_Click;
            btn7.Click += BtnNumber_Click;
            btn8.Click += BtnNumber_Click;
            btn9.Click += BtnNumber_Click;
            btnDot.Click += BtnNumber_Click;
            btnPlus.Click += BtnOp_Click;
            btnMinus.Click += BtnOp_Click;
            btnMul.Click += BtnOp_Click;
            btnDiv.Click += BtnOp_Click;
            btnEq.Click += BtnEqual_Click;
            btnAC.Click += BtnClear_Click;
            btnDEL.Click += BtnDel_Click;
            btnSign.Click += BtnSign_Click;
        }
        // đọc giá trị từ màn hình => parse decimal
        private decimal ReadDisplay()
        {
            if (decimal.TryParse(txtDisplay.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out var v))
                return v;

            decimal.TryParse(txtDisplay.Text, out v);   
            return v;
        }
        // hiển thị giá trị
        private void SetDisplay(decimal v)
        {
            txtDisplay.Text = v.ToString(CultureInfo.InvariantCulture);
        }
        // Input: "×" → Output: "*", để máy hiểu được
        private static string NormalizeOp(string opText) => opText switch
        {
            "×" => "*",
            "÷" => "/",
            "−" => "-",
            _ => opText
        };
        
        private void BtnNumber_Click(object? sender, EventArgs e)
        {
            if (sender is not Button b) return;
            // lấy text 0-9 hoặc . 
            var t = b.Text; 

            if (_isNewEntry)
            {
                txtDisplay.Text = "0";
                _isNewEntry = false;
            }

            if (t == ".")
            {
                if (!txtDisplay.Text.Contains("."))
                    txtDisplay.Text += ".";
                return;
            }

            if (txtDisplay.Text == "0")
                txtDisplay.Text = t;
            else
                txtDisplay.Text += t;
        }

        private void BtnOp_Click(object? sender, EventArgs e)
        {
            if (sender is not Button b) return;

            var op = NormalizeOp(b.Text);
            var right = ReadDisplay();

            if (_pendingOp != null && !_isNewEntry)
            {
                _currentValue = Apply(_currentValue, right, _pendingOp);
                SetDisplay(_currentValue);
            }
            else
            {
                _currentValue = right;
            }

            _pendingOp = op;
            _isNewEntry = true;
        }

        private void BtnEqual_Click(object? sender, EventArgs e)
        {
            if (_pendingOp == null) return;

            var right = _isNewEntry ? _lastRight : ReadDisplay();
            _lastRight = right;

            _currentValue = Apply(_currentValue, right, _pendingOp);
            SetDisplay(_currentValue);

            _isNewEntry = true;
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            _currentValue = 0m;
            _pendingOp = null;
            _isNewEntry = true;
            _lastRight = 0m;
            txtDisplay.Text = "0";
        }

        private void BtnDel_Click(object? sender, EventArgs e)
        {
            if (_isNewEntry) return;

            var s = txtDisplay.Text;
            if (s.Length <= 1)
            {
                txtDisplay.Text = "0";
                return;
            }

            s = s.Substring(0, s.Length - 1);
            if (s == "-" || s == "" || s == "-0") s = "0";
            txtDisplay.Text = s;
        }

        private void BtnSign_Click(object? sender, EventArgs e)
        {
            if (txtDisplay.Text == "0") return;

            if (txtDisplay.Text.StartsWith("-"))
                txtDisplay.Text = txtDisplay.Text.Substring(1);
            else
                txtDisplay.Text = "-" + txtDisplay.Text;
        }

        private decimal Apply(decimal left, decimal right, string op)
        {
            return op switch
            {
                "+" => left + right,
                "-" => left - right,
                "*" => left * right,
                "/" => right == 0m ? 0m : left / right, 
                _ => right
            };
        }
    }
}
