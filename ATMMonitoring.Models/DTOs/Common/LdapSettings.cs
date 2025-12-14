using System;
using System.Collections.Generic;
using System.Text;

namespace ATMMonitoring.Models.DTOs.Common
{
    public class LdapSettings
    {
        public string Server { get; set; }
        public string Domain { get; set; }
        public string AdminUser { get; set; }
        public string AdminPassword { get; set; }
    }
}
