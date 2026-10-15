using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal class PlayerMain1
    {
        public static void PlayerMain()
        {
            List<Player1> players = new List<Player1>();

            players.Add(new Player1("Вася", 10, 101, "Red"));
            players.Add(new Player1("Катя", 19, 111, "Red"));
            players.Add(new Player1("Петя", 33, 1321, "Blue"));
            players.Add(new Player1("Федор", 2, 1100, "Blue"));

            var highLevelPlayers = players.Where(x => x.Level >= 10);
            Console.WriteLine("Игроки с уровнем >= 10: ");
            foreach(var p in highLevelPlayers)
                p.ShowInfo();
            
            var redTeam = players.Where(x => x.Guild == "Red").OrderByDescending(x => x.Score);
            Console.WriteLine("Красная гильдия: ");
            foreach (var p in redTeam)
                p.ShowInfo();

            var richPlayers = players.Where(x => x.Score > 1000);
            Console.WriteLine("Игроки с очками > 1000: ");
            foreach (var p in richPlayers)
                p.ShowInfo();

            double avgLevel = players.Average(x => x.Level);
            Console.WriteLine($"Средний уровень на сервере: {avgLevel}");

            /*
             * 1. Фильтрация и Поиск
             * .Where(x => условие) - оставляет только те эл-ты, которые подошли под условие(true)
             * .First(x => условие) - возвращает первый попавшийся эл-т (если его нет - падает с ошибкой)
             * .FirstOrDefault(x => условие) - возвращает первый эл-т или null, если ничего не нашлось(спасает от крашей)
             * .SingleOrDafault(...) - проверяет, что эл-т ровно один(если больше одного или ноль - null)
             * 
             * 2. Преобразование(Проекция)
             * .Select(x => новое_значение) - превращает каждый эл-т коллекции во что-то другое(например, из списка игроков делает списко их имен List<string>)
             * .Distinct() - удаляет все дубликаты (оставляет только уникальные эл-ты)
             * 
             * 3. Сортировка
             * .OrderBy(x => x.Field) - сортировка по возрастанию
             * .OrderByDescending(x => x.Field) - сортировка по убыванию
             * .ThenBy(...) / .ThenByDescending(...) - дополнительная сортировка, если предыдущие поля совпали(например, "сортировать по гильдии, а внутри гильдии - по очкам")
             * 
             * 4. Проверка условий (возвращают bool)
             * .Any(x => условие) - проверяет, если ли хотя бы один эл-т под это условие
             * .All(x => условие) - проверяет, удовлетворит ли этому условию абсолютно все эл-ты
             * 
             * 5. Ограничение и пропуск(Пагинация)
             * .Take(n) - взять первые n эл-тов (например, топ-10 игроков: .Take(10)
             * .Skip(n) - пропустить первые n эл-тов (например, пропустить первую страницу)
             * 
             * 6. Агрегатные функции(Математика)
             * .Count() - кол-во эл-тов (можно с условием: .Count(x => x > 5)
             * .Sum(x => x.Field) - сумма числовых значений
             * .Average(x => x.Field) - среднее арифметическое
             * .Max(x => x.Field) / Min(x => x.Field) - макс/мин значение
             * 
             * 7. Превращение обратно в коллекции
             * .ToList() - превратить результат LINQ в List<T>
             * .ToArray() - превратить результат в массив T
             */

        }
    }
}
