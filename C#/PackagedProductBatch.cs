using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal class PackagedProductBatch : ProductBatch
    {
        private int itemsPerPackage; // колво в одной упаковке
        private int writePackegedPB;
        private int ostatocPackeged;

        public PackagedProductBatch(string name, int totalQuantity, string supplyDate, int itemsPerPackege) : base(name, totalQuantity, supplyDate) // в base нельзя указывать типы данных перед переменными
        {
            this.itemsPerPackage = itemsPerPackage;
        }

        public void SellPackages(int packegeCount)
        {
            if (GetRemaining() < 1) // ostatoc < 1 // хз как сделать(надо шобы оно было доступным(и было одним для всех методов, по идеи)
                Console.WriteLine("Товаров слишком мало");
            else
                writePackegedPB += (itemsPerPackage * packegeCount);  
        }

        public override void ShowFullReport()
        {
            ostatocPackeged = GetRemaining() / itemsPerPackage;
            Console.WriteLine($"Осталось в упаковках: {writePackegedPB}, {ostatocPackeged}");
        }

    }
}
