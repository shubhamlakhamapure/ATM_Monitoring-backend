using ATMMonitoring.Models.Entities.UserManager;
using System.ComponentModel.DataAnnotations;

namespace ATMMonitoring.Models.DTOs.UserManager
{
    public class UserVm
    {

        public long iUserID { get; set; }

        [Required(ErrorMessage = "Username Required.!")]
        [MaxLength(50)]
        public string UserID { get; set; }

        [MaxLength(200)]
        [Required(ErrorMessage = "Password Required.!")]
        public string Password { get; set; }

        [MaxLength(100)]
        [Required(ErrorMessage = "Email Required.!")]
        public string EmailID { get; set; }

        [Required(ErrorMessage = "MobileNo Required.!")]
        [Display(Name = "Mobile Number")]
        [MaxLength(15)]
        public string MobileNo { get; set; }

        [Required(ErrorMessage = "Required.!")]
        public long ManagerId { get; set; } //self ref to iUserID property

        public Users Manager { get; set; } // Navigation property for self-reference

        [Required(ErrorMessage = "Username Required.!")]
        [Display(Name = "Is HPY User ?")]
        public bool isAD { get; set; }
        public byte? FailureTries { get; set; }

        public DateTime? LastLoggedIn { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public DateTime? CreatedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public long? CreatedBy { get; set; }

        //relations
        public int RoleId { get; set; }
        public Role Role { get; set; }

        public int DepartmentId { get; set; }
        public ATMMonitoring.Models.Entities.UserManager.Department Department { get; set; }

        public int BankId { get; set; }
        public ATMMonitoring.Models.Entities.UserManager.Bank Bank { get; set; }

        public int UserTypeId { get; set; }
        public UserTypes UserType { get; set; }

        public int UserStatusId { get; set; }
        public UserStatus UserStatus { get; set; }




    }
}
