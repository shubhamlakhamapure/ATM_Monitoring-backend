using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATMMonitoring.Models.Entities.UserManager
{
    public class Users
    {
        [Key]

        public long iUserID { get; set; }

        [Required]
        [MaxLength(50)]
        public string UserID { get; set; }

        [MaxLength(200)]

        public string Password { get; set; }

        [MaxLength(100)]
        public string EmailID { get; set; }

        [MaxLength(15)]
        public string MobileNo { get; set; }

        public long ManagerId { get; set; } //self ref to iUserID property

        public Users Manager { get; set; } // Navigation property for self-reference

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
        public Department Department { get; set; }

        public int BankId { get; set; }
        public Bank Bank { get; set; }

        public int UserTypeId { get; set; }
        public UserTypes UserType { get; set; }

        public int UserStatusId { get; set; }
        public UserStatus UserStatus { get; set; }




    }
}
