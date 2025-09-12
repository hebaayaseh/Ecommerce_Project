using EcommerceByHeba.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceByHeba.Models
{
    public class Category
    {
        public static int IdCount = 0;
        public ProductService productService { get; set; }
        public string Name { get; set; }
        public int Id { get; set; }
        public DateTime dateTime { get; set; }
       

        public Category(string nameOfCategory  )
        {
            
            dateTime = DateTime.Now;
            IdCount++;
            this.Id = IdCount;
            this.Name = nameOfCategory;
          
        }
        public Category()
        {
            productService = new ProductService();
        }
        
        
    }
}
