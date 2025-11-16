using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restoran.Models
{
    public class Manager : Person
    {
        public List<Table> Tables { get; set; } = new();
        public List<SetMenu> SetMenus { get; set; } = new List<SetMenu>();


        public Manager()
        {
            Role = Role.Manager;
        }

        public void AddTable(int number, int capacity, int price)
        {
            Tables.Add(new Table(number, capacity, price));
            Console.WriteLine($"Masa {number} əlavə olundu!");
        }

        public void AddSet(int id, string setName, decimal price)
        {
            SetMenus.Add(new SetMenu( id, setName, price));
            Console.WriteLine($" Yeni set əlavə olundu: {setName} ({price}₼)");
        }
        public void ShowAllSets()
        {
            Console.WriteLine("\n Mövcud Setlər:");
            foreach (var set in SetMenus)
                Console.WriteLine($"- {set}");
        }

        public void ShowAllTables()
        {
            Console.WriteLine("\nBütün masalar:");
            foreach (var t in Tables)
                Console.WriteLine(t);
        }

        public void ShowEmptyTables()
        {
            Console.WriteLine("\nBoş masalar:");
            foreach (var t in Tables.Where(t => !t.IsReserved))
                Console.WriteLine(t);
        }

        public void ShowReservedTables()
        {
            Console.WriteLine("\nRezerve olunmus masalar:");
            foreach (var t in Tables.Where(t => t.IsReserved))
                Console.WriteLine(t);
        }
    }
            
}
