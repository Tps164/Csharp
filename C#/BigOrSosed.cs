using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal class BigOrSosed
    {
        public static void BigSosedMain()
        {
            List<int> list1 = new List<int>();
            List<int> list2 = new List<int>();  

            int count = 0;

            for (int i = 0; i < list1.Count; i++)
                list1[i] = int.Parse(Console.ReadLine());

                for (int i = 0; i < list1.Count; i++)
            {
                if (list1[i] > list1[i - 1] && list1[i] > list1[i + 1])
                    count++;
            }

            foreach (int el in list2)
            {
                Console.WriteLine(count);
            }

        }
    }
}
