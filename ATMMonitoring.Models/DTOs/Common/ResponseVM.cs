using System;
using System.Collections.Generic;
using System.Text;

namespace ATMMonitoring.Models.DTOs.Common
{
    public class ResponseVM
    {

        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
        public object? Data { get; set; }
    }
}
