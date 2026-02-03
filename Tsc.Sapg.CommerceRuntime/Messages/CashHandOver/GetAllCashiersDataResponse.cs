using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using TSC.CashHandOver.CRT.DataModel;

namespace TSC.CashHandOver.CRT.Messages.CashHandOver
{
    public class GetAllCashiersDataResponse : Response
    {

        public GetAllCashiersDataResponse(IEnumerable<Cashier> cashiers)
        {
            Cashiers = cashiers;
        }


        public IEnumerable<Cashier> Cashiers { get; private set; }
    }
}
