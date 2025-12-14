using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATMMonitoring.Models.Entities.ATMStatus
{
    public class ATMModel
    {
        [Key]
        public int iATMModel { get; set; }

          [MaxLength(50)]
        public string ATMModelCode { get; set; }

        [MaxLength(100)]
        public string ATMModelDesc { get; set; }
        
    }
}
