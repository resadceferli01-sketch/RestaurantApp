using Restoran.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restoran.Models
{
    public class Admin : Person
    {
        public decimal Balance { get; private set; } = 0;
        public List<Manager> Managers { get; set; } = new();

        public List<Employee> Employees { get; set; } = new();

        public List<User> Users { get; set; } = new();

        public Admin()
        {
            Role = Role.Admin;
        }

        public void AddManager(Manager m)
        {
            if (Managers.Any(x => x.Username == m.Username))
                throw new Exception("Bu username ilə manager artıq mövcuddur!");
            Managers.Add(m);
            Console.WriteLine($"Manager {m.Username} əlavə olundu!");
        }

        public void RemoveManager(string username)
        {
            var m = Managers.FirstOrDefault(x => x.Username == username);
            if (m == null) Console.WriteLine("Manager tapılmadı!");
            else
            {
                Managers.Remove(m);
                Console.WriteLine($"{username} silindi!");
            }
        }

        public void AddEmployee(Employee e)
        {
            Employees.Add(e);
            Console.WriteLine($"İşçi {e.Name} əlavə olundu!");
        }

        public void ShowManagers()
        {
            Console.WriteLine($"\nManagerlərin sayı: {Managers.Count}");
            foreach (var m in Managers)
                Console.WriteLine($"Username: {m.Username}");
        }

        public void ShowEmployees()
        {
            Console.WriteLine($"\nİşçilərin sayı: {Employees.Count}");
            foreach (var e in Employees)
                Console.WriteLine($"Ad: {e.Name}, Vəzifə: {e.Position}");
        }

        public void ShowBalance()
        {
            Console.WriteLine($"\nAdmin balansı: {Balance} AZN");
        }

        public void AddToBalance(decimal amount)
        {
            Balance += amount;
        }

        public void MinusFromBalance(decimal amount)
        {
            Balance -= amount;
        }


        public List<PaymentRecord> Payments { get; set; } = new List<PaymentRecord>();

        public void ShowPayments()
        {
            Console.WriteLine("\n--- ÖDƏNİŞLƏRİN SİYAHISI ---");

            if (!Payments.Any())
            {
                Console.WriteLine("Hələ ödəniş yoxdur!");
                return;
            }

            foreach (var p in Payments)
                Console.WriteLine(p);
        }
    }
}

