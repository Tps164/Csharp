using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal class WalletMain
    {
        public static void walletMain()
        {
            Wallet myWallet = new Wallet("Maksim", 500);

            myWallet.Deposit(300);
            myWallet.Deposit(1100);
            myWallet.Deposit(10);

            myWallet.Withdraw(10000);
            
            myWallet.Withdraw(100);
            myWallet.Withdraw(1000);

            myWallet.GetBalance();
            myWallet.ShowHistory();
        }
    }
}
