using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal class BookMain
    {
        public static void BookMain1()
        {
            Book book = new Book();
            book.setValues("Книжка", "Даун");
            book.printValues();

        }
    }
}
