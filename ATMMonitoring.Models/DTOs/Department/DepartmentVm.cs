using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATMMonitoring.Models.DTOs.Department
{
    public class DepartmentVm
    {
        public int iDept { get; set; }
        public string DepartmentName { get; set; }

        [Required]
        public DateTime UpdatedDate { get; set; }
        public int UpdatedBy { get; set; }
    }
}
