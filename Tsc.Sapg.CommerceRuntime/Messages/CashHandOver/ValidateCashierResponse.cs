using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace TSC.CashHandOver.CRT.Messages.CashHandOver
{
    public class ValidateCashierResponse : Response
    {

        public ValidateCashierResponse(bool status, string message)
        {
            Status = status;
            Message = message;

        }

        public bool Status { get; set; }

        public string Message { get; set; }




    }
}
