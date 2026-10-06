//using System.Timers;

//namespace C_
//{
//    internal class task9
//    {
//        public static void task9Main()
//        {
//            Item[] quickSlots = new Item[3];

//            quickSlots[0] = new Item("Зелье", 134);
//            quickSlots[1] = new Item("Мана", 37);
//            quickSlots[2] = new Item("Факел", 534);

//            foreach (Item el in quickSlots)
//            {
//                el.showItem(); // как работает переменная el?
//            }

//            List<Item> backpack = new List<Item>();
//            backpack.Add(new Item("Меч", 2131));
//            backpack.Add(new Item("Щит", 8131));
//            backpack.Add(new Item("Кольчуга", 32131));
//            backpack.Add(new Item("Лук", 331));
//            backpack.Add(new Item("Стрелы", 131));

//            backpack.RemoveAt(2);
//            //backpack.Remove(); // как работает метод Remove? 

//            Console.WriteLine("\n");

//            int totalWeigth = 0;
//            foreach (Item el in backpack) // на каждом шаге, берет следущий элемент
//            {
//                totalWeigth += el.GetWeigth(); // использовали метод Getter для веса 
//            }


//            foreach (Item i in backpack)
//            {
//                i.showItem();
//            }

//            Console.WriteLine($"Общий вес рюкзака: {totalWeigth}");
//        }
//    }
//}