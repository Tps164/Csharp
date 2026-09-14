using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal class BankAccount
    {
        private string ownerName;
        private decimal balance;
        private string pinCode;

        public BankAccount(string ownerName, decimal balance, string pinCode)
        {
            this.ownerName = ownerName;
            this.pinCode = pinCode;

            if (balance < 0)
            {
                this.balance = 0; // если прислали минус, принудительно ставим 0
            } else
            {
                this.balance = balance; // иначе оставляем как есть
            }
        }

        public void Deposit(decimal amount)
        {
            if(amount < 0)
            {
                Console.WriteLine("Слишком маленькое число!");
            }

            this.balance += amount;
            Console.WriteLine($"Счет пополнен на: {amount} рублей");
        }

        public void Withdraw(decimal amount, string enteredPin)
        {
            if (enteredPin == this.pinCode && this.balance >= amount)
            {
                this.balance -= amount; // (=-): balance = (-amount);
            }
            else
            {
                Console.WriteLine("Недостаточно средств, или неверный пароль!");
            }
        }

        public void ShowBalanse(string enteredPin)
        {
            if(enteredPin == this.pinCode)
            {
                Console.WriteLine($"На балансе: {balance} рублей");
            } else
            {
                Console.WriteLine("Не верный пароль!");
            }
        }
    }
}
