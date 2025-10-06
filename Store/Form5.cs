using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace OnlineStore
{
    public partial class MoneyForm : Form
    {
        public MoneyForm()
        {
            InitializeComponent();
            this.label1.BackColor = Color.Transparent;
        }

        private void MoneyButton_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < MoneyTextBox.Text.Length; i++)
            {
                if (!Char.IsDigit(MoneyTextBox.Text, i))
                    return;
            }
            MainForm.Balance += Convert.ToInt32(MoneyTextBox.Text);
            MessageBox.Show("Баланс успешно пополнен");
            this.Close();
        }
    }
}
