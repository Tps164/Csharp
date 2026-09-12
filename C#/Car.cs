using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal class Car
    {
        private string brand;
        private int speed;
        private int mileage;

        public Car(string brand, int speed, int mileage) {
            this.brand = brand;
            
            if(speed >= 0) {
                this.speed = speed;
            } else
            {
                this.speed = speed;
            }

            if(this.mileage >= 0) {
                this.mileage = mileage;
            } else
            {
                this.speed = 0;
            }
        }

        //public Drive(int distense)
    }
}   