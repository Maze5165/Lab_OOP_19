using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Lab_OOP_19
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            string inputText = txtInput.Text;

            if (inputText == "")
            {
                lblResult.Text = "Будь ласка, введіть послідовність символів!";
                lblResult.ForeColor = System.Drawing.Color.Orange;
                return;
            }

            bool isValid = Regex.IsMatch(inputText, @"^[+-]?\d+$");

            if (isValid)
            {
                lblResult.Text = "Так! Це правильний запис цілого числа зі знаком.";
                lblResult.ForeColor = System.Drawing.Color.Green;
            }
            else
            {
                lblResult.Text = "Ні! Це не є правильним записом цілого числа зі знаком.";
                lblResult.ForeColor = System.Drawing.Color.Red;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtInput.Text = "";
            lblResult.Text = "Результат з'явиться тут";
            lblResult.ForeColor = System.Drawing.Color.Gray;
            txtInput.Focus();
        }
    }
}