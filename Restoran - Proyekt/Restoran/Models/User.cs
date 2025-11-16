using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restoran.Models
{
    public class User : Person
    {
        public User()
        {
            Role = Role.User;
        }

        public void ReserveTable(Manager manager, int tableNumber, Admin admin, decimal amount, PaymentType paymentType)
        {
            var table = manager.Tables.FirstOrDefault(t => t.Number == tableNumber);
            if (table == null || table.IsReserved)
            {
                Console.WriteLine("Masa mövcud deyil və ya artıq rezerv olunub!");
                return;
            }

            string card = null;

            if (paymentType == PaymentType.Card)
            {
                Console.Write("Kart nömrəsi daxil edin (16 rəqəm): ");
                card = Console.ReadLine();

                while (card.Length != 16 || !card.All(char.IsDigit))
                {
                    Console.Write("Düzgün kart nömrəsi daxil edin (16 rəqəm): ");
                    card = Console.ReadLine();
                }
            }

            table.IsReserved = true;
            table.Price = amount;

            admin.AddToBalance(amount);

            admin.Payments.Add(new PaymentRecord
            {
                Username = this.Username,
                Amount = amount,
                PaymentType = paymentType,
                CardNumber = card,
                Date = DateTime.Now
            });

            Console.WriteLine("\nMasa rezerv edildi!");
            Console.WriteLine($"Ödəniş tipi: {paymentType}");
        }






        public void CancelReservation(Manager manager, int tableNumber, Admin admin, decimal payment)
        {
            var table = manager.Tables.FirstOrDefault(t => t.Number == tableNumber && t.IsReserved);

            if (table == null)
            {
                Console.WriteLine(" Bu masa rezerv olunmayıb və ya mövcud deyil.");
                return;
            }

            table.IsReserved = false;
            table.Price -= payment;
            admin.MinusFromBalance(payment);
            Console.WriteLine($" Masa {table.Number} rezervi ləğv olundu!  {payment} AZN ödəniş Admin balansdan silindi");
        }


    }

}

