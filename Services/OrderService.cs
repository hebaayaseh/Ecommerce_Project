using EcommerceByHeba.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace EcommerceByHeba.Services
{
    internal class OrderService
    {
        public ProductService productService { get; set; }
        public List<Order> orders;
        public Order Orders;
        public Customer customer;
        
        public DateTime crateAt { get; set; }
        public OrderService(ProductService productService)
        {
            this.productService = productService;
            
            orders = new List<Order>();
            crateAt = DateTime.Now;
        }
        public Order CreateOrder(string nameOfOrder, string orderDescription, Cart cart)
        {
            if (cart.cartItems.Count == 0)
            {
                Console.WriteLine("Cart is empty. Cann’t create order.");
                return null;

            }
            Order order = new Order(nameOfOrder, orderDescription,cart); 
            order.customer = cart.customer;
            orders.Add(order);
            return order;
        }
        
        
        public void CancelOrder(string nameOfOrder, string orderDescription, Cart cart)
        {
            
            var order = orders.FirstOrDefault(o => o.Name == nameOfOrder && o.Description == orderDescription );
            if (order != null)
            {
                orders.Remove(order);
                cart.ClearCart();
                Console.WriteLine($"Order {nameOfOrder} Cancelled Successfully ");
            }
            else
            {
                Console.WriteLine("This Order Not Found ");
            }
        }
        public void getBill( string emailOfCustomer,string orderName , Cart cart)
        {
            if (cart.cartItems == null)
            {
                Console.WriteLine("There are no products in your shopping cart. ");
            }
            else
            {
                Console.WriteLine($"the Bill for Customer {emailOfCustomer}  about Order {orderName} : ");
                int i = 0;
                double totalToPay = 0;
                foreach (var item in cart.cartItems)
                {
                    totalToPay += item.subTotal;
                    Console.WriteLine($"{++i}.Product with name {item.product.Name} with Id {item.product.Id} with price per item {item.product.price} with price for item quantity {item.subTotal}");
                }

                Console.WriteLine($"Do you have a discount code ? (yes / no)");
                string answer = Console.ReadLine();
                if (answer == "yes")
                {
                    Console.WriteLine("Please enter your discount code : ");
                    string code = Console.ReadLine();
                    Discount discount = new Discount();
                   
                    Console.WriteLine($"Total Price before discount : {totalToPay}");
                    totalToPay = totalToPay - totalToPay * discount.gitDicount(code);
                    Console.WriteLine($"Total Price after  discount : {totalToPay}");

                }
                else
                    Console.WriteLine($"Total Price : {totalToPay}");
                OrderStatus status = OrderStatus.Processing;
                Console.WriteLine($"Order Status : {status}");

            }
        }
    }
}
