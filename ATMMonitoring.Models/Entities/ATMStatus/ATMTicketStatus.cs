using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATMMonitoring.Models.Entities.ATMStatus
{
    public class ATMTicketStatus
    {

        [Key]
        public int iTicketStatus { get; set; }

        [StringLength(10)]
        public string? TicketStatusCode { get; set; }

        [StringLength(50)]
        public string? TicketStatusDesc { get; set; }

    }
}
