using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceByHeba.Models
{
    internal class VisaCard
    {
        public string CardNumber { get; set; }
        public string CardHolderName { get; set; }
        public DateTime ExpiryDate { get; set; }
        public string CVV { get; set; }
        public VisaCard(string CardNumber , string CardHolderName , string CVV)
        {
           this.CardNumber = CardNumber;
            this.CardHolderName = CardHolderName;
            this.CVV = CVV;
        }
        public bool IsValid()
        {

            return !string.IsNullOrEmpty(CardNumber) &&
                   !string.IsNullOrEmpty(CardHolderName) &&
                   !string.IsNullOrEmpty(CVV) && CVV.Length == 3;
        }
    }
}
