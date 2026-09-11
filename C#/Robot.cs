using System;
using System.Collections.Generic;
using System.Text;

// Конструкторы классов. Модификатор static
// модификаторы доступа: private, public, protected

namespace C_
{
    internal class Robot
    {
        // модификаторы доступа: private, public, protected

        // pablic - переменная доступна везде
        // private - 
        // protected - внутри класса и в классах наследников
        // private - доступен только внутри этого класса

        // static
        private static int count;

        private string name;
        private int weight;
        private byte[] coordinates;

        // Конструкторы классов. Модификатор static
        
        // конструкторы
        public Robot(string _name, int _weight, byte[] _coordinates)
        {
            Console.WriteLine("Object has been created");
            setValues(_name, _weight, _coordinates);
            count++;
        }

        public Robot() {
            count++;
        }
        // конструкторы срабатывают при создании объекта
        // в конструктор мы можем передавать определенные параметры, или можем вообще ничего не передавать
        // внутри класса можно создавать сколько угодно конструкторов
        // чтобы они отличались по функционалу, нужно указывать что каждый новый наш конструктор должен давать новое количество параметров,

        public Robot(string _name)
        {
            Console.WriteLine("Object has been created");
            name = _name;
            count++;
        }

        // static

        // когда мы создаем статическое поле, это означает то что,
        // мы имеем к нему доступ, сразу же через название класса

        // не нужно предварительно создавать объект, мы можем прописать название класса,
        // и через точку обратиться к этому полю

        // статическая переменная
        //public static int count;

        public void setValues(string _name, int _weight, byte[] _coordinates)
        {
            name = _name;
            weight = _weight;
            coordinates = _coordinates;
        }

        public void PrintValues()
        {
            Console.WriteLine(name + "weight: " + weight + "Coordinates:");
            foreach(byte el in coordinates)
            {
                Console.WriteLine(el);
            }
        }

        // внутри классов мы можем создавать поля, так и различные методы,
        // (обычно поля прописывают с модификатором доступа private, ну а взаимодействие с ними осуществляется через методы)

        public static void Print() // статический метод
        {
            Console.WriteLine("Count is: " + count);
        } // также переменная static созданная в классе, не создается заново по ходу выполения программы,
          // и ее значения не стирается до завершения программы

        // static говорит о том что, метод/поле принадлежит к классу в целом,
        // мы можем к всему этому обратиться через название самого класса
    }
}
