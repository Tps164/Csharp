using System;
using System.Collections.Generic;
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
                "Пятое",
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

            var newList = list.OrderByDescending(x => x.Contains("1")).ThenBy(x => x).Skip() // сортировка(тот же Sort)


            Console.WriteLine(string.Join("\n", newList)); // Join, склеивает все элементы в массиве/списке по определенному символу в большую строку

        }
    }
}
