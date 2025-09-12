using EcommerceByHeba.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceByHeba.Models
{
    public enum CustomerType { With_Code_Discount, Without_Code_Discount }
    public class Customer : User
    {
        public override Role access()
        {
            return Role.Customer;
        }
        public static int IdCount = 0;
        public string email { get; set; }
        public string password { get; set; }
        public int Id { get; set; }

        
        public Customer(string email,string password, CustomerType customerType = CustomerType.Without_Code_Discount)
        {

            this.Email = email;
            this.Password = password;
            type = customerType;
            IdCount++;
            this.Id = IdCount;
            
        }
        
        DateTime createAt { get; set; }
        public List<Order> orders  = new List<Order>(); 

        CustomerType type { get; set; }


        }
}
