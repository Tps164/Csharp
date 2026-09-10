using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;

//Обработчик исключений. Оператор try-catch

namespace C_
{
    internal class lesson11
    {
        public static void lesson11Main()
        {

            //try
            //{
            //    // что конкретно мы пытаемся сделать
            //    int num = Convert.ToInt32(Console.ReadLine());
            //    Console.WriteLine(num);
            //} catch(FormatException) { // вводим ошибку 
            //    Console.WriteLine("Вы ввели не тот формат!");
            //}

            try
            {
                int a, b, res;
                Console.WriteLine("Введите первое число: ");
                a = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Введите второе число: ");
                b = Convert.ToInt32(Console.ReadLine());
                res = a / b;
                Console.WriteLine("Результат: " + res);
            }
            catch (DivideByZeroException) // очередность ошибок не важна
            {
                Console.WriteLine("Деление на ноль!");
            }
            catch (FormatException)
            {
                Console.WriteLine("Вы ввели не тот формат!");
            } finally // код который сработает в любом случае
            {

            }
        }
    }
}
