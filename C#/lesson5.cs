using System;
using System.Collections.Generic;
using System.Text;

//Оператор «Switch-case»

namespace C_
{
    class lesson5
    {
        public static void lesson5Main()
        {
            short user_input = Convert.ToInt16(Console.ReadLine());

            // switch-case используется когда нужно проверить одну переменную на множество значений
            // можем проверить только на равенство

            switch (user_input)
            {
                case 5:
                    Console.WriteLine("Number is 5");
                    break; // завершение switch
                case 15:
                    Console.WriteLine("Number is 15");
                    break; // завершение switch
                case 20:
                    Console.WriteLine("Number is 20");
                    break; // завершение switch
                case 250:
                    Console.WriteLine("Number is 5");
                    break; // завершение switch
                default: // если ничего не сработало
                    Console.WriteLine("Number is unrecognized!");
                    break;
            }
        }
    }
}
