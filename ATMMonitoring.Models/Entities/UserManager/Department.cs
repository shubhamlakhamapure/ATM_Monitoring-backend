using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATMMonitoring.Models.Entities.UserManager
{
    public class Department
    {
        [Key]
        public int iDept { get; set; }
        public string DepartmentName { get; set; }

        [Required]
        public DateTime UpdatedDate { get; set; }
        public int UpdatedBy { get; set; }
    }
}
