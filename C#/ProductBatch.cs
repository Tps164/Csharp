using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal class ProductBatch
    {
        private string name;
        private int totalQuantity;
        private string supplyDate = "";
        private int soldQuantity = 0;
        private int writtenOffQuantity = 0;

        public ProductBatch(string name, int totalQuantity, string supplyDate)
        {
            if (totalQuantity < 0)
                this.totalQuantity = 0;
            else
                this.totalQuantity = totalQuantity;


        }

    }
}
