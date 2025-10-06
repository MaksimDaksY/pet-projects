using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.LinkLabel;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace OnlineStore
{
    public partial class LoginForm : Form
    {
        string filePath1 = @"C:/Users/Максим/source/repos/OnlineStore/Users.txt";
        string filePath2 = @"C:/Users/Максим/source/repos/OnlineStore/Passwords.txt";
        string[] logins;
        string[] passwords;
        bool flagL = false;
        bool flagP = false;
        int userLogin;
        public LoginForm()
        {
            InitializeComponent();
            this.label1.BackColor = Color.Transparent;
            this.loginLabel.BackColor = Color.Transparent;
            this.PasswordLabel.BackColor = Color.Transparent;
            this.Size = new Size(450, 500);
            CancelButton.Click += CancelButton_Click;
            try
            {
                if (File.Exists(filePath1) && File.Exists(filePath2))
                {
                    logins = File.ReadAllLines(filePath1);
                    passwords = File.ReadAllLines(filePath2);
                }
                else
                {
                    MessageBox.Show("Один или оба файла не найдены", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            catch (IOException ex)
            {
                MessageBox.Show($"Ошибка ввода/вывода: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show($"Доступ к файлам запрещен: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Общая ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void AcceptButton_Click(object sender, EventArgs e)
        {
            flagL = false;
            flagP = false;
            for (int i = 0; i < logins.Length; i++)
            {
                if (loginTextBox.Text == logins[i])
                {
                    flagL = true;
                    userLogin = i;
                    break;
                }
            }
            if (flagL && PasswordTextBox.Text == passwords[userLogin])
                flagP = true;

            if (flagL && flagP)
            {
                MainForm mainForm = new MainForm();
                mainForm.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Неправильный логин или пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < logins.Length; i++)
            {
                if (logins[i] == loginTextBox.Text)
                {
                    MessageBox.Show("Такой пользователь уже зарегистрирован", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            if (loginTextBox.Text.Length == 0 || PasswordTextBox.Text.Length == 0)
            {
                MessageBox.Show("Логин и пароль не могут быть пустыми", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            StreamWriter file1 = new StreamWriter(filePath1, true);
            file1.WriteLine(loginTextBox.Text);
            file1.Close();
            StreamWriter file2 = new StreamWriter(filePath2, true);
            file2.WriteLine(PasswordTextBox.Text);
            file2.Close();
            MessageBox.Show("Вы зарегистрированы", "Успех");
            MainForm mainForm = new MainForm();
            mainForm.ShowDialog();
            this.Close();
        }
    }
}