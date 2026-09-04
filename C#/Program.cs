// наверху пишуться все библиотеки

using System; // подключили библиотеку System

// хранилище имен
namespace project
{

    // класс
    class Program
    {

        // функция Main
        static void Main()
        {
            Console.WriteLine("Hello 1");
            Console.WriteLine("Hello 2");
            Console.WriteLine("Hello 3");
            /* обращаемся к классу Console
            через '.' обращаемся к методу WriteLine  
            засчет этого метода мы можем указать текст,
            который мы будем выводить в терминал
            переводит на новую строку
            */

            Console.Write("Hello 4"); // выводит без перевода на нью строку
            Console.ReadKey();
            /* с помощью ReadKey мы ждем пока пользователь
            введет что то в терминал

            а вообще нужна для того чтобы предотвращать
            баг с закрытием терминала в VS
            */
        
        }


    }

}

