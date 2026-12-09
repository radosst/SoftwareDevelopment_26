using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderItem_Homework
{
    internal class OrderItem
    {
        public string Name { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }

        public OrderItem(string name, int quantity, decimal price)
        {
            this.Name= name;
            this.Quantity= quantity;
            this.Price= price;
        }
    }
}
