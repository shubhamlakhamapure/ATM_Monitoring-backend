using System.ComponentModel.DataAnnotations;
using System.Data;

namespace ATMMonitoring.Models.Entities.UserManager
{
    public class Role
    {
        [Key]
        public int iRole { get; set; }
        public string RoleName { get; set; }

        public DateTime UpdatedDate { get; set; }
        public int UpdatedBy { get; set; }
    }
}