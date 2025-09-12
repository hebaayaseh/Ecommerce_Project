using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceByHeba.Models
{
   
    public class Employee : User 
    {
        public override Role access()
        {
            return Role.Employee;
        }
        public static int IdCount = 0;
        public string Email { get; set; }
        public string password { get; set; }
        public Employee() 
        {
            this.Email = Email;
            this.Password = password;
            IdCount++;
            this.Id = IdCount;

            orders = new List<Order>();
            products = new List<Product>();
            customers = new List<Customer>();

            crateAt = DateTime.Now;
        }
        List<Order> orders { get; set; }
        List<Product> products { get; set; }
        List<Customer> customers { get; set; }
        public DateTime crateAt { get; set; }

        
    }
}
