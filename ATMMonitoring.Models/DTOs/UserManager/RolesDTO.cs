using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATMMonitoring.Models.ViewModels.UserManagerViewModels
{
   public class RolesDTO
    {

        public IEnumerable<RoleVm> RolesList { get; set; }


        public RoleVm CreateUpdateRoleVm { get; set; }
    }
}
