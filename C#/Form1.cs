using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace C_
{
    internal class Form1
    {
        void Button1_Click(object sender, EventArgs e)
        {
            var list = new List<string>
            {
                "Первое",
                "Второе",
                "Третье",
                "Четвертое",
                "Второе",
                "Пятое",
            };

            var listping = new List<string>
            {
                "telegram.com",
                "vk.com"
            };

            //var list2 = new List<string>
            //{
            //    "1",
            //    "2",
            //    "3",
            //    "4",
            //    "5",
            //};

            //Array.Reverse(array); // перевернет массив
            //Array.Sort(array); // сортирует по алфавиту

            // LINQ

            //List<string> newlist = array.Reverse().ToList();

            //list.Reverse(); // перевернет List

            //var newList = list2.Union(list); // объеденит два массива в один

            //var newList = list2.Skip(1).Distinct().Count(); // пропустит первое слово в списке, перечеслении, выкинуть повторы

            //var newList = list2.Count(); // скоко всего элементов в листе

            //// как делали раньше
            //var newList = new List<string>();
            //foreach (string line in list)
            //    if (line.Contains("е")) // проверяет, есть ли в строке "e"
            //        newList.Add(line);

            // как делают щас(меньше кода) LINQ
            //var newList = list.Where(x => !x.Contains("П")); // добавляет в список, если в строке нету символа "П"
            // фильтрация множества, (что мы хоти в этом списке видеть)

            //var newList = list.Select(x => x.Contains("П")); // true / false
            // Select - преоброзование, (с каждым эл-том из этого листа хотим что то сотворить)

            //var newList = list.Select(x => $"{i++} {x}"); // нумерация строк будет

            //var newList = list.OrderByDescending(x => x.Contains("1")).ThenBy(x => x).Skip(1); // сортировка(тот же Sort) // какая то жесть, ниче не понял(как оно работает)?

            //var newList = list.GroupBy(g => g).Where(g => g.Count() > 1).Select(g => g.Key); // .Key - ключевое слово // вообще ниче не понял

            //Console.WriteLine(string.Join("\n", newList)); // Join, склеивает все элементы в массиве/списке по определенному символу в большую строку

            // говно

            //Parallel.ForEach(list, x =>
            //{
            //    //Console.WriteLine(x);
            //    File.Delete(x); // удаляем файлы, если бы у нас был путь
            //}); // че это

            //Parallel.For(0, 3, x => Console.WriteLine(list[x])); // ЧТО ЭТО ЗА ГОВНИЩЕ???


            // не говно, работает быстрее
            list.AsParallel().ForAll(x => File.Delete(x));

            Enumerable.Range(0, 3).AsParallel().ForAll(x => File.Delete(list[x]));

            Ping ping = new Ping();

            ////ping.Send(list[0].RoundtripTime.ToString()); // пингуем и выводим результат(какой пинг) // ЧЕ ЭТО ЗА ДЕРЬМО!! Я НИЧЕ НЕ ПОН ВАЩЕ
            //var newlist = list.Where(x => new Ping().Send(x).RoundtripTime < 30); // не понял
            //Console.WriteLine(string.Join(Environment.NewLine, newlist); // Я ВООБЩЕ НИЧЕГО НЕ ПОНИМАЮ

            //var newlist = list.Select(x => $"{x} {new Ping().Send(x).RoundtripTime}"); // ниче не понял
            //Console.WriteLine(string.Join(Environment.NewLine, newlist); // Я ВООБЩЕ НИЧЕГО НЕ ПОНИМАЮ

            //var newlist = list.Where(x => new Ping().Send(x).RoundtripTime < 30).ToString(); // ниче не понял
            //Console.WriteLine(string.Join(Environment.NewLine, list.Where(x => new Ping().Send(x).RoundtripTime < 30)); // где пинг самый маленький

            //var newlist = list.Aggregate("Люда", (x, y) => y.Length > x.Length ? y : x); // какой то эл-т больше чем x(Люда)? // x.Length - Люда, y.Length - имя следущее после люды(с кем мы сравниваем) 

            // либо true/false
            // первое попавшиеся слово
            //list.First(x => x.Contains("нн").ToString(); // когда в массиве появиться шото с "нн" напиши мне

            // Хоть раз если попадется с "нн"
            //list.Any(x => x.Contains("нн").ToString(); // когда в массиве появиться шото с "нн" напиши мне

            // чтобы все были с "нн"
            //var newlist = list.Where(x => x.Contains("a"); // когда в массиве появиться шото с "нн" напиши мне

            //string.Join(Environment.NewLine, newlist);
        }
    }
}
