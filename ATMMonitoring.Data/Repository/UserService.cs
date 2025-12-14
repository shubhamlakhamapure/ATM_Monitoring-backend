using ATMMonitoring.Data.IRepository;
using ATMMonitoring.Models.Entities.UserManager;
using System;
using System.Collections.Generic;
using System.Text;

namespace ATMMonitoring.Data.Repository
{
    public class UserService :IUserService
    {
        private readonly IUnitOfWork _unitOfWork;

        public UserService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        #region User

        public async Task<IEnumerable<Users>> GetAllUsers()
        {
            try
            {
                var userList = await _unitOfWork.Repository<Users>().GetAllAsync(includeProperties: "Role,UserStatus");
                return userList;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public async Task<Users> GetUserById(int id)
        {
            try
            {
                var userById = await _unitOfWork.Repository<Users>().GetById(id, "iUserID");
                return userById;
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        public async Task<Users> GetUserByUsername(string username)
        {
            // var userList = await _unitOfWork.Repository<Users>().GetAll();
            var userList = await GetAllUsers();
            var user = userList.FirstOrDefault(x => x.UserID == username);

            return user;
        }

        public async Task<bool> AddUser(Users user)
        {


            try
            {
                user.CreatedBy = 1; //take from session
                user.UpdatedBy = 1; //take from session
                user.LastLoggedIn = DateTime.Now;
                user.UpdatedDate = DateTime.Now;
                user.CreatedDate = DateTime.Now;
                user.FailureTries = 0;
                user.UserStatusId = 1;
                await _unitOfWork.Repository<Users>().Add(user);
                _unitOfWork.Save();
                return true;
            }
            catch (Exception ex)
            {

                return false;
            }
        }

        public async Task<bool> UpdateUser(Users user)
        {
            try
            {

                await _unitOfWork.Repository<Users>().Update(user);
                _unitOfWork.Save();
                return true;
            }
            catch (Exception ex)
            {

                return false;
            }
        }
        public async Task<bool> DeleteUser(Users user)
        {
            try
            {
                //Users updateUserObj = user;
                //updateUserObj.IsDelete = true;
                //updateUserObj.IsActive = false;
                //updateUserObj.IsLocked = true;
                //await _unitOfWork.Repository<Users>().Update(updateUserObj);
                //_unitOfWork.Save();
                return true;
            }
            catch (Exception ex)
            {

                return true;
            }
        }


        #endregion User
    
    }
}
