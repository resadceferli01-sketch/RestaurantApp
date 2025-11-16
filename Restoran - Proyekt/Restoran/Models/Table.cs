using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Restoran.Models
{
    public class Table
    {
        public int Number { get; set; }
        public int Capacity { get; set; }
        public bool IsReserved { get; set; }
        public decimal Price {  get; set; }

        public Table(int number, int capacity, decimal price)
        {
            Number = number;
            Capacity = capacity;
            Price = price;
            IsReserved = false;
        }

        public override string  ToString()
        {
            return $"Masa №{Number} | Tutum: {Capacity} | Qiymət: {Price}| {(IsReserved ? "Rezerve" : "Boş")}";
        }
    }
}

   



