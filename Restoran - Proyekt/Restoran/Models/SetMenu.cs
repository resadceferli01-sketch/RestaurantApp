using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restoran.Models
{
    
        public class SetMenu
        {
            public string Name { get; set; }
            public decimal Price { get; set; }
        public int Id { get; set; }
       

            public SetMenu(int id, string name, decimal price)
            {
                Name = name;
                Price = price;
                Id = id;
            }

            public override string ToString()
            {
                return $"{Id}-{Name} - {Price}₼";
            }
        }
    }


