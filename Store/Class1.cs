using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineStore
{
    public abstract class Product
    {
        public abstract void calc();
        public abstract string Write { get; }
    }
    public abstract class Products<T> : Product
    {
        public T totalAmount;
        public virtual string Size { get; set; }
    }
    public class TentGreen : Products<int>
    {
        private string name;
        private int amount;
        private int count;
        private string size;
        public override void calc()
        {
            if (size == "Двухместная")
                totalAmount = amount * count;
            if (size == "Трёхместная")
                totalAmount = (amount + 250) * count;
            if (size == "Четырёхместная")
                totalAmount = (amount + 500) * count;
        }
        public TentGreen(string name, int amount, int count, string size)
        {
            this.name = name;
            this.amount = amount;
            this.count = count;
            this.size = size;
        }
        public int Amount => amount;
        public int Count => count;
        public override string Size => size;
        public override string Write => name + ", " + size.ToString() + ", " + count.ToString() + " шт." + ", Стоимость: " + totalAmount.ToString() + " ₽";
    }
    public class TentBlue : Products<int>
    {
        private string name;
        private int amount;
        private int count;
        private string size;
        public override void calc()
        {
            if (size == "Двухместная")
                totalAmount = amount * count;
            if (size == "Трёхместная")
                totalAmount = (amount + 350) * count;
            if (size == "Четырёхместная")
                totalAmount = (amount + 450) * count;
        }
        public TentBlue(string name, int amount, int count, string size)
        {
            this.name = name;
            this.amount = amount;
            this.count = count;
            this.size = size;
        }
        public int Amount => amount;
        public int Count => count;
        public override string Size => size;
        public override string Write => name + ", " + size.ToString() + ", " + count.ToString() + " шт." + ", Стоимость: " + totalAmount.ToString() + " ₽";
    }
    public class TentWinter : Products<int>
    {
        private string name;
        private int amount;
        private int count;
        private string size;
        public override void calc()
        {
            if (size == "Двухместная")
                totalAmount = amount * count;
            if (size == "Трёхместная")
                totalAmount = (amount + 450) * count;
            if (size == "Четырёхместная")
                totalAmount = (amount + 750) * count;
        }
        public TentWinter(string name, int amount, int count, string size)
        {
            this.name = name;
            this.amount = amount;
            this.count = count;
            this.size = size;
        }
        public int Amount => amount;
        public int Count => count;
        public override string Size => size;
        public override string Write => name + ", " + size.ToString() + ", " + count.ToString() + " шт." + ", Стоимость: " + totalAmount.ToString() + " ₽";
    }
    public class TentMoreWinter : Products<int>
    {
        private string name;
        private int amount;
        private int count;
        private string size;
        public override void calc()
        {
            if (size == "Двухместная")
                totalAmount = amount * count;
            if (size == "Трёхместная")
                totalAmount = (amount + 600) * count;
            if (size == "Четырёхместная")
                totalAmount = (amount + 900) * count;
        }
        public TentMoreWinter(string name, int amount, int count, string size)
        {
            this.name = name;
            this.amount = amount;
            this.count = count;
            this.size = size;
        }
        public int Amount => amount;
        public int Count => count;
        public override string Size => size;
        public override string Write => name + ", " + size.ToString() + ", " + count.ToString() + " шт." + ", Стоимость: " + totalAmount.ToString() + " ₽";
    }
    public class Battery : Products<int>
    {
        private string name;
        private int amount;
        private int count;
        private string size;
        public override void calc()
        {
            if (size == "AAAA")
                totalAmount = amount * count;
            if (size == "AAA")
                totalAmount = (amount + 10) * count;
            if (size == "AA")
                totalAmount = (amount + 25) * count;
        }
        public Battery(string name, int amount, int count, string size)
        {
            this.name = name;
            this.amount = amount;
            this.count = count;
            this.size = size;
        }
        public int Amount => amount;
        public int Count => count;
        public override string Size => size;
        public override string Write => name + ", " + size.ToString() + ", " + count.ToString() + " шт." + ", Стоимость: " + totalAmount.ToString() + " ₽";
        public static Battery operator ++(Battery a)
        {
            return new Battery(a.name, a.amount, a.count + 50, a.size);
        }
    }
    public class Fire : Products<double>
    {
        private string name;
        private int amount;
        private int count;
        private string size;
        public override void calc()
        {
            if (size == "0.5 л.")
                totalAmount = amount * count;
            if (size == "0.75 л.")
                totalAmount = (amount + 125.50) * count;
            if (size == "1.25 л.")
                totalAmount = (amount + 250.50) * count;
        }
        public Fire(string name, int amount, int count, string size)
        {
            this.name = name;
            this.amount = amount;
            this.count = count;
            this.size = size;
        }
        public int Amount => amount;
        public int Count => count;
        public override string Size => size;
        public override string Write => name + ", " + count.ToString() + " шт. по " + size.ToString() + ", Стоимость: " + totalAmount.ToString() + " ₽";
    }
    public class ManClothes : Products<int>
    {
        private string name;
        private int amount;
        private int count;
        private string size;
        public override void calc()
        {
            if (size == "46")
                totalAmount = amount * count;
            if (size == "48")
                totalAmount = (amount + 400) * count;
            if (size == "50")
                totalAmount = (amount + 700) * count;
        }
        public ManClothes(string name, int amount, int count, string size)
        {
            this.name = name;
            this.amount = amount;
            this.count = count;
            this.size = size;
        }
        public int Amount => amount;
        public int Count => count;
        public override string Size => size;
        public override string Write => name + ", " + size.ToString() + " размер, " + count.ToString() + " шт." + ", Стоимость: " + totalAmount.ToString() + " ₽";
    }
    public class WomanClothes : Products<int>
    {
        private string name;
        private int amount;
        private int count;
        private string size;
        public override void calc()
        {
            if (size == "38")
                totalAmount = amount * count;
            if (size == "40")
                totalAmount = (amount + 400) * count;
            if (size == "42")
                totalAmount = (amount + 700) * count;
        }
        public WomanClothes(string name, int amount, int count, string size)
        {
            this.name = name;
            this.amount = amount;
            this.count = count;
            this.size = size;
        }
        public int Amount => amount;
        public int Count => count;
        public override string Size => size;
        public override string Write => name + ", " + size.ToString() + " размер, " + count.ToString() + " шт." + ", Стоимость: " + totalAmount.ToString() + " ₽";
    }
    public class GPS : Products<int>
    {
        private string name;
        private int amount;
        private int count;
        private string size;
        public override void calc()
        {
            if (size == "модель 3.0")
                totalAmount = amount * count;
            if (size == "модель 4.0")
                totalAmount = (amount + 500) * count;
            if (size == "модель 5.0")
                totalAmount = (amount + 1000) * count;
        }
        public GPS(string name, int amount, int count, string size)
        {
            this.name = name;
            this.amount = amount;
            this.count = count;
            this.size = size;
        }
        public int Amount => amount;
        public int Count => count;
        public override string Size => size;
        public override string Write => name + ", модель: " + size.ToString() + ", " + count.ToString() + " шт." + ", Стоимость: " + totalAmount.ToString() + " ₽";
    }
    public class Kompas : Products<int>
    {
        private string name;
        private int amount;
        private int count;
        private string size;
        public override void calc()
        {
            if (size == "погрешность 5")
                totalAmount = amount * count;
            if (size == "погрешность 4")
                totalAmount = (amount + 450) * count;
            if (size == "погрешность 3")
                totalAmount = (amount + 850) * count;
        }
        public Kompas(string name, int amount, int count, string size)
        {
            this.name = name;
            this.amount = amount;
            this.count = count;
            this.size = size;
        }
        public int Amount => amount;
        public int Count => count;
        public override string Size => size;
        public override string Write => name + ", " + size.ToString() + ", " + count.ToString() + " шт." + ", Стоимость: " + totalAmount.ToString() + " ₽";
    }
    public class Map : Products<int>
    {
        private string name;
        private int amount;
        private int count;
        private string size;
        public override void calc()
        {
            if (size == "площадь 3 м^2")
                totalAmount = amount * count;
            if (size == "площадь 7 м^2")
                totalAmount = (amount + 250) * count;
            if (size == "площадь 10 м^2")
                totalAmount = (amount + 450) * count;
        }
        public Map(string name, int amount, int count, string size)
        {
            this.name = name;
            this.amount = amount;
            this.count = count;
            this.size = size;
        }
        public int Amount => amount;
        public int Count => count;
        public override string Size => size;
        public override string Write => name + ", " + size.ToString() + ", " + count.ToString() + " шт." + ", Стоимость: " + totalAmount.ToString() + " ₽";
    }
    public class Radio : Products<int>
    {
        private string name;
        private int amount;
        private int count;
        private string size;
        public override void calc()
        {
            if (size == "дальность действия 5 км")
                totalAmount = amount * count;
            if (size == "дальность действия 10 км")
                totalAmount = (amount + 650) * count;
            if (size == "дальность действия 15 км")
                totalAmount = (amount + 1150) * count;
        }
        public Radio(string name, int amount, int count, string size)
        {
            this.name = name;
            this.amount = amount;
            this.count = count;
            this.size = size;
        }
        public int Amount => amount;
        public int Count => count;
        public override string Size => size;
        public override string Write => name + ", " + size.ToString() + ", " + count.ToString() + " шт." + ", Стоимость: " + totalAmount.ToString() + " ₽";
    }
    public class Saper : Products<int>
    {
        private string name;
        private int amount;
        private int count;
        private string size;
        public override void calc()
        {
            if (size == "Маленькая")
                totalAmount = amount * count;
            if (size == "Средняя")
                totalAmount = (amount + 800) * count;
            if (size == "Большая")
                totalAmount = (amount + 1500) * count;
        }
        public Saper(string name, int amount, int count, string size)
        {
            this.name = name;
            this.amount = amount;
            this.count = count;
            this.size = size;
        }
        public int Amount => amount;
        public int Count => count;
        public override string Size => size;
        public override string Write => name + ", " + size.ToString() + ", " + count.ToString() + " шт." + ", Стоимость: " + totalAmount.ToString() + " ₽";
    }
    public class Light : Products<int>
    {
        private string name;
        private int amount;
        private int count;
        private string size;
        public override void calc()
        {
            if (size == "Карманный")
                totalAmount = amount * count;
            if (size == "Большой")
                totalAmount = (amount + 600) * count;
            if (size == "Налобный")
                totalAmount = (amount + 350) * count;
        }
        public Light(string name, int amount, int count, string size)
        {
            this.name = name;
            this.amount = amount;
            this.count = count;
            this.size = size;
        }
        public int Amount => amount;
        public int Count => count;
        public override string Size => size;
        public override string Write => name + ", " + size.ToString() + ", " + count.ToString() + " шт." + ", Стоимость: " + totalAmount.ToString() + " ₽";
    }
    public class Plate : Products<int>
    {
        private string name;
        private int amount;
        private int count;
        private string size;
        public override void calc()
        {
            if (size == "Маленькая")
                totalAmount = amount * count;
            if (size == "Средняя")
                totalAmount = (amount + 800) * count;
            if (size == "Большая")
                totalAmount = (amount + 1200) * count;
        }
        public Plate(string name, int amount, int count, string size)
        {
            this.name = name;
            this.amount = amount;
            this.count = count;
            this.size = size;
        }
        public int Amount => amount;
        public int Count => count;
        public override string Size => size;
        public override string Write => name + ", " + size.ToString() + ", " + count.ToString() + " шт." + ", Стоимость: " + totalAmount.ToString() + " ₽";
    }
    public class Rope : Products<int>
    {
        private string name;
        private int amount;
        private int count;
        private string size;
        public override void calc()
        {
            if (size == "длина 10 м")
                totalAmount = amount * count;
            if (size == "длина 25 м")
                totalAmount = (amount + 250) * count;
            if (size == "длина 50 м")
                totalAmount = (amount + 450) * count;
        }
        public Rope(string name, int amount, int count, string size)
        {
            this.name = name;
            this.amount = amount;
            this.count = count;
            this.size = size;
        }
        public int Amount => amount;
        public int Count => count;
        public override string Size => size;
        public override string Write => name + ", " + size.ToString() + ", " + count.ToString() + " шт." + ", Стоимость: " + totalAmount.ToString() + " ₽";
    }
    public class Binoculare : Products<int>
    {
        private string name;
        private int amount;
        private int count;
        private string size;
        public override void calc()
        {
            if (size == "дальность приближения 250 м")
                totalAmount = amount * count;
            if (size == "дальность приближения 350 м")
                totalAmount = (amount + 500) * count;
            if (size == "дальность приближения 450 м")
                totalAmount = (amount + 700) * count;
        }
        public Binoculare(string name, int amount, int count, string size)
        {
            this.name = name;
            this.amount = amount;
            this.count = count;
            this.size = size;
        }
        public int Amount => amount;
        public int Count => count;
        public override string Size => size;
        public override string Write => name + ", " + size.ToString() + ", " + count.ToString() + " шт." + ", Стоимость: " + totalAmount.ToString() + " ₽";
    }
}

