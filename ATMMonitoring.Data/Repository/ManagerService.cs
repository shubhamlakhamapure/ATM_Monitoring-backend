using ATMMonitoring.Data.IRepository;
using ATMMonitoring.Models.DTOs.UserManager;
using ATMMonitoring.Models.Entities.UserManager;
using System;
using System.Collections.Generic;
using System.Text;

namespace ATMMonitoring.Data.Repository
{
    public class ManagerService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ManagerService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        #region Manager
        public async Task<IEnumerable<ManagerVm>> GetAllManagers()
        {
            try
            {
                var userList = await _unitOfWork.Repository<Users>().GetAllAsync(includeProperties: "Role");
                var managerList = userList.Where(x => x.Role.RoleName.Equals("Manager", StringComparison.OrdinalIgnoreCase));
                List<ManagerVm> managerVmList = new List<ManagerVm>();
                foreach (var user in managerList)
                {
                    ManagerVm managerVm = new ManagerVm()
                    {
                        iManager = user.iUserID,
                        ManagerName = user.UserID
                    };

                    managerVmList.Add(managerVm);
                }
                return managerVmList;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }


        #endregion Manager
    }
}
