using System;
using System.Collections.Generic;
using System.Text;

//Создания классов. Введения в C# ООП

//namespace C_
//{
//    class lesson12
//    {
//        public static void Lesson12Main()
//        {
//            // ООП

//            /*
//             * Задача: описать робота за счет ООП
//             * 
//             * Класс: чертеж робота. Его начинка(характеристики)
//             * 
//             * Объект(сам робот со значениями данными)
//             * 
//             * Наследование(добавление полезных опций к чертежу робота
//             * 
//             * Полиморфизм общий функционал, что можно переписать для определения модели робота
//             * 
//             * Инкапсуляция: броня или же защита внутренних данных самого класса(private/public)
//             * 
//             * Поле==переменная
//             * в классах - поле
//             * вне классов - переменные
//             * 
//             */
//        }
//    }

    // Создание классов и объектов

    namespace C_
    {
        internal class lesson12
        {
            public static void lesson12Main()
            {
            //// ООП

            //// конструкторы
            //Robot bot = new Robot("bot", 800, new byte[] { 0, 0, 0 }); // объект на основе класса Robot
            //bot.PrintValues();
            ////bot.name = "bot";
            ////bot.weight = 800;
            ////bot.coordinates = new byte[] {0,0,0};

            ////Console.WriteLine(bot.name + " weigth: " + bot.weight);

            //Killer killer = new Killer("Killer", 1000, new byte[] { 0, 0, 10 }, 100); // вся установка происходит в класс наследника
            ////killer.PrintValues();
            //killer.Lazer();

            ////killer.weight = 1000;
            ////killer.coordinates = new byte[] { 0, 0, 10 };
            ////killer.name = "Killer";

            ////bot.surname = "sds"; // модификатор доступа protected

            //Robot bot1 = new Robot("Bot");
            //bot1.Weigth = -100;
            //Console.WriteLine(bot1.Weigth);

            //bot1.Width = -100;
            ////Console.WriteLine(bot1.Width); не могу получать, из за того что геттер приватный (могу запрещать получать или устанавливать)

            //// static
            ////Robot.count = 5;
            ////Math.PI;

            //Robot.Print(); // статический метод


            //hghОператоры is и as. Массив указателей

            List <Killer> robots = new List<Killer>(); // лист

            //robots.Add(new Killer("Alex", 400, new byte[] { 0, 0, 10 }, 100)); // элементы
            //robots.Add(new Killer("Bob", 800, new byte[] { 0, 110, 10 }, 100));
            //robots.Add(new Killer("John", 80, new byte[] { 10, 0, 10 }, 100));
            //robots.Add(new Killer("Josh", 600, new byte[] { 0, 50, 10 }, 100));

            Robot newRobot = null;

            // имеем список где каждый элемент объект класса Robot
            // массив указателей (массив где каждый элемент это определенный объект на основе какого либо класса)
            foreach (Killer obj in robots)
            {
                if(obj.Name == "John")
                {
                    newRobot = obj as Robot; // был объект на основе класса Killer, а мы его приводим к классу Robot
                }

                int num = 9;
                Console.WriteLine(obj is Robot); // так как Killer, класс наследник Robot, будет выведено True
                Console.WriteLine(num is float); // false
            }

            // as
            // имеем доступ к доступ к обработке определенного объекта, как объект некого другого класса
            // позволяет преобразовать один объект с одним определенным типом данных, классом, к другому объекту(у которого будет другой класс) 

            //is
            // проверяет, принадлежит ли объект к определенному типу данных
            // какой тип данных у определенного объекта ну или же у определенной переменной
            // возвращает True/False
        }
    }
    }
