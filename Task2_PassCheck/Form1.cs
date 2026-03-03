using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Task2_PassCheck
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // проверка длины пароля
        private bool CheckPasswordLength(string password)
        {
            return password.Length >= 8;
        }

        // проверка наличия хотя бы одной цифры
        private bool CheckPasswordDigits(string password)
        {
            return password.Any(char.IsDigit);
        }

        // выводит оценки надежности пароля
        private string ShowPasswordStrength(string password)
        {
            bool lengthOk = CheckPasswordLength(password);
            bool digitOk = CheckPasswordDigits(password);

            if (lengthOk && digitOk)
                return "Надёжный";
            else if (lengthOk || digitOk)
                return "Средний";
            else
                return "Слабый";
        }
        private void btnCheck_Click(object sender, EventArgs e)
        {
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите пароль!", "Ошибка");
                return;
            }

            // проверяем каждый критерий
            bool lengthOk = CheckPasswordLength(password);
            bool digitOk = CheckPasswordDigits(password);

            // получаем общую оценку
            string strength = ShowPasswordStrength(password);

            lblLengthResult.Text = lengthOk ? "✓ Длина: OK (≥ 8 символов)" : "✗ Длина: меньше 8 символов";
            lblDigitResult.Text = digitOk ? "✓ Цифры: есть" : "✗ Цифры: нет";
            lblStrengthResult.Text = $"Надежность пароля: {strength}";

            // меняем цвет в зависимости от надежности
            if (strength == "Надёжный")
                lblStrengthResult.ForeColor = Color.Green;
            else if (strength == "Средний")
                lblStrengthResult.ForeColor = Color.Orange;
            else
                lblStrengthResult.ForeColor = Color.Red;
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtPassword.Clear();
            lblLengthResult.Text = "Результат проверки длины:";
            lblDigitResult.Text = "Результат проверки цифр:";
            lblStrengthResult.Text = "Надежность пароля:";
            lblStrengthResult.ForeColor = Color.Black;
            txtPassword.Focus();
        }
    }
}
