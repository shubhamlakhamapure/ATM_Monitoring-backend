using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATMMonitoring.Models.Entities.UserManager
{
    public class Bank
    {
        [Key]
        public int iBank { get; set; }
        public string BankName { get; set; }

        [Required]
        public DateTime UpdatedDate { get; set; }
        public int UpdatedBy { get; set; }
    }
}
