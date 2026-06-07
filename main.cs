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
    //AdibMostafavi
    public partial class main : Form
    {
        public main()
        {
            InitializeComponent();
            this.FormClosing += main_FormClosing;
        }
        private void main_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void btnAverage_Click(object sender, EventArgs e)
        {
            Average frm = new Average();

            this.Hide();
            frm.ShowDialog();
            this.Show();
        }
        //AdibMostafavi
        private void btnCalculator_Click(object sender, EventArgs e)
        {
            Calculator frm = new Calculator();
            this.Hide();
            frm.ShowDialog();
            this.Show();
        }

        private void btnRandom_Click(object sender, EventArgs e)
        {
            RandomNumber frm = new RandomNumber();
            this.Hide();
            frm.ShowDialog();
            this.Show();
        }
        //AdibMostafavi
        private void btnAverage_MouseEnter(object sender, EventArgs e)
        {
            btnAverage.BackColor = Color.DeepSkyBlue;
        }

        private void btnAverage_MouseLeave(object sender, EventArgs e)
        {
            btnAverage.BackColor = Color.FromArgb(59, 130, 246);
        }

        private void btnCalculator_MouseEnter(object sender, EventArgs e)
        {
            btnCalculator.BackColor = Color.DeepSkyBlue;
        }

        private void btnCalculator_MouseLeave(object sender, EventArgs e)
        {
            btnCalculator.BackColor = Color.FromArgb(59, 130, 246);
        }

        private void btnRandom_MouseEnter(object sender, EventArgs e)
        {
            btnRandom.BackColor = Color.DeepSkyBlue;
        }

        private void btnRandom_MouseLeave(object sender, EventArgs e)
        {
            btnRandom.BackColor = Color.FromArgb(59, 130, 246);
        }
    }
}
//AdibMostafavi