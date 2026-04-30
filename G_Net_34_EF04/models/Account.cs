using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_34_EF04.models
{
    public class Account
    {
        [Key]
        public string AccountNumber { get; set; } 

        public decimal CurrentBalance { get; set; } = 0.00m;
        public string AccountType { get; set; }
        public DateTime OpeningDate { get; set; }

        public string BranchCode { get; set; } 
        public Branch Branch { get; set; }

        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
        public ICollection<CustomerAccount> CustomerAccounts { get; set; } = new List<CustomerAccount>();
    }
}

