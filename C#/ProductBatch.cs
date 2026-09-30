using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal class ProductBatch
    {
        // переменные
        private string name;
        private int totalQuantity;
        private string supplyDate = "";
        private int soldQuantity = 0;
        private int writtenOffQuantity = 0;
        // protected - разрешаем класса детям, видеть эту переменную

        // конструктор
        public ProductBatch(string name, int totalQuantity, string supplyDate)
        {
            if (totalQuantity < 0)
                this.totalQuantity = 0;
            else
                this.totalQuantity = totalQuantity;

            this.name = name;
            this.totalQuantity = totalQuantity;
            this.supplyDate = supplyDate;
            // метод GetRemaining() при первом вызове сам посчитает: totalQuantity - 0 - 0 = totalQuantity (остаток)
        }

        // методы

        public void Sell(int amount = 1) // продажа товаров
        {
            if (GetRemaining() < amount)
                Console.WriteLine("На складке нету такого количества товаров");
            else
            {
                soldQuantity += amount;
                //ostatoc -= amount;
            }
        }

        public void WriteOff(int amount = 1)
        {
            if (amount > GetRemaining())
            {
                Console.WriteLine("На складке нету такого количества товаров");
            }
            else
            {
                writtenOffQuantity++;
                //ostatoc -= amount; // операция уменьшения переменной на заданное число пишется через составной оператор -=
            }
        }

        public int GetRemaining()
        {
            return totalQuantity - soldQuantity - writtenOffQuantity; // остаток товара
        }

        public virtual void ShowFullReport()
        {
            Console.WriteLine($"Название партии: {name}\nДата поставки: {supplyDate}\nИсходное количество: {totalQuantity}\nПродано: {soldQuantity}\nСписано: {writtenOffQuantity}\nТекущий остаток: {GetRemaining()}");
        }

        //public int GetOsatoc()
        //{
        //    return GetRemaining();
        //}

    }

    /* 
     * перегрузка (Overload) - это когда в классе есть несколько аргументов с одинаковыми именами, но с разными параметрами(Print(int x), Print(string x))
     * 
     * abstract (абстрактный класс или метод) - это класс черновик на основе которого нельзя создать объект (new AbstractClass вызовет ошибку).
     * Он нужен для того шобы, быть базовым родителем для других классов. Если метод помечен как abstact, то дети обязаны его переопределить
     * (в нем могут быть пустые abstact методы без тела, которые дети будут обязаны реализовать
     * 
     * static - это то, что принадлежит всему классу в целом, а не какому то конкретному объекту.
     * Допустим когда мы пишем игру, и нам нужно определить, сколько игроков щас онлайн
     * 
     * virtual(в родителе) - метод шаблон, дети если шо могут его переписать
     * ovveride(у ребенка) - переписывает родительский метод под свои нужды
     * 
     * List<T> - динамический массив, Он сам расширяется, когда в него добавляют элементы через .Add(),
     * и имеет куча полезным методов: .Remove(), .Sort(). В отличии от обычного массива int[], размер которого жестко зашит при создании
     * 
     * <T> (Генерики/Generics)
     * это универсальный тип (Type)
     * 
     * КАК ПОНЯТЬ ШО ИСПОЛЬЗОВАТЬ В ЗАДАЧАХ:
     * 
     * 1. если нужен фиксированный размер (например, шахматная доска 8x8). Используй массив
     * 2. если размер заранее известен, элементы будут добавляться и удаляться (склад, ивентарь, список игроков). Используй List<T>
     * 3. если нужно связать несколько похожих объектов под одну гребенку (Маг, Воин -> Герой). Используй наследование
     */
}
