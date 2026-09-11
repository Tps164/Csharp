using System;
using System.Collections.Generic;
using System.Text;

// Создание классов и объектов

namespace C_
{
    internal class lesson12
    {
        public static void lesson12Main()
        {
            // ООП

            // конструкторы
            Robot bot = new Robot("bot", 800, new byte[] { 0, 0, 0 }); // объект на основе класса Robot
            bot.PrintValues();
            //bot.name = "bot";
            //bot.weight = 800;
            //bot.coordinates = new byte[] {0,0,0};

            //Console.WriteLine(bot.name + " weigth: " + bot.weight);

            Robot killer = new Robot();
            killer.setValues("Killer", 1000, new byte[] { 0, 0, 10 });
            killer.PrintValues();
            //killer.weight = 1000;
            //killer.coordinates = new byte[] { 0, 0, 10 };
            //killer.name = "Killer";

            Robot killer = new Robot("Bot");

            // static
            //Robot.count = 5;
            //Math.PI;

            Robot.Print(); // статический метод
        }
    }
}
