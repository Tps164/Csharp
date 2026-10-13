using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

// Конструкторы классов. Модификатор static
// модификаторы доступа: private, public, protected
// Указатель «this» в классах

//Аксессоры «get» и «set»

// Виртуальные методы

namespace C_
{
    abstract class Robot : IRun // абстрактный класс (abstact) 
    // данный класс описывает общие характеристики, и также тут могут быть какие то методы
    //которые нужно будет реализовать в классах наследниках, + на основе этого класса нельзя будет создать объект
    
    // этот асбстрактный класс дополнительно еще реализовывает интерфэйс IRun
    // внутри этого абстрактного метода нам необходимо реализовать еще все те вещи
    // которые были внутри самого интерфэйса
    // причем еще нужно будет реализовать сами поля (аксессоры)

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

        // Аксессоры
        /*
         * Если необходимо контролировать установку или получение данных из определенного поля,
         * то наилучшим вариантом, это будет, создание определенных аксессоров,
         * в таком случае вы при установке/получении данных можете прописать доп код,
         * и обрабатывать те данные, которые поступают от пользователя или выполнять какой то
         * доп функционал, перед тем как отдать результат пользователю (все будет прописано в одной конструкции)
         */

        // аксессор для name
        public string Name { get {
            return name;
        }
            private set {} 
        }

        public byte[] Coordinates
        {
            get
            {
                return coordinates;
            }
            private set { }
        }

        public int Weight
        {
            get
            {
                Console.Write("Результат: ");
                return this.weight;
            }
            set
            {
                if (value < 1)
                    this.weight = 1;
                else if (value > 5000)
                    this.weight = 5000;
                else
                    this.weight = value; // value - устанавливаем значение которое вводит пользователь
            }
        }

        public int Width
        {
            private get; set; // геттер закрыт для общего использования
        }
        public float speed { get; set; }

        // Конструкторы классов. Модификатор static

        // конструкторы
        public Robot(string name, int weight, byte[] coordinates)
        {
            Console.WriteLine("Object has been created");
            this.setValues(name, weight, coordinates); // this.setValues - (обращаемся к методу который принадлежит конкретно к этому классу)
            count++;
        }

        public Robot() {
            count++;
        }
        // конструкторы срабатывают при создании объекта
        // в конструктор мы можем передавать определенные параметры, или можем вообще ничего не передавать
        // внутри класса можно создавать сколько угодно конструкторов
        // чтобы они отличались по функционалу, нужно указывать что каждый новый наш конструктор должен давать новое количество параметров,

        public Robot(string name)
        {
            Console.WriteLine("Object has been created");
            this.name = name;
            count++;
        }

        // static

        // когда мы создаем статическое поле, это означает то что,
        // мы имеем к нему доступ, сразу же через название класса

        // не нужно предварительно создавать объект, мы можем прописать название класса,
        // и через точку обратиться к этому полю

        // статическая переменная
        //public static int count;

        // protected - доступна в классе где была создана, а также в классах наследниках

        protected string surname;

        public void setValues(string name, int weight, byte[] coordinates)
        {   // this
            this.name = name; // обращаемся именно к полям, которые принадлежат к этому классу, и внутрь этих полей мы устанавливаем параметры
            this.weight = weight;
            this.coordinates = coordinates;
        }

        // перегрузка метода setValues()
        public void setValues(string name)
        {
            this.name = name;
        }

        public void setValues(string name, int weight)
        {
            this.name = name;
            this.weight = weight;
        }

        // Виртуальные методы 
        // после модификатора доступа пишем virtual
        // можем переписывать функционал метода в классе наследника

        public abstract void PrintValues(); // асбтрактный метод - не реализовываем в классе родителе
        // но он должен бытьл реализован в классах наследниках

        // внутри классов мы можем создавать поля, так и различные методы,
        // (обычно поля прописывают с модификатором доступа private, ну а взаимодействие с ними осуществляется через методы)

        // к статическому методу или классу, нельзя присвоить this (потому что static принадлежат к классу в целом, а не объектам)  
        public static void Print() // статический метод
        {
            Console.WriteLine("Count is: " + count); 
        } // также переменная static созданная в классе, не создается заново по ходу выполения программы,

        public void RobotRun()
        {
            Console.WriteLine("Robot is now running"); // реализация метода из интерфэйса
        }

        // и ее значения не стирается до завершения программы

        // static говорит о том что, метод/поле принадлежит к классу в целом,
        // мы можем к всему этому обратиться через название самого класса
    }
}
