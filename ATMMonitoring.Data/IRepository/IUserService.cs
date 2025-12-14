using ATMMonitoring.Models.DTOs.UserManager;
using ATMMonitoring.Models.Entities.UserManager;
using System;
using System.Collections.Generic;
using System.Text;

namespace ATMMonitoring.Data.IRepository
{
    public interface IUserService
    {
        #region User

        public Task<IEnumerable<Users>> GetAllUsers();
        public Task<Users> GetUserByUsername(string username);

        public Task<Users> GetUserById(int id);

        public Task<bool> AddUser(Users user);

        public Task<bool> UpdateUser(Users user);
        public Task<bool> DeleteUser(Users user);


        #endregion User

        
    }
}
