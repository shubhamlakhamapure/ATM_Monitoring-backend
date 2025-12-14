using System;
using System.Collections.Generic;
using System.Text;

namespace ATMMonitoring.Models.DTOs.Common
{
    public class JWTOptions
    {
        public string Issuer { get; set; } = string.Empty;

        public string Audience { get; set; } = string.Empty;

        public string SecretKey { get; set; } = string.Empty;
    }
}
