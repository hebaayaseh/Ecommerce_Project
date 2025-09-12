using EcommerceByHeba.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace EcommerceByHeba.Services
{
    public class ProductService
    {
        public Product product { get; set; }
        public List<Product> products = new List<Product>();
        
        public DateTime crateAt { get; set; }
        public ProductService()
        {

            crateAt = DateTime.Now;

            product = new Product();
        }
        
        public List<Product> addProducts(Product product)
        {
            products.Add(product);
            return products;
        }
        public List<Product> GetAllProducts(Func<Product , bool >filtter)
        {
            return products.Where(filtter).ToList();
        }
        public Product GetProductById(int id)
        {
            return products.FirstOrDefault(p => p.Id == id);
        }
        
    }
}
