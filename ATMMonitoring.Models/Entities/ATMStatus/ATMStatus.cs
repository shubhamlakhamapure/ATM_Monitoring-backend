using ATMMonitoring.Models.Entities.ATMStatuss;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; 

namespace ATMMonitoring.Models.Entities.ATMStatus
{

    [Table("tblStatus")]
    public class ATMStatus
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int iStatus { get; set; } // Primary Key

        [Required]
        [StringLength(15)]
       
        public string StatusCode { get; set; }

        //[ForeignKey("ATMStatus_Parent")]
        public int? iStatus_Parent { get; set; }  //FK-SELF

        //public virtual ATMStatus ATMStatus_Parent { get; set; }

       // [ForeignKey("ATMStatus_CRM")]
        public int? iStatus_CRM { get; set; }  //FK-SELF

       
        //public virtual ATMStatus ATMStatus_CRM { get; set; }



        [Required]
        [ForeignKey("DeviceType")]
        public int iDeviceType { get; set; }  //FK-tblDevice
        public ATMDeviceType? DeviceType { get; set; }
        
        [Required]
        public int iATMModel { get; set; }

        [StringLength(500)]
       
        public string StatusDesc { get; set; } 

        [StringLength(500)]
        public string StatusReason { get; set; } 

        [Required]
        [ForeignKey("TicketStatus")]
        public int iTicketStatus { get; set; } //FK

        public ATMTicketStatus? TicketStatus { get; set; }

        [Required]
        [ForeignKey("Category")]
        public int iCategory { get; set; } //FK
        public ATMCategory? Category { get; set; }

        [Required]
        [ForeignKey("Severity")]
        public int iSeverity { get; set; } //FK

        public ATMSeverity Severity { get; set; }

        [Required]
        public bool IsDownTime { get; set; }

        [Required]
        public DateTime UpdateDate { get; set; } 

        [Required]
        public bool Active { get; set; } 

        [Required]
        public int CreateTicket { get; set; } 

        [Required]
        public bool IsBreakDown { get; set; } 

        [Required]
        public bool CheckCassette { get; set; } 


        [Required]
        [ForeignKey("StatusGroup")]

        public byte? iStatusGroup { get; set; }  //FK
        public ATMStatusGroup? StatusGroup { get; set; }

        public bool? IsDispatch { get; set; } 
    }

}
