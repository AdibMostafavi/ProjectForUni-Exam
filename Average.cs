using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdibMostafavi
{
    public partial class Average : Form
    {
        public Average()
        {
            InitializeComponent();
        }
        //AdibMostafavi
        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (txtNumber1.Text == string.Empty)
            {
                MessageBox.Show(
                  "Number 1 is invalid", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (txtNumber2.Text == string.Empty)
            {
                MessageBox.Show(
                  "Number 2 is invalid", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            float num1 = float.Parse(txtNumber1.Text);
            float num2 = float.Parse(txtNumber2.Text);
            float average = (num1 + num2) / 2;

            lblResult.Text = average.ToString();
        }

        private void txtNumber1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            if (e.KeyChar == '.' && ((TextBox)sender).Text.Contains("."))
            {
                e.Handled = true;
            }
        }

        private void txtNumber2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            if (e.KeyChar == '.' && ((TextBox)sender).Text.Contains("."))
            {
                e.Handled = true;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtNumber1.Clear();
            txtNumber2.Clear();
            lblResult.Text = "0";
        }
        //AdibMostafavi
        private void btnCalculate_MouseEnter(object sender, EventArgs e)
        {
            btnCalculate.BackColor = Color.DeepSkyBlue;
        }
        private void btnCalculate_MouseLeave(object sender, EventArgs e)
        {
            btnCalculate.BackColor = Color.FromArgb(59, 130, 246);
        }
        private void btnClear_MouseEnter(object sender, EventArgs e)
        {
            btnClear.BackColor = Color.DarkRed;
        }
        //AdibMostafavi
        private void btnClear_MouseLeave(object sender, EventArgs e)
        {
            btnClear.BackColor = Color.Red;
        }
    }
}
