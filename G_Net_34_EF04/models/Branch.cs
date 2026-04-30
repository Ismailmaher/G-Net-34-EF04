using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_34_EF04.models
{
    public class Branch
    {
        [Key]
        public string Code { get; set; }
        [Required, MaxLength(100)]
        public string Name { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }

        public int ManagerId { get; set; }
        
        public Manager Manager { get; set; }
        public ICollection<Account> Accounts { get; set; } = new List<Account>();
    }
}
