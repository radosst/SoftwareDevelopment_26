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
       
        // При невалидни стойности връща false и не променя нищо
        public bool Change(int newQuantity, decimal newPrice)
        {
            if (newQuantity <= 0 || newPrice <= 0)
            {
                return false;
            }

            Quantity = newQuantity;
            Price = newPrice;
            return true;
        }

        // Връща общата сума за обекта
        public decimal GetTotal()
        {
            return Quantity * Price;
        }
    }
}
