using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace TSC.CashHandOver.CRT.DataModel
{
    public class CashHandOverLines
    {

        public CashHandOverLines()
        {
            //Denomination = new CashDenominations();
        }

        public string CashHandOverID { get; set; }
        public int Channel { get; set; }
        public int LineNum { get; set; }
        public decimal AmountTendered { get; set; }
        public decimal Denomination { get; set; }
        public int DenominationQty { get; set; }
        public string DataAreaId { get; set; }
        public string Store { get; set; }




    }
}
