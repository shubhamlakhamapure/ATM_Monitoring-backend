using System.ComponentModel.DataAnnotations;

namespace ATMMonitoring.Models.DTOs.UserManager
{
    public class UserTypeVm
    {

        public int iType { get; set; }

        [Required]
        [MaxLength(100)]
        public string UserType { get; set; }


        public DateTime UpdatedDate { get; set; }

        public long UpdatedBy { get; set; }
    }
}
