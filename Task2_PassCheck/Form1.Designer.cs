using System;
using System.Drawing;
using System.Windows.Forms;

namespace Task2_PassCheck
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtPassword;
        private Button btnCheck;
        private Button btnClear;
        private Label lblLengthResult;
        private Label lblDigitResult;
        private Label lblStrengthResult;
        private Label label1;
        private Label label2;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtPassword = new TextBox();
            this.btnCheck = new Button();
            this.btnClear = new Button();
            this.lblLengthResult = new Label();
            this.lblDigitResult = new Label();
            this.lblStrengthResult = new Label();
            this.label1 = new Label();
            this.label2 = new Label();
            this.SuspendLayout();

            this.label1.AutoSize = true;
            this.label1.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            this.label1.Location = new Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new Size(183, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "Проверка пароля";

            this.label2.AutoSize = true;
            this.label2.Location = new Point(12, 40);
            this.label2.Name = "label2";
            this.label2.Size = new Size(48, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Пароль:";

            this.txtPassword.Location = new Point(66, 37);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new Size(200, 20);
            this.txtPassword.TabIndex = 2;
            this.txtPassword.UseSystemPasswordChar = true;

            this.btnCheck.Location = new Point(15, 70);
            this.btnCheck.Name = "btnCheck";
            this.btnCheck.Size = new Size(120, 30);
            this.btnCheck.TabIndex = 3;
            this.btnCheck.Text = "Проверить пароль";
            this.btnCheck.UseVisualStyleBackColor = true;
            this.btnCheck.Click += new EventHandler(this.btnCheck_Click);

            this.btnClear.Location = new Point(150, 70);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new Size(100, 30);
            this.btnClear.TabIndex = 4;
            this.btnClear.Text = "Очистить";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new EventHandler(this.btnClear_Click);

            this.lblLengthResult.AutoSize = true;
            this.lblLengthResult.Location = new Point(15, 120);
            this.lblLengthResult.Name = "lblLengthResult";
            this.lblLengthResult.Size = new Size(136, 13);
            this.lblLengthResult.TabIndex = 5;
            this.lblLengthResult.Text = "Результат проверки длины:";

            this.lblDigitResult.AutoSize = true;
            this.lblDigitResult.Location = new Point(15, 150);
            this.lblDigitResult.Name = "lblDigitResult";
            this.lblDigitResult.Size = new Size(134, 13);
            this.lblDigitResult.TabIndex = 6;
            this.lblDigitResult.Text = "Результат проверки цифр:";

            this.lblStrengthResult.AutoSize = true;
            this.lblStrengthResult.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            this.lblStrengthResult.Location = new Point(15, 190);
            this.lblStrengthResult.Name = "lblStrengthResult";
            this.lblStrengthResult.Size = new Size(131, 15);
            this.lblStrengthResult.TabIndex = 7;
            this.lblStrengthResult.Text = "Надежность пароля:";

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(284, 241);
            this.Controls.Add(this.lblStrengthResult);
            this.Controls.Add(this.lblDigitResult);
            this.Controls.Add(this.lblLengthResult);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnCheck);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Проверка пароля";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

