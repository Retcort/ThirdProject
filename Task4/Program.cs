using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Task4
{
    public interface IWorkable
    {
        void Work();
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Manager man1 = new Manager("Vasya", 30000);
            man1.ShowInfo();
            man1.CalculateBonus();
            Console.WriteLine();

            Developer dev1 = new Developer("Igor", 500000);
            dev1.ShowInfo();
            dev1.CalculateBonus();
            Console.WriteLine();

            List<Employee> emps = new List<Employee>();
            emps.Add(man1);
            emps.Add(dev1);
            foreach (Employee emp in emps)
            {
                emp.ShowInfo();
                emp.CalculateBonus();
                if (emp is Manager)
                {
                    Manager man3 = emp as Manager;
                    man3.Work();
                }
                else if (emp is Developer)
                {
                    Developer dev3 = emp as Developer;
                    dev3.Work();
                }

                Console.WriteLine();
            }
            List<int> asd = new List<int>();
            asd.Single();
            asd.Select
        }
    }

    public enum Worker
    {
        Manager = 1,
        Developer = 2,
    }

    public abstract class Employee
    {
        protected Worker typeofworker;

        protected string name;

        protected double salary;

        public Employee(string name, double salary)
        {
            if (salary < 1)
            {
                throw new ArgumentException("Ты долбаёб?");
            }
            else
            {
                this.name = name;
                this.salary = salary;
            }
           
        }

        public abstract void CalculateBonus();

        public virtual void ShowInfo()
        {
            Console.WriteLine($"Имя сотрудника - {this.name}, зарплата сотрудника - {this.salary}");
        }


    }

    public class Manager: Employee, IWorkable
    {
        private readonly int GroupSize = 22;
        public Manager(string name, double salary):base(name, salary)
        {
            this.typeofworker = Worker.Manager;
        }

        public override void CalculateBonus()
        {
            Console.WriteLine($"Надбавка к зарплате составляет 5%, в рублях: {(double)(this.salary*5/100)}");
        }

        public void Work()
        {
            Console.Write("Я менеджер");
        }

        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"Должность - {this.typeofworker}, Количество подчинённых - {this.GroupSize}");
        }
    }

    public class Developer : Employee, IWorkable
    {
        private readonly string Language = "c#";
        public Developer(string name, double salary) : base(name, salary)
        {
            this.typeofworker = Worker.Developer;
        }

        public override void CalculateBonus()
        {
            Console.WriteLine($"Надбавка к зарплате составляет 10%, в рублях: {(double)(this.salary * 10 / 100)}");
        }

        public void Work()
        {
            Console.Write("Я разработчик");
        }

        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"Должность - {this.typeofworker}, язык програмирования - {this.Language}");
        }
    }

}
