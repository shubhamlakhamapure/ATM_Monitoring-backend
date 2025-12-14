using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATMMonitoring.Models.Entities.ATMStatus
{
    public class ATMStatusGroup
    {
        [Key]
        public byte iStatusGroup{ get; set; }

        [StringLength(5)]
        public string StatusGroupCode { get; set; }

        [StringLength(15)]
        public string StatusGroupDesc { get; set; }
    }
}
