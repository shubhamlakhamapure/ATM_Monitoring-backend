using ATMMonitoring.Models.Entities.ATMStatuss;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ATMMonitoring.Models.Entities.ATMStatus
{

    [Table("tblTicketEngine")]
    public class ATMTicketEngine
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int iCode { get; set; } // Primary Key, Identity

        [Required]
        [ForeignKey("DeviceType")]
        public int iDeviceType { get; set; }

        public virtual ATMDeviceType? DeviceType { get; set; }
        [Required]
        public int iAQPT { get; set; }

        // FK to tblStatus
        [Required]
        [ForeignKey("StatusIncoming")]
        public int iStatus_Incoming { get; set; }
        public virtual ATMStatus? StatusIncoming { get; set; } // Navigation Property

        // Self-referencing to iStatus_Incoming
        
        public string? iStatus_Check { get; set; }

     
        public string? iStatus_Open { get; set; }

        public string? iStatus_Close { get; set; } 

        [Required]
        public bool Active { get; set; }

        [Required]
        public bool IsATMTXN { get; set; }
    }

}
