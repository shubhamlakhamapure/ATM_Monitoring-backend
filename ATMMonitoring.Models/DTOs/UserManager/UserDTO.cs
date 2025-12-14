using ATMMonitoring.Models.DTOs.Bank;
using ATMMonitoring.Models.DTOs.Department;
using ATMMonitoring.Models.DTOs.UserManager;

namespace ATMMonitoring.Models.ViewModels.UserManagerViewModels
{
    public class UserDTO
    {
        public IEnumerable<UserVm> UserVm { get; set; }
        public UserCreateUpdateVm UserCreateUpdateVm { get; set; }
        public IEnumerable<RoleVm> RoleVmList { get; set; }
        public IEnumerable<ManagerVm> ManagerVmList { get; set; }
        public IEnumerable<DepartmentVm> DepartmentVmList { get; set; }
        public IEnumerable<UserTypeVm> UserTypeVmList { get; set; }
        public IEnumerable<BankVm> BankVmList { get; set; }
    }
}
