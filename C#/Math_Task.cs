using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{


    internal class Math_Task
    {
        public double CalculateF(double x)
        {
            return Math.Sin(x - 5) + Math.Sqrt(x);

        }

        public double Big(double num1, double num2)
        {
            if (num1 > num2)
            {
                return num1;
            }

            return num2;
        }

        public static void Math_TaskMain()
        {
            Console.WriteLine("Введите число 1");
            double num1 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Введите число 2");
            double num2 = Convert.ToDouble(Console.ReadLine());
            //double BigNum = Big(num1, num2);

            Math_Task task = new Math_Task();

            double maxNum = task.Big(num1, num2);
            double result = task.CalculateF(maxNum);

            Console.WriteLine("Результат: " + result);
            
            //CalculateF(Big(num1, num2);
        }


        
        
    }
}
