using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restoran.Models
{
    public class PaymentRecord
    {
        public string Username { get; set; }
        public decimal Amount { get; set; }
        public PaymentType PaymentType { get; set; }
        public string CardNumber { get; set; } // yalnız kart ödənişində
        public DateTime Date { get; set; }

        public override string ToString()
        {
            string maskedCard = string.IsNullOrEmpty(CardNumber)
                ? "—"
                : "**** **** **** " + CardNumber.Substring(CardNumber.Length - 4);

            return $"{Date:dd.MM.yyyy HH:mm} | User: {Username} | Məbləğ: {Amount} AZN | Tip: {PaymentType} | Kart: {maskedCard}";
        }
    }
}

