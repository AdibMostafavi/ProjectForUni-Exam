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
    public partial class RandomNumber : Form
    {
        //AdibMostafavi
        public RandomNumber()
        {
            InitializeComponent();
            txtMin.KeyPress += Number_KeyPress;
            txtMax.KeyPress += Number_KeyPress;
        }
        private void Number_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!chkDecimal.Checked && e.KeyChar == '.')
            {
                // برای مود ساده
                MessageBox.Show("Decimal numbers are not allowed in Integer Mode", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Handled = true;
                return;
            }
        }
        private Random random = new Random();
        double min;
        double max;
        private void btnGenerate_Click(object sender, EventArgs e)
        {

            if (txtMin.Text == string.Empty)
            {
                MessageBox.Show("Number 1 is invalid", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (txtMax.Text == string.Empty)
            {
                MessageBox.Show("Number 2 is invalid", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            min = Convert.ToDouble(txtMin.Text);
            max = Convert.ToDouble(txtMax.Text);

            if (min >= max)
            {
                MessageBox.Show("Minimum value must be smaller than Maximum value", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (chkDecimal.Checked)
            {
                double result = min + (random.NextDouble() * (max - min));
                result = Math.Round(result, 2);
                lblRandomNumber.Text = "🎲 " + result.ToString("0.00");
            }
            else
            {
                int min = Convert.ToInt32(txtMin.Text);
                int max = Convert.ToInt32(txtMax.Text);

                int result = random.Next(min, max + 1);
                lblRandomNumber.Text = "🎲 " + result.ToString();
            }
        }
        private void txtMin_KeyPress(object sender, KeyPressEventArgs e)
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
        //AdibMostafavi
        private void txtMax_KeyPress(object sender, KeyPressEventArgs e)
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

        private void chkDecimal_CheckedChanged(object sender, EventArgs e)
        {
            if (chkDecimal.Checked)
            {
                chkDecimal.Text = "Decimal Mode";
                txtMin.Clear();
                txtMax.Clear();
                lblRandomNumber.Text = "?";
            }
            else
            {
                chkDecimal.Text = "Integer Mode";
                txtMin.Clear();
                txtMax.Clear();
                lblRandomNumber.Text = "?";
            }
        }

        private void btnGenerate_MouseEnter(object sender, EventArgs e)
        {
            btnGenerate.BackColor = Color.DeepSkyBlue;
        }
        //AdibMostafavi
        private void btnGenerate_MouseLeave(object sender, EventArgs e)
        {
            btnGenerate.BackColor = Color.FromArgb(59, 130, 246);
        }
    }
}
