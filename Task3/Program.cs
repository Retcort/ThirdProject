using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Task3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car car = new Car("Mersedes");
            car.Accelerate();
            car.PrintInfo();
            Motorcycle moto = new Motorcycle("Mithubishi");
            moto.Accelerate();
            moto.Accelerate();
            moto.PrintInfo();

            List<Vehicle> vehicles = new List<Vehicle>();
            vehicles.Add(moto);
            vehicles.Add(car);
            foreach (Vehicle vehicle in vehicles)
            {
                Console.WriteLine("=========");
                vehicle.PrintInfo();
                Console.WriteLine("=========");
                vehicle.Accelerate();
                vehicle.PrintInfo();
            }

        }
    }

    public abstract class Vehicle
    {
        protected string mark;
        protected int currentSpeed;

        public Vehicle(string mark)
        {
            this.currentSpeed = 0;
            this.mark = mark;
        }
        public abstract void Accelerate();

        public void PrintInfo()
        {
            Console.WriteLine($"Марка ТС: {this.mark}, текущая скорость: {this.currentSpeed} км/ч, тип ТС {this.GetType().ToString()}");
        }
    }

    public class Car:Vehicle
    {
        
        public Car(string mark):base(mark)
        {
            
        }

        public override void Accelerate()
        {
            this.currentSpeed += 1;
        }

        

    }

    public class Motorcycle : Vehicle
    {

        public Motorcycle(string mark):base(mark)
        {
            
        }

        public override void Accelerate()
        {
            this.currentSpeed += 5;
        }

        

    }
}
