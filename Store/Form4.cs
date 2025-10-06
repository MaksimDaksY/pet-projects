using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OnlineStore
{
    public partial class Bag : Form
    {
        int cost = 0;
        public Bag()
        {
            InitializeComponent();
            this.CostLabel.BackColor = Color.Transparent;
            this.TotalCostLabel.BackColor = Color.Transparent;
            this.CashLabel.BackColor = Color.Transparent;
            this.MoneyLabel.BackColor = Color.Transparent;
        }

        private void Bag_Load(object sender, EventArgs e)
        {
            MoneyLabel.Text = MainForm.Balance.ToString() + " ₽";
            for (int i = 0; i < MainForm.products.Count; i++)
            {
                cost += MainForm.products[i].totalAmount;
            }
            for (int i = 0; i < MainForm.products1.Count; i++)
            {
                cost += Convert.ToInt32(MainForm.products1[i].totalAmount);
            }
            MainForm.FinalCost = cost;
            if (MainForm.FinalCost == 0)
            {
                BuyButton.Enabled = false;
                DeleteButton.Enabled = false;
            }
            else
            {
                BuyButton.Enabled = true;
                DeleteButton.Enabled = true;
            }
            TotalCostLabel.Text = MainForm.FinalCost.ToString() + " ₽";
        }

        private void BuyButton_Click(object sender, EventArgs e)
        {
            if (MainForm.Balance < MainForm.FinalCost)
            {
                MessageBox.Show("На балансе не хватает средств");
                return;
            }
            else
            {
                MainForm.Balance -= MainForm.FinalCost;
                MessageBox.Show("Куплено");
                ItemsListBox.Items.Clear();
                MainForm.products.Clear();
                MainForm.products1.Clear();
                MainForm.FinalCost = 0;
                TotalCostLabel.Text = "0 ₽";
                MoneyLabel.Text = MainForm.Balance.ToString() + " ₽";
                this.Close();
            }
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            int cost = 0;
            if (ItemsListBox.SelectedIndex < 0)
            {
                MessageBox.Show("Выберите товар, который хотите удалить");
                return;
            }
            if (ItemsListBox.SelectedIndex < MainForm.products.Count)
            {
                MainForm.products.RemoveAt(ItemsListBox.SelectedIndex);
            }
            else if (ItemsListBox.SelectedIndex >= MainForm.products.Count)
            {
                MainForm.products1.RemoveAt(ItemsListBox.SelectedIndex - MainForm.products.Count);
            }
            TotalCostLabel.Text = MainForm.FinalCost.ToString() + " ₽";
            ItemsListBox.Items.Clear();
            for (int j = 0; j < MainForm.products.Count; j++)
            {
                cost += MainForm.products[j].totalAmount;
                if (MainForm.products[j] != null)
                    ItemsListBox.Items.Add(MainForm.products[j].Write);
            }
            for (int j = 0; j < MainForm.products1.Count; j++)
            {
                cost += Convert.ToInt32(MainForm.products1[j].totalAmount);
                if (MainForm.products1[j] != null)
                    ItemsListBox.Items.Add(MainForm.products1[j].Write);
            }
            MainForm.FinalCost = cost;
            TotalCostLabel.Text = cost.ToString() + " ₽";
        }
    }
}
