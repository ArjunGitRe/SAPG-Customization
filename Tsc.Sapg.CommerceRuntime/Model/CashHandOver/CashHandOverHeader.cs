using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace TSC.CashHandOver.CRT.DataModel
{
    public class CashHandOverHeader
    {

        public CashHandOverHeader()
        {
            DenominationLines = new List<CashHandOverLines>();



        }
        public string Terminal { get; set; }
        public DateTime BusinessDate { get; set; }
        //public string Channel { get; set; }
        public string Staff { get; set; }
        public string Currency { get; set; }
        public string Store { get; set; }
        public DateTime TransDate { get; set; }
        public DateTime TransTime { get; set; }
        public string Shift { get; set; }
        public DateTime ShiftDate { get; set; }
        public string PosCurrency { get; set; }
        public decimal AmountTendered { get; set; }
        public string CashierOut { get; set; }
        public string CashierIn { get; set; }
        public string Tendertype { get; set; }
        public string Remarks { get; set; }
        public string Dataareaid { get; set; }

        public List<CashHandOverLines> DenominationLines { get; set; }
    }
}
