using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATMMonitoring.Models.Entities.UserManager
{
    public class UserTypes
    {
        [Key]
        public int iType { get; set; }

        [Required]
        [MaxLength(100)]
        public string UserType { get; set; }

        [Required]
        [MaxLength(100)]
        public DateTime UpdatedDate { get; set; }

        [Required]
        public long UpdatedBy { get; set; }


    }
}
