using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal class task7
    {
        public static void task7Main()
        {
            BankAccount account1 = new BankAccount("Клоун", 500, "Клоун1488");

            account1.ShowBalanse("Клоун1488");
            account1.ShowBalanse("Сигма228");
            account1.Withdraw(1488, "Клоун1488");
            account1.Withdraw(450, "Клоун1488");
            account1.ShowBalanse("Клоун1488");

            account1.Deposit(1000);
            account1.ShowBalanse("Клоун1488");
        }
    }
}
