using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    //Структуры данных(struct)

    /*
     * Структуры лучше использовать если нужно описать не большие объекты(кружка, чайник, ботинок) 
     * Не большие объекты, у который не очень большой функционал
     * 
     * Такие объекты например как: человек, или машина, Функционал может быть огромен
     * Поэтому в таких соучаях лучше использовать классы
     * 
     * Структуры потребляют меньше памяти, чем классы
     */

    struct Book
    {

        private string title, avtor, intro;

        private short pages;

        public void setValues(string title, string avtor)
        {
            this.title = title;
            this.avtor = avtor;
        }

        public void printValues()
        {
            Console.WriteLine(this.avtor + "написал книгу: " + this.title);
        }
    }
}
