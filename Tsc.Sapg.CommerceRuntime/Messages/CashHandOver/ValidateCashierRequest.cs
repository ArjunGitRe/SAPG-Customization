using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace TSC.CashHandOver.CRT.Messages.CashHandOver
{
    public class ValidateCashierRequest : Request
    {
        public ValidateCashierRequest(string cashierIn, string cashierOut)
        {
            CashierIn = cashierIn;
            CashierOut = cashierOut;
        }

        public string CashierIn { get; private set; }
        public string CashierOut { get; private set; }
    }
}
