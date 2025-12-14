using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace ATMMonitoring.Data.IRepository
{
    public interface IAuthService
    {
        public string MD5(string password);

        public bool ValidateUserUsingLdap(string username, string password);
        public string GenerateToken(string username, string role, string roleId);
    }
}
