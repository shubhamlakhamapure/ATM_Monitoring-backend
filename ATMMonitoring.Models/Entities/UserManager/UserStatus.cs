using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATMMonitoring.Models.Entities.UserManager
{
    public class UserStatus
    {
        [Key]
        public int UserStatusId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Status { get; set; }

        [Required]
        public DateTime UpdatedDate { get; set; }

        [Required]
        public long UpdatedBy { get; set; }
    }
}
