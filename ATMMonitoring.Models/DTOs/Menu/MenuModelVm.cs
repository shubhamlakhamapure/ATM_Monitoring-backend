using ATMMonitoring.Models.Entities.Menu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATMMonitoring.Models.DTOs.Menu
{
    public class MenuModelVm
    {
        public ATMMonitoring.Models.Entities.Menu.Menu Menu { get; set; }
        public List<MenuModelVm> SubMenus { get; set; } = new List<MenuModelVm>();
    }
}
