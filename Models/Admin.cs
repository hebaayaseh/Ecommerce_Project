using EcommerceByHeba.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceByHeba.Models
{
    public interface Icategory
    {
        public void AddProductAtCategory(Product product, Category category);
    }
    public class ElectronicsCategory : Icategory
    {
        public List<Category> categories = new List<Category>();
        public void AddProductAtCategory(Product product, Category category)
        {
            product.category = category;
            categories.Add(category);
        }
    }
    public class PhonsCategory : Icategory
    {
        public List<Category> categories = new List<Category>();
        public void AddProductAtCategory(Product product, Category category)
        {
            product.category = category;
            categories.Add(category);
        }
    }
    public enum AdminType
    {
        Admin,
        Deputy_Admin
    }
    public class Admin : User 
    {
       
        public override Role access()
        {
            return Role.Admin;
        }
        public List<Category> categories;
        public static int IdCount = 0;
        public string Email { get; set; }
        public string password { get; set; }
        public int Id { get; set; }
        public Admin( ProductService productService,AdminType adminType = AdminType.Admin)
        {
            this.productService = productService;
            this.Email = Email;
            this.Password = Password;
           
            IdCount++;
            this.Id = IdCount;
            type = adminType;   
            
            categories = new List<Category>();
           
            employees = new List<Employee>();   
            customers = new List<Customer>();
            orders = new List<Order>();

            crateAt = DateTime.Now;
        }   
        public AdminType type { get; set; }
        public ProductService productService { get; set; }
        List<Employee> employees { get; set; }
        List<Customer> customers { get; set; }  
        List<Order> orders { get; set; }

        public DateTime crateAt { get; set; }
        
        public void AddNewCategory()
        {
            Category newcategory = new Category();
            Console.WriteLine($" Please Enter New Category : ");
            string name = Console.ReadLine();
            Console.WriteLine("Pleaase Enter the Id for this category : ");
            int id = int.Parse(Console.ReadLine());
            newcategory.Name = name;
            newcategory.Id = id;
            categories.Add(newcategory);
            Console.WriteLine($"Category {name} Added Successfully");
            
        }
        public void RemoveCategory(int categoryId , string categoryName)
        {
            var categoryRemove = categories.FirstOrDefault(n => n.Id == categoryId && n.Name == categoryName);
            if(categoryRemove != null)
            {
                categories.Remove(categoryRemove);
                Console.WriteLine($"Category {categoryName} Removed Successfully");
            }
            else
            {
                Console.WriteLine("This Category Not Found ");
            }
            
        }
        
        public void AddNewEmployee()
        {
            Employee employee = new Employee();
            Console.WriteLine("Please Enter Employee Name : ");
            string name = Console.ReadLine();
            Console.WriteLine("Please Enter Employee Email : ");
            string email = Console.ReadLine();
            Console.WriteLine("Please Enter Employee Password : ");
            string password = Console.ReadLine();
            employee.Name = name;
            employee.Email = email;
            employee.Password = password;
            employees.Add(employee);
            Console.WriteLine($"Employee {name} Added Successfully");
        }
        public void RemoveEmployee(int employeeId , string employeeName)
        {
            var employeeRemove = employees.FirstOrDefault(n => n.Id == employeeId && n.Name == employeeName);
            if(employeeRemove != null)
            {
                employees.Remove(employeeRemove);
                Console.WriteLine($"Employee {employeeName} Removed Successfully");
            }
            else
            {
                Console.WriteLine("This Employee Not Found ");
            }
            
        }
        public void AddProduct()
        {
            
            Category category = new Category();
            Console.WriteLine("Please Enter Product Name : ");
            string name = Console.ReadLine();
            
            Console.WriteLine("Please Enter Product Description : ");
            string description = Console.ReadLine();
            
            Console.WriteLine("Please Enter Product Price : ");
            int price = int.Parse(Console.ReadLine());
            
            Console.WriteLine("Please Enter Product Quantity : ");
            int quantity = int.Parse(Console.ReadLine());

            Product product = new Product(name,description,price,quantity);

            Console.WriteLine("Please Enter Product Category : ");
            string categoryName = Console.ReadLine();
            var existingCategory = categories.FirstOrDefault(c => c.Name.ToLower() == categoryName.ToLower());
            if (existingCategory == null)
            {
                existingCategory = new Category { Id = categories.Count + 1, Name = categoryName };
                categories.Add(existingCategory);
                productService.product.category = existingCategory;
                existingCategory.productService.products.Add(product);
            }
            else
            {
                productService.product.category = existingCategory;
                existingCategory.productService.products.Add(product);
                this.Id = product.Id;
            }
            productService.products.Add(product);
            Console.WriteLine($"Product {product.Name} Added Successfully ");
        }

        public void RemoveProduct(int productId , string productName )
        {
            var productRemove = productService.products.FirstOrDefault(n => n.Id == productId && n.Name == productName);
            if(productRemove != null)
            {
                productService.products.Remove(productRemove);
            }
            else
            {
                Console.WriteLine("This Product Not Found ");
            }
            var findProduct = productService.products.Where(n => n.Name == productName).ToList();
            foreach (Product x in findProduct)
            {
                x.quantity --;
            }
        }
        public void NumberOfCustomer()
        {
            
            Console.WriteLine($"The Number of Customers is : {customers.Count()}");
        }
        public void NumberOfEmployee()
        {
            
            Console.WriteLine($"The Number of Employees is : {employees.Count()}");
        }
        public void NumberOfOrders()
        {
            
            Console.WriteLine($"The Number of Orders is : {orders.Count()}");
        }
        public void NumberOfCategories()
        {
            
            Console.WriteLine($"The Number of Categories is : {categories.Count()}");
        }

    }
}
