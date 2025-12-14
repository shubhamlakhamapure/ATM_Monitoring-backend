using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ATMMonitoring.Models.Entities.ATMStatus
{

    [Table("tblSeverity")]
    public class ATMSeverity
    {
        [Key]
        public int iSeverity { get; set; }

        [MaxLength(50)]
        public string? SeverityDesc { get; set; }
    }
}
