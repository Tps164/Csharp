using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;

namespace C_
{
    internal class Dungeon
    {
        Random random = new Random();

        char[,] map = new char[10, 10]; // игровая карта

        // в C# нету foreach?
        for(int i = 0; i < 10; i++) {
            map[i] = 'x';
        }

        object arr[5] = { };


        arr[0] = Player P = new Player();
        arr[1] = Goblin G = new Goblin();
        arr[2] = Orc O = new Orc();

        arr[3] = Item I = new Item();
        arr[4] = int E; // exit (return;)


        
        //for(int i = 0; i < 5; i++) {
        for(int j = 0; i < 5; j++) {    
            protected int x = random.Next(0, 11);
            protected int y = random.Next(0, 11);

            map[this.x, this.y] = null; // освобождаем
            map[this.x, this.y] = arr[j]; // задаем
    
        }
        //}

    //public void EnterI()
    //{
    //    char vvod = Console.ReadLine();
    //    if(vvod == 'I') { 

    //    } 
    //}

    map[,]
    }
}
