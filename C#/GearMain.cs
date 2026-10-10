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

            for(int i = 0; i < 6; i++)
            {

                Console.WriteLine("Введите имя: ");
                string name = Console.ReadLine(); // есть сокращение для readline? (типо cw)
                Console.WriteLine("Введите редкость: ");
                int rarity = Convert.ToInt32(Console.ReadLine()); // toint16 - short, toint32 - int, toint64 - long
                Console.WriteLine("Введите прочность: ");
                int durability = Convert.ToInt32(Console.ReadLine());

                list.Add(new Gear(name, rarity, durability));
            }

            for(int i = list.Count - 1; i >= 0; i--) // никогда нельзя удалять эл-ты во время работы цикла
            // идем от конца в начало
            {
                if (list[i].GetDurability() <= 10)
                {
                    list.RemoveAt(i); // Remove - удаляет конкретный объект(если знаем ссылку на него), удаляем эл-т по порядковому номеру(в цикле исп его)
                }

            }


            if (list.Count == 0)
            {
                Console.WriteLine("Лист пуст");
            }
            else
            {

                int maxRerity = list[0].GetRarity();


                foreach (Gear g in list)
                {
                    if (maxRerity < g.GetRarity())
                        maxRerity = g.GetRarity();
                }

                Console.WriteLine($"Самая высокая редкость: {maxRerity}");

            }

            int countdurability = 0;
            
            foreach (Gear g in list)
            {
                countdurability += g.GetDurability();
            }
        }
    }
}