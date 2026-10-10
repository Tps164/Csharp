using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal class Gear
    {
        Random random = new Random();

        protected string name;
        protected int rarity;
        protected int durability;



        public Gear(string name, int rarity, int durability) // как сделать проверку о том что нужно выбрать число(от и до)
        {
            this.name = name;

            Console.WriteLine("Выберете редкость (от 1 до 5): ");
            int rarityvvod = Convert.ToInt16(Console.ReadLine());
            if (rarity < 0 || rarity > 5)
            {
                while (rarityvvod < 0 && rarityvvod > 5)
                {
                    Console.WriteLine("Выберете редкость (от 0 до 5): ");
                    rarityvvod = Convert.ToInt16(Console.ReadLine());
                    if (rarityvvod < 0 && rarityvvod > 5)
                        continue;
                }

                this.rarity = rarity;

                Console.WriteLine("Выберете прочность (от 0 до 100): ");
                this.durability = durability;

            }
        }

        public string GetName()
        {
            return name;
        }


        public int GetRarity()
        {
            return rarity;
        }


        public int GetDurability()
        {
            return durability;
        }

        public void ShowGear()
        {
            Console.WriteLine("Имя: " + name + ", Редкость: " + rarity + ", Прочность: " + durability);
        }


        
        //public static void Main()
        //{
        //    List<Gear> = new List<>();
                

        //}

    }

     
}
