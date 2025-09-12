using EcommerceByHeba.Models;
using Microsoft.Win32.SafeHandles;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Resources;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceByHeba.Services
{
    public class CustomerService
    {
        private readonly Admin admin;
        public Cart MyCart { get; set; }
        public ProductService productServic;
        private readonly OrderService orders;
        public readonly List<Customer> customers;
        private readonly List<Category> categories;
        public readonly Order order;
        
        private readonly Customer customer ;
        public CustomerService(ProductService productService)
        {
            this.productServic = productService; 
            orders = new OrderService(productService);
            customers = new List<Customer>();
            categories = new List<Category>();
            MyCart = new Cart();
            order = new Order(productService);
        }
        
        public Customer VerfiyCustomer()
        {
            
            Console.WriteLine($"Welcome To Heba Store");
            Console.WriteLine("Do you have an account in Heba Store ? (yes / no)");
            string answer = Console.ReadLine();
            if (answer.ToLower() == "no")
            {
                return signup();
                
            }
            else if (answer.ToLower() == "yes")
            {
                Console.WriteLine("Please log in to your account.");
                 return signin();
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter 'yes' or 'no'.");
                return null;
            }
        }
        
        public Customer signup()
        {
            
            
            Console.WriteLine("Please enter your email:");
            string email = Console.ReadLine();
            Console.WriteLine("Please enter your password:");
            string password = Console.ReadLine();
            var check = customers.FirstOrDefault(b => b.Email == email && b.Password == password);
            if (check != null)
            {
                Console.WriteLine("You already have an account , Please log in"); signin();
                return customer;
            }
            else
            {
                Customer customer = new Customer(email,password);
                customers.Add(customer);
                Cart cart = new Cart(customer);
                Console.WriteLine("Account created successfully , Welcom to Heba Store ");
                return customer;
            }
        }

        public Customer signin()
        {
            
            Console.WriteLine("Please enter your email:");
            string email = Console.ReadLine();
            Console.WriteLine("Please enter your password:");
            string password = Console.ReadLine();
            var check = customers.FirstOrDefault(b => b.Email == email && b.Password == password );
            if (check != null)
            {
                Console.WriteLine("Login successful! Welcome back ");

            }
            else
            {
                Console.WriteLine("Invalid email or password. Please try again ");
                
            }
            return check;
        }

        public void CreatOrder()
        {
            Console.WriteLine("You must log in at first!");
            MyCart.customer = VerfiyCustomer();
            Console.WriteLine($"Please chose Cart {MyCart.Name}");
            OrderStatus status = OrderStatus.Processing;
            Console.WriteLine($"Your order status is : {status}");

            Console.WriteLine("Please enter the Name of your order:");
            string orderName = Console.ReadLine();
            Console.WriteLine("Please enter the Description of your order:");
            string orderDescription = Console.ReadLine();


            Console.WriteLine($"Now you can add products to your order: {orderName} in Your Cart ");
            while (true)
            {
                Console.WriteLine("Please Enter Product Name : ");
                string name = Console.ReadLine();
                Console.WriteLine("Please Enter Product Id : ");
                int id = int.Parse(Console.ReadLine());
                var product = productServic.products.FirstOrDefault(n => n.Name == name && n.Id == id);
                if (product != null)
                {
                    Console.WriteLine("Product found ");
                    Console.WriteLine("Please enter the number of product you want to add to your order:");
                    int numberOfProducts = int.Parse(Console.ReadLine());



                    if (product != null && product.quantity >= numberOfProducts)
                    {
                        Console.WriteLine("You Can added this quantity");
                        MyCart.AddToCart(product, numberOfProducts);
                        orders.CreateOrder(orderName, orderDescription, MyCart);

                    }
                    else if (product != null && product.quantity < numberOfProducts)
                    {
                        Console.WriteLine("You Can’t added this quantity");
                        break;
                    }
                }
                else
                {
                    Console.WriteLine("Check Name Of Product Or Id Of Product !");
                    break;
                }

                Console.WriteLine("Do you want to add more products to your order? (yes/no)");
                string answer = Console.ReadLine();
                if (answer == "no")
                {
                    Console.WriteLine("Order created successfully!");

                    order.customer = MyCart.customer;
                    Console.WriteLine("Thank you for your order!");
                    orders.getBill(order.customer.email, orderName, MyCart);
                    

                }
                else if (answer != "yes")
                {
                    Console.WriteLine("Invalid input. Please enter 'yes' or 'no'");
                }
                else
                {
                    continue;
                }
               
                
                
                    Console.WriteLine("If you want to cancel or request an order (cancel/request)");
                    string answer3 = Console.ReadLine();
                    if (answer3 == "cancel")
                    {
                        status = OrderStatus.Cancelled;
                        orders.CancelOrder(orderName, orderDescription, MyCart);
                        Console.WriteLine($"Your order status is : {status}");
                        break;
                    }
                    else if (answer3 == "request")
                    {
                        status = OrderStatus.Processing;
                        Console.WriteLine($"Your order status is : {status}");
                    }
                    Console.WriteLine("Thank you for your order!");
                    
                    Console.WriteLine("Please fill in your visa information ");
                    PayWithVisa();
                    break;

                
            }
        }
       

        public void PayWithVisa()
        {
            
            Console.WriteLine("Please enter your Visa number : ");
            string visaNumber = Console.ReadLine();
            Console.WriteLine("Please enter the name of card holder : ");
            string CardHolderName = Console.ReadLine();
            Console.WriteLine("Please enter the CVV code (The length of cvv must be = 3): ");
            string cvv = Console.ReadLine();
            VisaCard visaCard = new VisaCard(visaNumber,CardHolderName,cvv);
            Console.WriteLine("Processing your payment...");
            
            if(visaCard.IsValid())
            {
                Console.WriteLine("Visa card is valid.");
                OrderStatus status = OrderStatus.Paid;
                Console.WriteLine($"Your order status is : {status}");
                Console.WriteLine("Payment successful! Thank you for your purchase.");
            }
            else
            {
                Console.WriteLine("Visa card is invalid. Please check the details and try again.");
                OrderStatus status = OrderStatus.Failed;
                Console.WriteLine($"Your order status is : {status}");
                
            }
        }
        public void search()
        {
            Console.WriteLine("1. View All Products In Categories :");
            Console.WriteLine("2. Search By Name Of Product : ");
            Console.WriteLine("3. Search By Id   Of Product : ");
            Console.WriteLine("4. Search By Maximum Product Price : ");
            Console.WriteLine("5. Search By Minimum Product Price : ");
            Console.WriteLine("6. Exit ");
            Console.WriteLine("Please enter a number about what you want to do !");
            int number = int.Parse(Console.ReadLine());
            switch (number)
            {
                case 1:
                    ViewAllProductAtCategories(admin); break;
                case 2:
                    searchByName(); break;
                case 3:
                    SearchById(); break;
                case 4:
                    SearchByMaxPrice(); break;
                case 5:
                    SearchByMinPrice(); break;
                case 6:
                    break;
            }
        }
        public void ViewAllProductAtCategories(Admin admin)
        {
            

            foreach (var category in admin.categories)
            {
                Console.WriteLine($"Category: {category.Name}");

                if (category.productService.products.Count == 0)
                {
                    Console.WriteLine("No products in this category");
                    return;
                }
                else
                {
                    foreach (var product in category.productService.products)
                    {
                        Console.WriteLine($"{product.Name} , Id {product.Id} , Price {product.price} , Quantity : {product.quantity} ");
                    }
                }
            }
        }

        public void searchByName()
        {
            
            Console.WriteLine("Please enter the product name to search:");
            string name = Console.ReadLine();
            var product = productServic.GetAllProducts(p => p.Name.ToLower() == name.ToLower() || p.Name.ToLower().Contains(name.ToLower()));
            if (product==null)
            {
                Console.WriteLine("No products found with that name.");
            }
            else
            {
                Console.WriteLine("Products found:");
                foreach (var p in product)
                {
                    Console.WriteLine($"ID: {p.Id}, Name: {p.Name}, Price: {p.price}, Quantity: {p.quantity}");

                }
            }

        }
        public void SearchById()
        {
            Console.WriteLine("Please enter the product ID to search:");
            int id = int.Parse(Console.ReadLine());
            var product = productServic.GetProductById(id);
            if (product == null)
            {
                Console.WriteLine("No product found with that ID.");
            }
            else
            {
                Console.WriteLine($"Product found: ID: {product.Id}, Name: {product.Name}, Price: {product.price}, Quantity: {product.quantity}");
            }
        }
        public void SearchByMaxPrice()
        {
            Console.WriteLine("Please Enter you Max Price :");
            int maxPrice = int.Parse(Console.ReadLine());
            var product = productServic.GetAllProducts(p => p.price <= maxPrice);
            if (product == null)
            {
                Console.WriteLine($"No product found less than or equal {maxPrice}.");
            }
            else
            {
                Console.WriteLine("Products found:");
                foreach (var p in product)
                {
                    Console.WriteLine($"ID: {p.Id}, Name: {p.Name}, Price: {p.price}, Quantity: {p.quantity}");
                }
            }
        }
        public void SearchByMinPrice()
        {
            Console.WriteLine("Please Enter you Max Price :");
            int minPrice = int.Parse(Console.ReadLine());
            var product = productServic.GetAllProducts(p => p.price >= minPrice);
            if (product == null)
            {
                Console.WriteLine($"No product found greater than or equal {minPrice}.");
            }
            else
            {
                Console.WriteLine("Products found:");
                foreach (var p in product)
                {
                    Console.WriteLine($"ID: {p.Id}, Name: {p.Name}, Price: {p.price}, Quantity: {p.quantity}");
                }
            }
        }
        
        
    }
}
