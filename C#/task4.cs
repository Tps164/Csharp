using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal class task4
    {
        public static void task4Main()
        {
            Product phone = new Product("Телефон", 50000m, 34);
            phone.ShowInfo();
            phone.SetPrice(-5000);
            phone.ShowInfo();
        }
        
    }

}
