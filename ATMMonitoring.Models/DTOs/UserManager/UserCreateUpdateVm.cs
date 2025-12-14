using ATMMonitoring.Models.Entities.UserManager;
using System.ComponentModel.DataAnnotations;

namespace ATMMonitoring.Models.DTOs.UserManager
{
    public class UserCreateUpdateVm
    {
        [Key]

        public long iUserID { get; set; }

        [Required(ErrorMessage = "Username required.!")]
        [MaxLength(50)]
        public string UserID { get; set; }

        [StringLength(maximumLength:10,ErrorMessage ="Password should be minimum length of 6 and maximum of 10",MinimumLength =6)]
        
        //[Required(ErrorMessage = "Password required.!")]
        public string? Password { get; set; }

        [MaxLength(100)]
        [Required(ErrorMessage = "Email Id required.!")]
        public string EmailID { get; set; }

        [MaxLength(15)]
        [Required(ErrorMessage = "Mobile No. required.!")]
        public string MobileNo { get; set; }

        [Required(ErrorMessage = "Select manager.!")]
        public long ManagerId { get; set; } //self ref to iUserID property

        public Users Manager { get; set; } // Navigation property for self-reference

        public bool isAD { get; set; } =false;
        public byte? FailureTries { get; set; }

        public DateTime? LastLoggedIn { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public DateTime? CreatedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public long? CreatedBy { get; set; }

        //relations
        [Required(ErrorMessage = "Select role.!")]
        public int RoleId { get; set; }
        public Role Role { get; set; }

        [Required(ErrorMessage = "Select department.!")]
        public int DepartmentId { get; set; }
        public ATMMonitoring.Models.Entities.UserManager.Department Department { get; set; }

        [Required(ErrorMessage = "Select bank.!")]
        public int BankId { get; set; }
        public ATMMonitoring.Models.Entities.UserManager.Bank Bank { get; set; }

        [Required(ErrorMessage = "Select user type.!")]
        public int UserTypeId { get; set; }
        public UserTypes UserType { get; set; }

        public int UserStatusId { get; set; }
        public UserStatus UserStatus { get; set; }




    }
}
