using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATMMonitoring.Models.ViewModels.UserManagerViewModels
{
    public class RoleVm
    {

        public int iRole { get; set; }
        public string RoleName { get; set; }

        public DateTime UpdatedDate { get; set; }
        public int UpdatedBy { get; set; }

    }
}
