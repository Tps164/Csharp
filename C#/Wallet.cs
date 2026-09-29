using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal class Wallet
    {
        private string owner;
        private decimal balance;
        private List<string> history;


        public Wallet(string owner, decimal balance)
        {
            this.owner = owner;
            this.balance = balance;

            history = new List<string>(); // создавай пустой список для истории (иначе программа упадет с ошибкой NullReferenceException)
        }

        public void Deposit(decimal amount)
        {
            balance += amount;
            history.Add($"Пополнение: +{amount}");
        }

        public void Withdraw(decimal amount)
        {
            if (balance >= amount)
            {
                balance -= amount;
                history.Add($"Трата: -{amount}");
            } else
                Console.WriteLine("Недостаточно средств!");

        }
        
        public void ShowHistory()
        {
            foreach(string el in history)
            {
                Console.WriteLine(el);
            }
        }

        public void GetBalance()
        {
            Console.WriteLine($"Ваш текущий баланс: {balance}");
        }

    }
}
