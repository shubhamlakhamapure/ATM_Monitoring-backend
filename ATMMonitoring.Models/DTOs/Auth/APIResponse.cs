using System;
using System.Collections.Generic;
using System.Text;

namespace ATMMonitoring.Models.DTOs.Auth
{
    public class APIResponse
    {

        public bool isSuccess { get; set; }
        public object data { get; set; }
        public string token { get; set; }
        public List<string> message { get; set; }
    }
}
