using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.Zatca.Send
{
    public class SendZatcaRequest:Request
    {
        public SendZatcaRequest(string transactionId, SalesTransaction salesTransaction)
        {
            TransactionId = transactionId;
            SalesTransaction = salesTransaction;
        }
        public string TransactionId { get; set; }
        public SalesTransaction SalesTransaction { get; set; }
    }
}
