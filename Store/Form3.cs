using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OnlineStore
{
    public partial class AddForm : Form
    {
        public AddForm()
        {
            InitializeComponent();
            OptButton.Visible = false;
            if (SizeComboBox.SelectedIndex == -1)
                OptButton.Enabled = false;
            if (MainForm.flagOpt == true)
                OptButton.Visible = true;
            MainForm.flagOpt = false;
            this.ItemLabel.BackColor = Color.Transparent;
            this.SizeLabel.BackColor = Color.Transparent;
            this.CountLabel.BackColor = Color.Transparent;
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            if (CountTextBox.Text.Length < 1)
                return;
            if (SizeComboBox.SelectedIndex < 0)
                return;
            MainForm.flag = true;
            this.Close();
        }

        private void CountTextBox_TextChanged(object sender, EventArgs e)
        {
            OptButton.Enabled = false;
            if (CountTextBox.Text.Length < 1)
                OptButton.Enabled = true;
        }

        private void OptButton_Click(object sender, EventArgs e)
        {
            MainForm.flagOptAdd = true;
            MainForm.flag = false;
            this.Close();
        }

        private void SizeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (SizeComboBox.SelectedIndex != -1)
                OptButton.Enabled = true;
            else
                OptButton.Enabled = false;
        }
    }
}
