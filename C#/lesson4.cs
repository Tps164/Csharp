using System;
using System.Collections.Generic;
using System.Text;

//Условные операторы(if-else)

namespace C_
{
    class lesson4
    {
        public static void lesson4Main()
        {
            int a = 5;
            bool isHasCar = false;

            if (a != 5)
            {
                Console.WriteLine("Number is not 5");
            }
            else if (a < 5)
            {
                Console.WriteLine("Number is < 5");
            }
            else if ((a == 4 || isHasCar) && a>2) // && - и, || - или
            {
                Console.WriteLine("Number is < 4");
                //if(isHasCar) 
                Console.WriteLine("User has car!");
            }
            else
            {
                Console.WriteLine("Number is: " + a);
            }

            string word = "Hello";

            if(word == "Hello")
            {
                Console.WriteLine();
            }

            bool isHappy = true;
            if(isHappy) // isHappy == true // !isHappy (isHappy == false)
            {
                Console.WriteLine("Ты счастлив");
            }

            Console.Write("Enter name: ");
            string role = Console.ReadLine();

            if (role == "Admin")
            {
                Console.Write("Enter user name: ");
                string user_name = Console.ReadLine();
                Console.Write("Enter {0} age: ", user_name);
                short age = Convert.ToInt16(Console.ReadLine());

                if (age <= 0 || age > 99)
                {
                    Console.Write("Enter {0} age: ", user_name);
                    age = Convert.ToInt16(Console.ReadLine());
                }

                if (age <= 0 || age > 99)
                {
                    Console.WriteLine("Error");
                    age = 0;
                }
                else
                    Console.WriteLine("User`s age is " + age);
            }
            else
                Console.WriteLine("You are not admin!");


        }
    }
}
