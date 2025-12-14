using ATMMonitoring.Models.DTOs.Common;
using Microsoft.Extensions.Options;
using System.DirectoryServices.AccountManagement;

namespace ATMMonitoring.Data.Repository
{
    public class AuthLdapService
    {
        private readonly LdapSettings _ldapSettings;

        public AuthLdapService(IOptions<LdapSettings> ldapSettings)
        {
            _ldapSettings = ldapSettings.Value;
        }

        public bool LdapValidateUser(string username, string password)
        {
            using (var context = new PrincipalContext(ContextType.Domain, _ldapSettings.Domain, _ldapSettings.AdminUser, _ldapSettings.AdminPassword))
            {
                return context.ValidateCredentials(username, password);
            }
        }

        public UserPrincipal GetUserPrincipal(string username)
        {
            using (var context = new PrincipalContext(ContextType.Domain, _ldapSettings.Domain, _ldapSettings.AdminUser, _ldapSettings.AdminPassword))
            {
                return UserPrincipal.FindByIdentity(context, username);
            }
        }
    }
}
