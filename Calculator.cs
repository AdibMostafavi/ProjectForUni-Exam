using System;
using System.Drawing;
using System.Windows.Forms;

namespace AdibMostafavi
{
    public partial class Calculator : Form
    {
        private float result = 0;
        private string operation = "";
        private bool newNumber = true;

        public Calculator()
        {
            InitializeComponent();

            txtDisplay.KeyPress += txtDisplay_KeyPress;
            txtDisplay.KeyDown += txtDisplay_KeyDown;
        }

        private void Number_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (newNumber)
            {
                txtDisplay.Text = "";
                newNumber = false;
            }

            if (txtDisplay.Text == "0") txtDisplay.Text = "";

            txtDisplay.Text += btn.Text;
        }

        private void btnDot_Click(object sender, EventArgs e)
        {
            if (newNumber)
            {
                txtDisplay.Text = "0";
                newNumber = false;
            }

            if (!txtDisplay.Text.Contains("."))
            {
                txtDisplay.Text += ".";
            }
        }

        private void Calculate()
        {
            float currentNumber;

            if (!float.TryParse(txtDisplay.Text, out currentNumber))
                return;

            switch (operation)
            {
                case "+":
                    result += currentNumber;
                    break;

                case "-":
                    result -= currentNumber;
                    break;

                case "*":
                    result *= currentNumber;
                    break;

                case "/":

                    if (currentNumber == 0)
                    {
                        MessageBox.Show("Division by zero is not allowed", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                        return;
                    }

                    result /= currentNumber;
                    break;

                default:
                    result = currentNumber;
                    break;
            }

            txtDisplay.Text = result.ToString();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Calculate();
            operation = "+";
            newNumber = true;
        }

        private void btnSub_Click(object sender, EventArgs e)
        {
            Calculate();
            operation = "-";
            newNumber = true;
        }

        private void btnMul_Click(object sender, EventArgs e)
        {
            Calculate();
            operation = "*";
            newNumber = true;
        }

        private void btnDiv_Click(object sender, EventArgs e)
        {
            Calculate();
            operation = "/";
            newNumber = true;
        }

        private void btnEqual_Click(object sender, EventArgs e)
        {
            Calculate();
            //AdibMostafavi
            operation = "";
            newNumber = true;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
            result = 0;
            operation = "";
            newNumber = true;
        }

        private void btnBackspace_Click(object sender, EventArgs e)
        {
            if (newNumber)
                return;
            //AdibMostafavi
            if (txtDisplay.Text.Length > 1)
            {
                txtDisplay.Text = txtDisplay.Text.Substring(0, txtDisplay.Text.Length - 1);
            }
            else
            {
                txtDisplay.Text = "0";
                newNumber = true;
            }
        }

        private void txtDisplay_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Back)
            {
                btnBackspace_Click(sender, EventArgs.Empty);

                e.SuppressKeyPress = true;
            }

