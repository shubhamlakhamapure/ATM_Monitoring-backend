using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATMMonitoring.Models.Entities.ATMStatus
{

    [Table("tblCategory")]
    public class ATMCategory
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int iCategory { get; set; }

        [MaxLength(10)]
        public string? CategoryCode { get; set; }

        [MaxLength(50)]
        public string? CategoryDesc { get; set; }

        public int? TicketPeriod { get; set; }

        public bool Active { get; set; }

        public bool IsBreakDown { get; set; }

        public bool IsDisplay { get; set; }
    }
}
