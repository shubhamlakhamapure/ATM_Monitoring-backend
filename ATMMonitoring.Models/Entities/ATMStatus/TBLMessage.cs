using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATMMonitoring.Models.Entities.ATMStatus
{

    [Table("tblMsgData")]
    public class TBLMessage
    {

        [Key]
        public int iATMMsg { get; set; }

        [MaxLength(15)]
        [Column(TypeName = "varchar(15)")]
        public string ATMCode { get; set; }

        [MaxLength(50)]
        [Column(TypeName = "varchar(50)")]
        public string MsgCode { get; set; }

        public DateTime MsgDateTime { get; set; }

        [Column(TypeName = "varchar(1000)")]
        public string MsgDesc { get; set; }

        public DateTime UpdateDate { get; set; }

        public int iAQPT { get; set; }
        public bool Manual_FLG { get; set; }
    }
}
