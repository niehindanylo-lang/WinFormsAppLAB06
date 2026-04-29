using System;
using System.Windows.Forms;

namespace WinFormsAppLAB06
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                double x1 = double.Parse(tbX1.Text);
                double x2 = double.Parse(tbX2.Text);

                double result = x1 * x2;
                double minimum = Math.Min(x1, x2);

                tbY.Text = result.ToString("F3");
                tbMin.Text = minimum.ToString("F3");
            }
            catch
            {
                MessageBox.Show("Помилка! Спробуй вести нормальні числа");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            tbX1.Clear();
            tbX2.Clear();
            tbY.Clear();
            tbMin.Clear();
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void tbX1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}