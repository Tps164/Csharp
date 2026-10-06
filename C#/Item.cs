namespace C_
{
    internal class Item
    {
        // почему public?
        public string name;
        public string type;
        public int power;

        public Item(string name, string type, int power)
        {
            this.name = name;
            this.type = type;
            this.power = power;
        }

        //string name;
        //int weigth;

        //public Item(string name, int weigth)
        //{
        //    this.name = name;
        //    this.weigth = weigth;
        //}

        //public void showItem()
        //{
        //    Console.WriteLine($"Предмет: {this.name}, Вес: {this.weigth}");
        //}

        ///*
        //Поле weigth внутри класса Item у тебя объявлено как private (закрытое),
        //это значит, что никакой внешний код(включая твой Main или task9)
        //не имеет права напрямую читать или менять weigth через точку(el.weigth)
        //*/
        //public int GetWeigth() // геттер для веса
        //{
        //    return this.weigth;
        //}
    }
}
