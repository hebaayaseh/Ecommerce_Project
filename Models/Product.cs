using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceByHeba.Models
{
    public class Product
    {
        public static int IdCount = 0;
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public double price { get; set; }
        public int quantity { get; set; }
        public Category category { get; set; }
        public DateTime CreatAt { get; set; }
        public Product(string Name , string Description , int price , int quantity )
        {
            this.Name = Name;
            this.Description = Description;
            this.price = price;
            this.quantity = quantity;
            CreatAt = DateTime.Now;
            IdCount++;
            this.Id = IdCount;
            
        }   
        public Product()
        {
            this.Id = IdCount;
        }   
    }
}
