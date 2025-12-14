using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATMMonitoring.Models.Entities.ATMStatus
{
    [Table("tblAQPT")]
    public class ATMAQPT
    {

        [Key]
        public int iAQPT { get; set; }

        [MaxLength(10)]
        public string AQPT { get; set; }

        [MaxLength(10)]
        public string AQPTName { get; set; }
        public int iCountry { get; set; }
        public int iSubSys { get; set; }


        public bool IsActive { get; set; }
        public bool IsPrizmSW { get; set; }
        public bool Chk_CO_Bal { get; set; }
        public int Chk_Min_Bal { get; set; }

        public bool IsTempClose { get; set; }


    }
}