            if (e.KeyCode == Keys.Enter)
            {
                btnEqual_Click(sender, EventArgs.Empty);

                e.SuppressKeyPress = true;
            }
        }
        //AdibMostafavi
        private void txtDisplay_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;//کلید های کیبورد

            if (e.KeyChar >= '۰' && e.KeyChar <= '۹')
            {
                MessageBox.Show("لطفاً از اعداد انگلیسی استفاده کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Handled = true;
                return;
            }

            if (char.IsDigit(e.KeyChar))
            {
                if (newNumber)
                {
                    txtDisplay.Text = "";
                    newNumber = false;
                }

                txtDisplay.Text += e.KeyChar;
                e.Handled = true;
                return;
            }

            switch (e.KeyChar)
            {
                case '+':
                    btnAdd_Click(sender, EventArgs.Empty);
                    e.Handled = true;
                    return;

                case '-':
                    btnSub_Click(sender, EventArgs.Empty);
                    e.Handled = true;
                    return;

                case '*':
                    btnMul_Click(sender, EventArgs.Empty);
                    e.Handled = true;
                    return;

                case '/':
                    btnDiv_Click(sender, EventArgs.Empty);
                    e.Handled = true;
                    return;

                case '.':
                    btnDot_Click(sender, EventArgs.Empty);
                    e.Handled = true;
                    return;
            }

            MessageBox.Show("فقط اعداد و عملگرهای ریاضی مجاز هستند", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            e.Handled = true;
        }
        //AdibMostafavi
        private void btn0_MouseEnter(object sender, EventArgs e)
        {
            btn0.BackColor = Color.DarkGray;
        }
        private void btn0_MouseLeave(object sender, EventArgs e)
        {
            btn0.BackColor = Color.FromArgb(224, 224, 224);
        }
        private void btn1_MouseEnter(object sender, EventArgs e)
        {
            btn1.BackColor = Color.DarkGray;
        }
        //AdibMostafavi
        private void btn1_MouseLeave(object sender, EventArgs e)
        {
            btn1.BackColor = Color.FromArgb(224, 224, 224);
        }
        private void btn2_MouseEnter(object sender, EventArgs e)
        {
            btn2.BackColor = Color.DarkGray;
        }
        private void btn2_MouseLeave(object sender, EventArgs e)
        {
            btn2.BackColor = Color.FromArgb(224, 224, 224);
        }
        private void btn3_MouseEnter(object sender, EventArgs e)
        {
            btn3.BackColor = Color.DarkGray;
        }
        //AdibMostafavi
        private void btn3_MouseLeave(object sender, EventArgs e)
        {
            btn3.BackColor = Color.FromArgb(224, 224, 224);
        }
        private void btn4_MouseEnter(object sender, EventArgs e)
        {
            btn4.BackColor = Color.DarkGray;
        }
        private void btn4_MouseLeave(object sender, EventArgs e)
        {
            btn4.BackColor = Color.FromArgb(224, 224, 224);
        }
        private void btn5_MouseEnter(object sender, EventArgs e)
        {
            btn5.BackColor = Color.DarkGray;
        }
        private void btn5_MouseLeave(object sender, EventArgs e)
        {
            btn5.BackColor = Color.FromArgb(224, 224, 224);
        }
        private void btn6_MouseEnter(object sender, EventArgs e)
        {
            btn6.BackColor = Color.DarkGray;
        }
        //AdibMostafavi
        private void btn6_MouseLeave(object sender, EventArgs e)
        {
            btn6.BackColor = Color.FromArgb(224, 224, 224);
        }
        private void btn7_MouseEnter(object sender, EventArgs e)
        {
            btn7.BackColor = Color.DarkGray;
        }
        private void btn7_MouseLeave(object sender, EventArgs e)
        {
            btn7.BackColor = Color.FromArgb(224, 224, 224);
        }
        private void btn8_MouseEnter(object sender, EventArgs e)
        {
            btn8.BackColor = Color.DarkGray;
        }
        private void btn8_MouseLeave(object sender, EventArgs e)
        {
            btn8.BackColor = Color.FromArgb(224, 224, 224);
        }
        private void btn9_MouseEnter(object sender, EventArgs e)
        {
            btn9.BackColor = Color.DarkGray;
        }
        private void btn9_MouseLeave(object sender, EventArgs e)
        {
            btn9.BackColor = Color.FromArgb(224, 224, 224);
        }
        private void btnDot_MouseEnter(object sender, EventArgs e)
        {
            btnDot.BackColor = Color.Beige;
        }
        private void btnDot_MouseLeave(object sender, EventArgs e)
        {
            btnDot.BackColor = Color.NavajoWhite;
        }
        //AdibMostafavi
        private void btnClear_MouseEnter(object sender, EventArgs e)
        {
            btnClear.BackColor = Color.DarkRed;
        }
        private void btnClear_MouseLeave(object sender, EventArgs e)
        {
            btnClear.BackColor = Color.Red;
        }
        private void btnBackspace_MouseEnter(object sender, EventArgs e)
        {
            btnBackspace.BackColor = Color.DarkSalmon;
        }
        private void btnBackspace_MouseLeave(object sender, EventArgs e)
        {
            btnBackspace.BackColor = Color.Coral;
        }
        private void btnDiv_MouseEnter(object sender, EventArgs e)
        {
            btnDiv.BackColor = Color.DeepSkyBlue;
        }
        private void btnDiv_MouseLeave(object sender, EventArgs e)
        {
            btnDiv.BackColor = Color.LightSkyBlue;
        }
        private void btnMul_MouseEnter(object sender, EventArgs e)
        {
            btnMul.BackColor = Color.DarkCyan;
        }
        //AdibMostafavi
        private void btnMul_MouseLeave(object sender, EventArgs e)
        {
            btnMul.BackColor = Color.Cyan;
        }
        private void btnSub_MouseEnter(object sender, EventArgs e)
        {
            btnSub.BackColor = Color.DarkRed;
        }
        private void btnSub_MouseLeave(object sender, EventArgs e)
        {
            btnSub.BackColor = Color.Red;
        }
        private void btnAdd_MouseEnter(object sender, EventArgs e)
        {
            btnAdd.BackColor = Color.FromArgb(0, 192, 0);
        }
        private void btnAdd_MouseLeave(object sender, EventArgs e)
        {
            btnAdd.BackColor = Color.Green;
        }
        private void btnEqual_MouseEnter(object sender, EventArgs e)
        {
            btnEqual.BackColor = Color.DodgerBlue;
        }
        //AdibMostafavi
        private void btnEqual_MouseLeave(object sender, EventArgs e)
        {
            btnEqual.BackColor = Color.RoyalBlue;
        }
    }
}