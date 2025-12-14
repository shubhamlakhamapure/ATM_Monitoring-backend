
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATMMonitoring.Models.DTOs.Department
{
    public class DepartmentDTO
    {
        public IEnumerable<DepartmentVm> DepartmentList { get; set; }

        public DepartmentVm CreateUpdateDepartmentVm { get; set; }
    }
}
