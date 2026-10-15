using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal class Player1
    {
        public string Name { get; set; }
        public int Level { get; set; }
        public int Score { get; set; }
        public string Guild { get; set; }

        public Player1(string name, int level, int score, string guild) {
            this.Name = name;
            this.Level = level;
            this.Score = score;
            this.Guild = guild;
        }

        public void ShowInfo()
        {
            Console.WriteLine(this.Name, this.Level, this.Score, this.Guild);
        }
    }
}
