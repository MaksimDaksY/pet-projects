using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OnlineStore
{
    public partial class MainForm : Form
    {
        public static List<Products<int>> products = new List<Products<int>>();
        public static List<Products<double>> products1 = new List<Products<double>>();
        Product it;

        public static bool flag;
        public static bool flagOpt;
        public static bool flagOptAdd;
        public static int Balance;
        public static int FinalCost;
        public MainForm()
        {
            InitializeComponent();
            this.label1.BackColor = Color.Transparent;
        }
        private void tent3x3Button_Click(object sender, EventArgs e)
        {
            AddForm addForm = new AddForm();
            string[] size = new string[] { "Двухместная", "Трёхместная", "Четырёхместная" };
            addForm.ItemLabel.Text = "Палатка зелёная, цена от 1500 ₽";
            addForm.SizeComboBox.Items.AddRange(size);
            addForm.ShowDialog();
            if (flag == true)
            {
                it = new TentGreen("Палатка зелёная", 1500, Convert.ToInt32(addForm.CountTextBox.Text), Convert.ToString(addForm.SizeComboBox.SelectedItem));
                it.calc();
                if (it is Products<int> intProduct)
                    products.Add(intProduct);
                else if (it is Products<double> doubleProduct)
                    products1.Add(doubleProduct);
                flag = false;
            }
        }

        private void bagButton_Click(object sender, EventArgs e)
        {
            Bag bag = new Bag();
            for (int i = 0; i < products.Count; i++)
            {
                if (products[i] != null)
                    bag.ItemsListBox.Items.Add(products[i].Write);
            }
            for (int i = 0; i < products1.Count; i++)
            {
                if (products1[i] != null)
                    bag.ItemsListBox.Items.Add(products1[i].Write);
            }
            bag.ShowDialog();
        }

        private void CashButton_Click(object sender, EventArgs e)
        {
            MoneyForm moneyForm = new MoneyForm();
            moneyForm.ShowDialog();
        }

        private void TentBlue_Click(object sender, EventArgs e)
        {
            AddForm addForm = new AddForm();
            string[] size = new string[] { "Двухместная", "Трёхместная", "Четырёхместная" };
            addForm.ItemLabel.Text = "Палатка синяя, цена от 1750 ₽";
            addForm.SizeComboBox.Items.AddRange(size);
            addForm.ShowDialog();
            if (flag == true)
            {
                it = new TentBlue("Палатка синяя", 1750, Convert.ToInt32(addForm.CountTextBox.Text), Convert.ToString(addForm.SizeComboBox.SelectedItem));
                it.calc();
                if (it is Products<int> intProduct)
                    products.Add(intProduct);
                else if (it is Products<double> doubleProduct)
                    products1.Add(doubleProduct);
                flag = false;
            }
        }
        private void TentWinter_Click(object sender, EventArgs e)
        {
            AddForm addForm = new AddForm();
            string[] size = new string[] { "Двухместная", "Трёхместная", "Четырёхместная" };
            addForm.ItemLabel.Text = "Палатка зимняя, цена от 2000 ₽";
            addForm.SizeComboBox.Items.AddRange(size);
            addForm.ShowDialog();
            if (flag == true)
            {
                it = new TentWinter("Палатка зимняя", 2000, Convert.ToInt32(addForm.CountTextBox.Text), Convert.ToString(addForm.SizeComboBox.SelectedItem));
                it.calc();
                if (it is Products<int> intProduct)
                    products.Add(intProduct);
                else if (it is Products<double> doubleProduct)
                    products1.Add(doubleProduct);
                flag = false;
            }
        }

        private void TentMoreWinter_Click(object sender, EventArgs e)
        {
            AddForm addForm = new AddForm();
            string[] size = new string[] { "Двухместная", "Трёхместная", "Четырёхместная" };
            addForm.ItemLabel.Text = "Палатка зимняя (утепленная),\rцена от 2500 ₽";
            addForm.SizeComboBox.Items.AddRange(size);
            addForm.ShowDialog();
            if (flag == true)
            {
                it = new TentMoreWinter("Палатка зимняя (утепленная)", 2500, Convert.ToInt32(addForm.CountTextBox.Text), Convert.ToString(addForm.SizeComboBox.SelectedItem));
                it.calc();
                if (it is Products<int> intProduct)
                    products.Add(intProduct);
                else if (it is Products<double> doubleProduct)
                    products1.Add(doubleProduct);
                flag = false;
            }
        }

        private void BatteryButton_Click(object sender, EventArgs e)
        {
            flagOpt = true;
            AddForm addForm = new AddForm();
            string[] size = new string[] { "AAAA", "AAA", "AA" };
            addForm.ItemLabel.Text = "Батарейки, цена от 50 ₽";
            addForm.SizeComboBox.Items.AddRange(size);
            addForm.ShowDialog();
            if (flag == true)
            {
                it = new Battery("Батарейки", 50, Convert.ToInt32(addForm.CountTextBox.Text), Convert.ToString(addForm.SizeComboBox.SelectedItem));
                it.calc();
                if (it is Products<int> intProduct)
                    products.Add(intProduct);
                else if (it is Products<double> doubleProduct)
                    products1.Add(doubleProduct);
                flag = false;
            }
            if (flagOptAdd == true)
            {
                Battery bt = new Battery("Батарейки", 25, 0, Convert.ToString(addForm.SizeComboBox.SelectedItem));
                bt++;
                bt.calc();
                if (bt is Products<int>)
                    products.Add(bt);
                flagOptAdd = false;
                flag = false;
            }
        }

        private void FireButton_Click(object sender, EventArgs e)
        {
            AddForm addForm = new AddForm();
            string[] size = new string[] { "0.5 л.", "0.75 л.", "1.25 л." };
            addForm.ItemLabel.Text = "Розжиг, цена от 125 ₽";
            addForm.SizeComboBox.Items.AddRange(size);
            addForm.ShowDialog();
            if (flag == true)
            {
                it = new Fire("Розжиг", 125, Convert.ToInt32(addForm.CountTextBox.Text), Convert.ToString(addForm.SizeComboBox.SelectedItem));
                it.calc();
                if (it is Products<int> intProduct)
                    products.Add(intProduct);
                else if (it is Products<double> doubleProduct)
                    products1.Add(doubleProduct);
                flag = false;
            }
        }
        private void ManClothes_Click(object sender, EventArgs e)
        {
            AddForm addForm = new AddForm();
            string[] size = new string[] { "46", "48", "50" };
            addForm.ItemLabel.Text = "Мужской костюм,\rцена от 1800 ₽";
            addForm.SizeComboBox.Items.AddRange(size);
            addForm.ShowDialog();
            if (flag == true)
            {
                it = new ManClothes("Мужской костюм", 1800, Convert.ToInt32(addForm.CountTextBox.Text), Convert.ToString(addForm.SizeComboBox.SelectedItem));
                it.calc();
                if (it is Products<int> intProduct)
                    products.Add(intProduct);
                else if (it is Products<double> doubleProduct)
                    products1.Add(doubleProduct);
                flag = false;
            }
        }
        private void WomenClothes_Click(object sender, EventArgs e)
        {
            AddForm addForm = new AddForm();
            string[] size = new string[] { "38", "40", "42" };
            addForm.ItemLabel.Text = "Женский костюм,\rцена от 1600 ₽";
            addForm.SizeComboBox.Items.AddRange(size);
            addForm.ShowDialog();
            if (flag == true)
            {
                it = new WomanClothes("Женский костюм", 1600, Convert.ToInt32(addForm.CountTextBox.Text), Convert.ToString(addForm.SizeComboBox.SelectedItem));
                it.calc();
                if (it is Products<int> intProduct)
                    products.Add(intProduct);
                else if (it is Products<double> doubleProduct)
                    products1.Add(doubleProduct);
                flag = false;
            }
        }

        private void GPSButton_Click(object sender, EventArgs e)
        {
            AddForm addForm = new AddForm();
            string[] size = new string[] { "модель 3.0", "модель 4.0", "модель 5.0" };
            addForm.ItemLabel.Text = "GPS, цена от 2500 ₽";
            addForm.SizeComboBox.Items.AddRange(size);
            addForm.ShowDialog();
            if (flag == true)
            {
                it = new GPS("GPS", 2500, Convert.ToInt32(addForm.CountTextBox.Text), Convert.ToString(addForm.SizeComboBox.SelectedItem));
                it.calc();
                if (it is Products<int> intProduct)
                    products.Add(intProduct);
                else if (it is Products<double> doubleProduct)
                    products1.Add(doubleProduct);
                flag = false;
            }
        }

        private void CompasButton_Click(object sender, EventArgs e)
        {
            AddForm addForm = new AddForm();
            string[] size = new string[] { "погрешность 5", "погрешность 4", "погрешность 3" };
            addForm.ItemLabel.Text = "Компас, цена от 1900 ₽";
            addForm.SizeComboBox.Items.AddRange(size);
            addForm.ShowDialog();
            if (flag == true)
            {
                it = new Kompas("Компас", 1900, Convert.ToInt32(addForm.CountTextBox.Text), Convert.ToString(addForm.SizeComboBox.SelectedItem));
                it.calc();
                if (it is Products<int> intProduct)
                    products.Add(intProduct);
                else if (it is Products<double> doubleProduct)
                    products1.Add(doubleProduct);
                flag = false;
            }
        }

        private void MapButton_Click(object sender, EventArgs e)
        {
            AddForm addForm = new AddForm();
            string[] size = new string[] { "площадь 3 м^2", "площадь 7 м^2", "площадь 10 м^2" };
            addForm.ItemLabel.Text = "Карта, цена от 600 ₽";
            addForm.SizeComboBox.Items.AddRange(size);
            addForm.ShowDialog();
            if (flag == true)
            {
                it = new Map("Карта", 600, Convert.ToInt32(addForm.CountTextBox.Text), Convert.ToString(addForm.SizeComboBox.SelectedItem));
                it.calc();
                if (it is Products<int> intProduct)
                    products.Add(intProduct);
                else if (it is Products<double> doubleProduct)
                    products1.Add(doubleProduct);
                flag = false;
            }
        }

        private void RadioButton_Click(object sender, EventArgs e)
        {
            AddForm addForm = new AddForm();
            string[] size = new string[] { "дальность действия 5 км", "дальность действия 10 км", "дальность действия 15 км" };
            addForm.ItemLabel.Text = "Рация, цена от 1500 ₽";
            addForm.SizeComboBox.Items.AddRange(size);
            addForm.ShowDialog();
            if (flag == true)
            {
                it = new Radio("Рация", 1500, Convert.ToInt32(addForm.CountTextBox.Text), Convert.ToString(addForm.SizeComboBox.SelectedItem));
                it.calc();
                if (it is Products<int> intProduct)
                    products.Add(intProduct);
                else if (it is Products<double> doubleProduct)
                    products1.Add(doubleProduct);
                flag = false;
            }
        }

        private void SaperButton_Click(object sender, EventArgs e)
        {
            AddForm addForm = new AddForm();
            string[] size = new string[] { "Маленькая", "Средняя", "Большая" };
            addForm.ItemLabel.Text = "Сапёрная лопатка,\rцена от 1000 ₽";
            addForm.SizeComboBox.Items.AddRange(size);
            addForm.ShowDialog();
            if (flag == true)
            {
                it = new Saper("Сапёрная лопатка", 1000, Convert.ToInt32(addForm.CountTextBox.Text), Convert.ToString(addForm.SizeComboBox.SelectedItem));
                it.calc();
                if (it is Products<int> intProduct)
                    products.Add(intProduct);
                else if (it is Products<double> doubleProduct)
                    products1.Add(doubleProduct);
                flag = false;
            }
        }

        private void LightButton_Click(object sender, EventArgs e)
        {
            AddForm addForm = new AddForm();
            string[] size = new string[] { "Карманный", "Большой", "Налобный" };
            addForm.ItemLabel.Text = "Фонарь, цена от 150 ₽";
            addForm.SizeComboBox.Items.AddRange(size);
            addForm.ShowDialog();
            if (flag == true)
            {
                it = new Light("Фонарь", 150, Convert.ToInt32(addForm.CountTextBox.Text), Convert.ToString(addForm.SizeComboBox.SelectedItem));
                it.calc();
                if (it is Products<int> intProduct)
                    products.Add(intProduct);
                else if (it is Products<double> doubleProduct)
                    products1.Add(doubleProduct);
                flag = false;
            }
        }

        private void PlateButton_Click(object sender, EventArgs e)
        {
            AddForm addForm = new AddForm();
            string[] size = new string[] { "Маленькая", "Средняя", "Большая" };
            addForm.ItemLabel.Text = "Походная плита, цена от 1500 ₽";
            addForm.SizeComboBox.Items.AddRange(size);
            addForm.ShowDialog();
            if (flag == true)
            {
                it = new Plate("Походная плита", 1500, Convert.ToInt32(addForm.CountTextBox.Text), Convert.ToString(addForm.SizeComboBox.SelectedItem));
                it.calc();
                if (it is Products<int> intProduct)
                    products.Add(intProduct);
                else if (it is Products<double> doubleProduct)
                    products1.Add(doubleProduct);
                flag = false;
            }
        }

        private void RopeButton_Click(object sender, EventArgs e)
        {
            AddForm addForm = new AddForm();
            string[] size = new string[] { "длина 10 м", "длина 25 м", "длина 50 м" };
            addForm.ItemLabel.Text = "Верёвка, цена от 150 ₽";
            addForm.SizeComboBox.Items.AddRange(size);
            addForm.ShowDialog();
            if (flag == true)
            {
                it = new Rope("Верёвка", 150, Convert.ToInt32(addForm.CountTextBox.Text), Convert.ToString(addForm.SizeComboBox.SelectedItem));
                it.calc();
                if (it is Products<int> intProduct)
                    products.Add(intProduct);
                else if (it is Products<double> doubleProduct)
                    products1.Add(doubleProduct);
                flag = false;
            }
        }

        private void BinocularusButton_Click(object sender, EventArgs e)
        {
            AddForm addForm = new AddForm();
            string[] size = new string[] { "дальность приближения 250 м", "дальность приближения 350 м", "дальность приближения 450 м" };
            addForm.ItemLabel.Text = "Бинокль, цена от 550 ₽";
            addForm.SizeComboBox.Items.AddRange(size);
            addForm.ShowDialog();
            if (flag == true)
            {
                it = new Binoculare("Бинокль", 550, Convert.ToInt32(addForm.CountTextBox.Text), Convert.ToString(addForm.SizeComboBox.SelectedItem));
                it.calc();
                if (it is Products<int> intProduct)
                    products.Add(intProduct);
                else if (it is Products<double> doubleProduct)
                    products1.Add(doubleProduct);
                flag = false;
            }
        }
    }
}
