using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            EmployeeManager man = new EmployeeManager();
            Logger log = new Logger();
            Employee emp1 = new Employee("a", 300000);
            Employee emp2 = new Employee("b", 200000);
            Employee emp3 = new Employee("c", 100000);
            man.added += Logger.EmployeeAdded;
            man.Add(emp1);
            man.Add(emp2);

        }
    }

    public class Employee
    {
        public int salary; public string name; public Employee(string name, int salary)
        { this.name = name; this.salary = salary;}  
    }

    public class EmployeeManager
    {
        public event EmployeeRemoved removed;
        public event EmployeeAdded added;
        private List<Employee> currentList = new List<Employee>();
        public void Add(Employee emp)
        {
            if (emp!=null)
            {
                
                currentList.Add(emp);
                added?.Invoke(emp);
            }
        }

        public void Remove(Employee emp)
        {
            if (currentList.Count()>0 && currentList.Contains(emp))
            {
                currentList.Remove(emp);
            }
        }

        public void Print()
        {
            foreach (Employee emp in currentList)
            {
                Console.WriteLine(emp.name);
            }
        }

        

    }

    public delegate void EmployeeRemoved(Employee emp);
    public delegate void EmployeeAdded(Employee emp);

    public class Logger
    {
        

        public static void EmployeeAdded(Employee emp)
        {
            
            Console.WriteLine("Сотрудник успешно добавлен");
        }

        public static void EmployeeRemoved(Employee emp)
        {
            
            Console.WriteLine("Сотрудник успешно удалён");

        }
    }

    public class SalaryMonitor
    {
        public static void SalaryWarning(Employee emp)
        {
            if (emp.salary > 200000)
            {
                Console.WriteLine($"Зп сотрудника {emp.name} выше 200000");
            }
        }
    }
}
