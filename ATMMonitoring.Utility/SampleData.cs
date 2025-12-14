using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SSETech.ATMMon.Models;
using SSETech.ATMMon.Models.ViewModels.AuthViewModels;


namespace SSETech.ATMMon.Utility
{
    public static class SampleData
    {


        //public static List<TBLMessageVm> GetMessageData(int pageNo, int PageSize)
        //{

        //    List<TBLMessageVm> list = new();
        //    for (int i = 0; i < 100; i++)
        //    {
        //        var vm = new TBLMessageVm // Create a new instance inside the loop
        //        {
        //            iATMMsg = i + 1,
        //            iAQPT = 1 * i,
        //            UpdateDate = DateTime.Now.AddDays(i + 1),
        //            MsgDateTime = DateTime.Now.AddDays(i + 1),
        //            ATMCode = $"Code{i + 3}",
        //            Manual_FLG = i % 2 == 0, // No need for ternary operator
        //            MsgDesc = $"Code{i + 1}",
        //            MsgCode = $"mSGCode{i + 1}"
        //        };

        //        list.Add(vm);
        //    }

        //    int excludedCount = (pageNo * PageSize) - PageSize;

        //    return list.Skip(excludedCount).Take(PageSize).ToList();

        //}

        //public static List<ATMsVm> GetSampleATMsData()
        //{
        //    List<ATMsVm> atmlist = new();
        //    //return new List<ATMsVm>
        //    //{
        //    //    new ATMsVm
        //    //    {
        //    //        iDevice = 1,
        //    //        DeviceCode = "ATM001",
        //    //        DeviceDesc = "Main Branch ATM",
        //    //        iDeviceType = 1,
        //    //        ATMDeviceType = new ATMDeviceType { DeviceTypeCode = "Bank ATM" },
        //    //        iATMModel = 2,
        //    //        ATMModel = new ATMModel { ATMModelCode = "Model X" },
        //    //        iAQPT = 3,
        //    //        ATMAQPT = new ATMAQPT { AQPTName = "AQPT-01" },
        //    //        InstallDate = DateTime.Now.AddYears(-2),
        //    //        LiveDate = DateTime.Now.AddYears(-1),
        //    //        Active = true
        //    //    },
        //    //    new ATMsVm
        //    //    {
        //    //        iDevice = 2,
        //    //        DeviceCode = "ATM002",
        //    //        DeviceDesc = "City Center ATM",
        //    //        iDeviceType = 2,
        //    //        ATMDeviceType = new ATMDeviceType { DeviceTypeCode = "Retail ATM" },
        //    //        iATMModel = 3,
        //    //        ATMModel = new ATMModel { ATMModelCode = "Model Y" },
        //    //        iAQPT = 4,
        //    //        ATMAQPT = new ATMAQPT { AQPTName = "AQPT-02" },
        //    //        InstallDate = DateTime.Now.AddYears(-3),
        //    //        LiveDate = DateTime.Now.AddYears(-2),
        //    //        Active = false
        //    //    }
        //    // };

        //    for (int i = 1; i < 100; i++)
        //    {
        //        var atms = new ATMsVm
        //        {
        //            iDevice = i,
        //            DeviceCode = $"ATM00{i}",
        //            DeviceDesc = "City Center ATM",
        //            iDeviceType = i,
        //            ATMDeviceType = new ATMDeviceTypeVm { DeviceTypeCode = $"Retail ATM{i}" },
        //            iATMModel = 3,
        //            ATMModel = new ATMModelVm { ATMModelCode = "Model Y" },
        //            iAQPT = 4,
        //            ATMAQPT = new ATMAQPT { AQPTName = $"AQPT-0{i}" },
        //            InstallDate = DateTime.Now.AddYears(-i),
        //            LiveDate = DateTime.Now.AddYears(-i + 1),
        //            Active = false
        //        };

        //        atmlist.Add(atms);
        //    }

        //    return atmlist;
        //}

    }
}
