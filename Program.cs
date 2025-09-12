using EcommerceByHeba.Models;
using EcommerceByHeba.Services;

namespace EcommerceByHeba
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ProductService productService = new ProductService();
            CustomerService customerService = new CustomerService(productService);
            Cart cart = new Cart();
            OrderService orderService = new OrderService(productService);
            Admin admin = new Admin(productService);
            
            Customer customer = new Customer("heba@gmail.com","2025",CustomerType.With_Code_Discount);
            Order order = new Order(productService);
            customerService.customers.Add(customer);
            order.customer = customer;
            

            
            Product product1 = new Product("Laptop", "Windows", 1000, 10);
            Product product2 = new Product("iPhone", "iOS", 1200, 5);
            Product product3 = new Product("Headphones", "Wireless", 150, 20);

            Category phonesCategory = new Category { Id = 1, Name = "PhonesCategory" };
            Category electronicsCategory = new Category { Id = 2, Name = "ElectronicsCategory" };


            phonesCategory.productService.products.Add(product1);
            phonesCategory.productService.products.Add(product2);
            electronicsCategory.productService.products.Add(product3);


            productService.products.Add(product1);
            productService.products.Add(product2);
            productService.products.Add(product3);

            
            admin.productService.products = productService.products;

            
            admin.categories.Add(phonesCategory);
            admin.categories.Add(electronicsCategory);
            

            product1.category = phonesCategory;
            product2.category = phonesCategory;
            product3.category = electronicsCategory;

            
            customerService.productServic.products.Add(product1);
            customerService.productServic.products.Add(product2);
            customerService.productServic.products.Add(product3);



            
              //customerService.ViewAllProductAtCategories(admin);

             //customerService.CreatOrder();
             //customerService.search();
            
            

            //admin.AddNewCategory();
            //customerService.ViewAllProductAtCategories(admin);

            //admin.AddProduct();
            //customerService.ViewAllProductAtCategories(admin);

        }

    }
}
