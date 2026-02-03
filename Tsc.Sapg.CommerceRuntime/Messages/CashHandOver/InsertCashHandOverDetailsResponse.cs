using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace TSC.CashHandOver.CRT.Messages.CashHandOver
{
    public class InsertCashHandOverDetailsResponse : Response
    {
        public InsertCashHandOverDetailsResponse(string status, string message)
        {
            Status = status;
            Message = message;
        }

        public string Message { get; set; }
        public string Status { get; set; }



    }
}
