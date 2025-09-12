using EcommerceByHeba.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceByHeba.Models
{
    public class CartItem
    {
        public Product product { get; set; }
        
        public int Quantity { get; set; }
        public double subTotal { get; set; }
        public CartItem(Product product , int quantity)
        {
            this.product = product;
            this.Quantity = quantity;
            this.subTotal = Quantity * product.price;
        }
        public CartItem()
        {
        }
    }
}
