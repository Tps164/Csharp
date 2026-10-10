using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal class GearMain
    {
        public static void GearMain1()
        {
            List<Gear> list = new List<Gear>();

            foreach (Gear g in list)
            {

                Console.WriteLine("Введите имя: ");
                string name = Console.ReadLine(); // есть сокращение для readline? (типо cw)
                Console.WriteLine("Введите редкость: ");
                int rarity = Convert.ToInt32(Console.ReadLine()); // чем отличается toint16 и 32, че использовать? с разными типами
                Console.WriteLine("Введите прочность: ");
                int durability = Convert.ToInt32(Console.ReadLine());

                list.Add(new Gear(name, rarity, durability));
            }

            foreach (Gear g in list)
            {
                if (g.GetDurability() <= 10)
                {
                    list.Remove(g); // что делает Remove, RemoveAt. Назови мне топ 100 методов, для работы, которые мне понадобяться
                }

            }

            for (int i = 0; i < list.Count; i++)
            {
                int temp = list[0].GetRarity();

                if (temp < list[i + 1].GetRarity())
                    temp = list[i + 1].GetRarity();

                if(list.Count == 0)
                {
                    Console.WriteLine("Ивентарь пуст");
                }
            }

            foreach (Gear g in list)
            {
                int countdurability = 0;

                countdurability += g.GetDurability();
            }
        }
    }
}