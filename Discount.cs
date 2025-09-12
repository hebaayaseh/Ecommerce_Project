using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceByHeba
{
    public interface IDiscount
    {
        public double With_code_discount(string code);

        

    }
    public class HEBA10Code : IDiscount
    {
        public double With_code_discount(string code)
        {
            
                return 0.1;
          
        }
        
    }
    public class HEBA20Code : IDiscount
    {
        public double With_code_discount(string code)
        {
            return 0.2;
        }
    }
    internal class Discount 
    {
        public double gitDicount(string code)
        {
            HEBA10Code hEBA10Code = new HEBA10Code();
            HEBA20Code hEBA20Code = new HEBA20Code();
            if (code == "HEAB10") return hEBA10Code.With_code_discount(code);
            else return hEBA20Code.With_code_discount(code);
            
        }
    }
}
