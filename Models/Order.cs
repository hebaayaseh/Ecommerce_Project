using EcommerceByHeba.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceByHeba.Models
{
    public enum OrderStatus 
    { 
        
        Processing,
        Failed,
        Paid,
        Cancelled
    }
    public class Order 
    {
        public ProductService productService { get; set; }
        public int Id { get; set; }
        public string Name { get; set; }

        public string Description { get; set; }

        public Customer customer { get; set; }

        public DateTime crateAt { get; set; }

        public DateTime updateAt { get; set; }

       public Cart cart { get; set; }
        public static int IdCount = 0;
        public Order(string Name , string Description ,Cart cart )
        {

            this.customer = customer;
            IdCount++;
            this.Id = IdCount;
            crateAt = DateTime.Now; 
            this.cart=cart;
            this.Name = Name;
            this.Description = Description;

        }
        public Order(ProductService productService)
        {
            
            this.productService = productService;
            this.Id = IdCount;
        }
       

    }
}
