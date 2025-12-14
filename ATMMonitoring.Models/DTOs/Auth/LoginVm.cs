using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ATMMonitoring.Models.DTOs.Auth
{
    public class LoginVm
    {
        [Required(ErrorMessage ="Username required*")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Password required*")]
        public string Password { get; set; }

        public bool RememberMe { get; set; }
    }
}
