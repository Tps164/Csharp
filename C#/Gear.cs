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



        public Gear(string name, int rarity, int durability) // как сделать пользователю подсказку о то что нужно выбрать число(от и до)
        {
            this.name = name;

            Console.WriteLine("Выберете редкость: ");
            int rarityvvod = Convert.ToInt16(Console.ReadLine());
            if (rarity < 0 && rarity > 5)
            {
                while (rarityvvod < 0 && rarityvvod > 5)
                {
                    Console.WriteLine("Выберете редкость: ");
                    rarityvvod = Convert.ToInt16(Console.ReadLine());
                    if (rarityvvod < 0 && rarityvvod > 5)
                        continue;
                }

                this.rarity = rarity;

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
