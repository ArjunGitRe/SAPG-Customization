using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using TSC.CashHandOver.CRT.DataModel;

namespace TSC.CashHandOver.CRT.Messages.CashHandOver
{
    public class InsertCashHandOverDetailsRequest : Request
    {
        public InsertCashHandOverDetailsRequest(CashHandOverHeader cashHandOverDetails)
        {
            HandOverDetails = cashHandOverDetails;
        }

        public CashHandOverHeader HandOverDetails { get; set; }

    }
}
