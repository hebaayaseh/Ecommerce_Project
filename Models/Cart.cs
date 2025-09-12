using EcommerceByHeba.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceByHeba.Models
{
    public class Cart
    {
        public Customer customer { get; set; }
        
        public List<CartItem> cartItems;
        CartItem cartitem { get; set; }
        public ProductService productService { get; set; }
        public DateTime crateAt { get; set; }
       
        public int Id { get; set; }
        public string Name { get; set; }
        
        public Cart(Customer customer)
        {
            
            this.customer = customer;
            this.Id = customer.Id;
            this.Name = customer.Name;
            crateAt = DateTime.Now;
            cartitem = new CartItem();
            cartItems = new List<CartItem>();
            crateAt = DateTime.Now;
        }
        public Cart() 
        {
            
            crateAt = DateTime.Now;
            cartitem = new CartItem();
            cartItems = new List<CartItem>();
            crateAt = DateTime.Now;
        }
        public void AddToCart(Product productt , int quantity)
        {
            var existingProduct = cartItems.FirstOrDefault(p => p.product.Name == productt.Name);
            if(existingProduct != null) {

                existingProduct.Quantity += quantity;
                existingProduct.subTotal = existingProduct.Quantity * existingProduct.product.price;
                Console.WriteLine($"Updated quantity of {existingProduct.product.Name} to {existingProduct.Quantity} in cart.");
            }
            else
            {
                cartItems.Add(new CartItem(productt, quantity));
               
            }
            
                productt.quantity -= quantity;
                if (productt.quantity <= 0) Console.WriteLine($"The Product {productt.Name} SOLD OUT ");
            
            Console.WriteLine("Product added to cart successfully.");
            Console.WriteLine($"Adding {quantity} of {productt.Name} to cart.");
            Console.WriteLine($"Price per item: {productt.price}");
            Console.WriteLine($"Total price: {productt.price * quantity}");
            
        }
        
        public void RemoveProductFromCart(int id )
        {
           
            var item = cartItems.FirstOrDefault(p => p.product.Id == id);
              if (item != null )
              {
                    
                 cartItems.Remove(item);
                 Console.WriteLine("Product removed from cart successfully.");
              }
              else
              {
                    Console.WriteLine("Product not found in cart.");
              }
            
        }
        public void ViewCart()
        {
            if (cartItems.Count == 0)
            {
                Console.WriteLine("Your cart is empty.");
                return;
            }
            Console.WriteLine("Items in your cart:");
            foreach (var item in cartItems)
            {
                Console.WriteLine($"Product: {item.product.Name}, Quantity: {item.Quantity}, Price per item: {item.product.price}, Total price: {item.subTotal}");
            }
        }
        public void ClearCart()
        {
            cartItems.Clear();
            Console.WriteLine("Cart cleared successfully.");
        }


    }
}
