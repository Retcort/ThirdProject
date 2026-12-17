using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace Task2
{
    public delegate void OnNotify(decimal summ);
    internal class Program
    {
        public event OnNotify OnNotify;
        static void Main(string[] args)
        {
            BankAccount acc1 = new BankAccount(new User("Вася", null), 10012, 100);
            BankAccount acc2 = new BankAccount(new User("Тася", null));
            BankAccount acc3 = new BankAccount(new User("Ася", null), balance:1);
            BankAccount acc4 = new BankAccount(new User("Ваня", null), accountnum: 1001);
            BankAccount acc5 = new BankAccount(new User("Аня", null));
            acc1.Deposit(50000);
            acc1.Transfer(acc2, 4000);
            acc1.Print();
            acc2.Print();
            acc5.Print();


            
        }
    }

    public class BankAccount 
    {
        public static int UsersCount;
        private User user;
        public User CurrentUser
        {
            get => user;
            set => user = value;
        }

        private long accountNumber;
        public long AccountNumber
        {
            get => accountNumber;
            
        }
        private decimal balance;
        public decimal Balance
        {
            get => balance;
            
        }
        public BankAccount(User user, long accountnum = 10000000000000, decimal balance = 0)
        {
            this.user = user;
            this.balance = balance;
            if (accountnum == 10000000000000)
            {
                this.accountNumber = accountnum + UsersCount;
            }

            else { this.accountNumber = accountnum; }

            AccountsList.Add(this);
            UsersCount++;
        }
        
        public void Deposit(decimal summ)
        {
            if (summ<1)
            {
                Console.WriteLine("Введена недопустимая сумма");
            }

            else if (summ>10000000)
            {
                Console.WriteLine("Подозрительно! Слишком большая сумма пополнения");
            }
            else { this.balance += summ; }
        }

        public void Withdraw(decimal summ)
        {
            if (summ < 1)
            {
                Console.WriteLine("Введена недопустимая сумма");
            }

            else if (summ > 10000000)
            {
                Console.WriteLine("Подозрительно! Слишком большая сумма снятия");
            }

            else if (summ>this.balance)
            {
                Console.WriteLine("Недостаточно средств");
            }
            else { this.balance -= summ; }
        }

        public void Transfer(BankAccount recipient, decimal amount)
        {
            if (this.balance<amount)
            {
                Console.WriteLine("Недостаточно средств");
            }

            else if (amount<1)
            {
                Console.WriteLine("Недопустимое значение перевода");
            }

            else if (amount>10000000)
            {
                Console.WriteLine("Подозрительно! Слишком большая сумма");
            }
            else 
            {
                long findingAccount = recipient.accountNumber;

                var a = AccountsList.accs.FirstOrDefault(x => x.accountNumber == findingAccount);

                if (a != null)
                {
                    this.balance -= amount;
                    recipient.balance += amount;
                }

                else
                {
                    Console.WriteLine("Такого пользователя не существует");
                }
            }
        }

        public void Print()
        {
            Console.WriteLine($"Информация об аккаунте: 1) Владелец - {this.CurrentUser.name}, 2) Балланс - {this.balance}, 3) номер счёта -  {this.accountNumber}");
        }


    }

    public class User
    {
        public string name;
        public int? age;

        public User(string name, int? age)
        {
            this.name = name;
            this.age = age??18;
        }
    }

    public class AccountsList
    {
        public static List<BankAccount> accs = new List<BankAccount>();
        
        public static void Add(BankAccount acc)
        {
            if (acc !=null)
            {
                accs.Add(acc);
            }
            else
            {
                Console.WriteLine("Попытка добавить несуществующего пользователя");
            }
        }
    }
    
}
