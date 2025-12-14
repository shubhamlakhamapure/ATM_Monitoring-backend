using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATMMonitoring.Models.Entities.ATMStatuss
{
    public class ATMDeviceType
    {
        [Key]
        public int iDeviceType { get; set; }

        [MaxLength(10)]
        public string? DeviceTypeCode { get; set; }

        [MaxLength(50)]
        public string? DeviceTypeDesc { get; set; }

        [MaxLength(50)]
       
        public string? TableName { get; set; } 

        public bool Active { get; set; }
    }
}
