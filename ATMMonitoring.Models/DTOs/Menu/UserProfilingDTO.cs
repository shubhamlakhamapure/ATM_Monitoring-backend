using ATMMonitoring.Models.ViewModels.UserManagerViewModels;


namespace SSETech.ATMMon.Models.ViewModels.AuthViewModels
{
    public class UserProfilingDTO
    {
  
        public List<UserProfilingVm> listOfUserProfilingVms { get; set; } = new List<UserProfilingVm>();

        public int RoleId { get; set; }
        public string? RoleName { get; set; }
        public IEnumerable<RoleVm> Roles { get; set; }

   
    }

    public class UpdatePageAccess()
    {
        public bool ReadProfile { get; set; }
        public bool CreateProfile { get; set; }
        public bool ViewProfile { get; set; }
        public bool DeleteProfile { get; set; }
    }

}
