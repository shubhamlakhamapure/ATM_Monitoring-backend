using ATMMonitoring.Models.Entities.ATMStatuss;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATMMonitoring.Models.Entities.ATMStatus

{
    [Table("tblATMs")]
    public class ATMs
    {
        [Key]
        public int iDevice { get; set; }

        [MaxLength(20)]
        public string DeviceCode { get; set; }

        [MaxLength(100)]
        public string DeviceDesc { get; set; }

        [ForeignKey("ATMDeviceType")]
        public int iDeviceType { get; set; } //FK

        public virtual ATMDeviceType ATMDeviceType { get; set; }

        [ForeignKey("ATMModel")]
        public int iATMModel { get; set; }

        public virtual ATMModel ATMModel { get; set; }

        [ForeignKey("ATMAQPT")]
        public int iAQPT { get; set; }

        public virtual ATMAQPT ATMAQPT { get; set; }


        public DateTime? InstallDate { get; set; }
        public DateTime? LiveDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool? IsBranch { get; set; }
        public bool Cass1 { get; set; }
        public bool Cass2 { get; set; }
        public bool Cass3 { get; set; }
        public bool Cass4 { get; set; }
        public bool Cass5 { get; set; }
        public bool Cass6 { get; set; }
        public bool IsAutoUpdated { get; set; }
        public int AddedBy { get; set; }
        public bool Active { get; set; }
        public int? iCity { get; set; } //CHECK FK?
        public int? iCashFillMethod { get; set; } //CHECK FK?
        public int iFillFreq { get; set; } //CHECK FK?
        public decimal BufferValue { get; set; }
        public int? iCIT { get; set; } //CHECK FK?
        public bool IsPDM { get; set; }
        public short Cass1_Deno { get; set; }
        public short Cass2_Deno { get; set; }
        public short Cass3_Deno { get; set; }
        public short Cass4_Deno { get; set; }
        public short Cass5_Deno { get; set; }
        public short Cass6_Deno { get; set; }
        public byte Cass1_Cass { get; set; }
        public byte Cass2_Cass { get; set; }
        public byte Cass3_Cass { get; set; }
        public byte Cass4_Cass { get; set; }
        public byte Cass5_Cass { get; set; }
        public byte Cass6_Cass { get; set; }
        public bool ChkForPostATM { get; set; }
        public DateTime? MigrationTime { get; set; }
        public bool IsVIP { get; set; }
        public int? iError { get; set; }
        public byte iNTA { get; set; }
        public bool IsBNA { get; set; }
        public byte? iSiteType { get; set; }
        public bool? IsOnSite { get; set; }
        public int? IsCRM { get; set; }
        public bool IsDispatch { get; set; }
        public bool IsPresident { get; set; }

        [MaxLength(20)]
        public string? StartTime { get; set; }

        [MaxLength(20)]
        public string? EndTime { get; set; }

        [MaxLength(20)]
        public string? Model { get; set; }

        public bool? IsCorporate { get; set; }
    }
}
