using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task5
{
    public enum Departament
    {
        ERA, SecondDepartament, ThirdDepartament, SixDepartament, PainterDepartament, ControllingOfQuality
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee emp1 = new Employee("Ivan", Departament.ERA, salary:200000, 38);
            Employee emp2 = new Employee("Alexander", Departament.PainterDepartament, salary: 20000, 45);
            Employee emp3 = new Employee("Vasily", Departament.ERA, salary: 300000, 45);
            Employee emp4 = new Employee("Igor", Departament.SecondDepartament, salary: 15000, 20);
            Employee emp5 = new Employee("Elena", Departament.SixDepartament, salary: 59000, 61);
            Employee emp6 = new Employee("Anna", Departament.SixDepartament, salary: 111000, 56);
            Employee emp7 = new Employee("Michail", Departament.PainterDepartament, salary: 70000, 44);
            Employee emp8 = new Employee("Ivan", Departament.ERA, salary: 150000, 21);
            Employee emp9 = new Employee("Alexey", Departament.ThirdDepartament, salary: 5000, 19);
            EmployeeManager man1 = new EmployeeManager();
            man1.AddEmployee(emp1);man1.AddEmployee(emp2);man1.AddEmployee(emp3);man1.AddEmployee(emp4);
            man1.AddEmployee(emp5); man1.AddEmployee(emp6); man1.AddEmployee(emp7); man1.AddEmployee(emp8); man1.AddEmployee(emp9);
            man1.AverageSalary();
            man1.FindWithId(1000000000000000003);
            man1.GetByDepartament(Departament.ERA);
            man1.Print();
            man1.RemoveWithId(1000000000000000003);
            Console.WriteLine("=======================================================");
            man1.Print();
        }
    }

    public class Employee
    {
        private long id = 1000000000000000000;

        public long Id { get { return id; } }
        private string name;
        public string Name { get { return name; } }

        private Departament employeeDepartament;
        public Departament EmployeeDepartament { get { return employeeDepartament; } }
        private double salary;
        public double Salary { get { return salary; } }

        private int age;
        public int Age { get { return age; } }
        private static int employeesCount;



        public Employee(string name, Departament departament, double salary, int age)
        {
            employeesCount++;
            this.id += employeesCount;
            this.name = name;
            this.age=age;
            this.employeeDepartament = departament;
            this.salary = salary;
            
        }
    }

    public class EmployeeManager
    {
        private List<Employee> employeesList = new List<Employee>();

        private Dictionary<long, Employee> employeesIdList = new Dictionary<long, Employee>();

        public void AddEmployee(Employee employee)
        {
            this.employeesList.Add(employee);

            this.employeesIdList.Add(employee.Id, employee);
        }

        public void RemoveWithId(long Id)
        {
            bool isexist = employeesIdList.ContainsKey(Id);
            if (isexist)
            {
                this.employeesIdList.Remove(Id);
                employeesList.Clear();
                foreach (Employee employee in employeesIdList.Values)
                {
                    employeesList.Add(employee);
                }    
            }
        }

        public void FindWithId(long ID)
        {
            bool isexist = employeesIdList.ContainsKey(ID);
            if (isexist)
            {
                Employee findedemp = employeesIdList.First(x => x.Key == ID).Value;
                Console.WriteLine($"Найден сотрудник с ID: {ID}: {findedemp.Name}, {findedemp.Age} лет, цех - {findedemp.EmployeeDepartament}, зарплата - {findedemp.Salary} руб");
            }
        }

        public void GetByDepartament(Departament dep)
        {
            var sorted = employeesList.Where(x => x.EmployeeDepartament == dep).ToList();
            foreach (Employee employee in sorted)
            {
                Console.WriteLine($"Сотрудники цеха: {dep}: {employee.Name}, {employee.Age} лет, зарплата - {employee.Salary} руб, айди - {employee.Id}");
            }
        }

        public void GetBySalary(double salary)
        {
            var sorted = employeesList.Where(x => x.Salary > salary).ToList();
            foreach (Employee employee in sorted)
            {
                Console.WriteLine($"Сотрудники с ЗП выше {salary}: {employee.Name}, {employee.Age} лет, цех - {employee.EmployeeDepartament} руб, айди - {employee.Id}");
            }
        }

        public void AverageSalary()
        {
            if (employeesList.Count>0)
            {
                double total = 0;
                foreach (Employee employee in employeesList)
                {
                    total += employee.Salary;
                }

                double average = total/ employeesList.Count;

                Console.WriteLine("Средняя зарплата всех сотрудников" + average.ToString());
            }
        }

        public void Print()
        {
            foreach (Employee employee in employeesList)
            {
                Console.WriteLine($"Имя сотрудника - {employee.Name}, {employee.Age} лет, цех - {employee.EmployeeDepartament}, зарплата - {employee.Salary} руб, ID - {employee.Id}");
            }
        }
    }
}
