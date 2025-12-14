using ATMMonitoring.Models.DTOs.Bank;
using ATMMonitoring.Models.DTOs.Department;
using ATMMonitoring.Models.DTOs.UserManager;
using ATMMonitoring.Models.Entities.Menu;
using ATMMonitoring.Models.Entities.UserManager;
using ATMMonitoring.Models.ViewModels.UserManagerViewModels;
using AutoMapper;
using SSETech.ATMMon.Models.ViewModels.AuthViewModels;


namespace ATMMonitoring.Models
{
    public class MapperConfig : Profile
    {
        public MapperConfig()
        {
            CreateMap<Users, UserVm>().ReverseMap();
            CreateMap<Users, UserCreateUpdateVm>().ReverseMap();
            CreateMap<UserCreateUpdateVm, UserVm>().ReverseMap();
            CreateMap<Role, RoleVm>().ReverseMap();
            CreateMap<Department, DepartmentVm>().ReverseMap();
            CreateMap<UserTypes, UserTypeVm>().ReverseMap();
            CreateMap<Bank, BankVm>().ReverseMap();
            CreateMap<UserProfiling,UserProfilingVm>().ReverseMap();
            //CreateMap<ATMStatus,ATMStatusVm>().ReverseMap();
            //CreateMap<ATMTicketEngine,ATMTicketEngineVm>().ReverseMap();
            //CreateMap<ATMCategory,ATMCategoryVm>().ReverseMap();
            //CreateMap<ATMDeviceType,ATMDeviceTypeVm>().ReverseMap();
            //CreateMap<ATMModel,ATMModelVm>().ReverseMap();
            //CreateMap<ATMStatusGroup,ATMStatusGroupVm>().ReverseMap();
            //CreateMap<ATMTicketStatusVm, ATMTicketStatus>().ReverseMap();
            //CreateMap<ATMSeverity, ATMSeverityVm>().ReverseMap();
            //CreateMap<ATMStatus, ATMStatusCreateUpdateVm>().ReverseMap();
            //CreateMap<TBLMessage, TBLMessageVm>().ReverseMap();
            //CreateMap<ATMs, ATMsVm>().ReverseMap();
     




        }
    }
}
