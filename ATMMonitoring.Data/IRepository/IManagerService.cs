using ATMMonitoring.Models.DTOs.UserManager;
using System;
using System.Collections.Generic;
using System.Text;

namespace ATMMonitoring.Data.IRepository
{
    public interface IManagerService
    {
        #region Manager
        public Task<IEnumerable<ManagerVm>> GetAllManagers();

        #endregion
    }
}
