using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal class task8
    {
        public static void task8Main()
        {
            Pet pet1 = new Pet("Барсик");
            Pet pet2 = new Pet("Шарик");

            pet1.ShowStatus();
            pet2.ShowStatus();

            pet1.Figth(pet2);
            
            pet2.Eat();
            
            pet2.Sleep();
            
            pet1.Figth(pet2);
            pet1.Figth(pet2);
            pet1.Figth(pet2);
            pet1.Figth(pet2);
            pet1.Figth(pet2);
            pet1.Figth(pet2);
            pet1.Figth(pet2);
            pet1.Figth(pet2);
            pet1.Figth(pet2);
            pet1.Figth(pet2);

            pet1.ShowStatus();
            pet2.ShowStatus();

        }
    }
}
