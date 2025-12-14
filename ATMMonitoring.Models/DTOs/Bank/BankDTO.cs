
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATMMonitoring.Models.DTOs.Bank
{
    public class BankDTO
    {
        public IEnumerable<BankVm> BankList { get; set; }

        public BankVm CreateUpdateBankVm { get; set; }
    }
}
