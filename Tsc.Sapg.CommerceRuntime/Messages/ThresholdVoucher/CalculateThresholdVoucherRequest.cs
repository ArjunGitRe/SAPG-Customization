using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.ThresholdVoucher
{
    public class CalculateThresholdVoucherRequest: Request
    {
        public CalculateThresholdVoucherRequest(string transactionId, SalesTransaction salesTransaction)
        {
            this.TransactionId = transactionId;
            this.SalesTransaction = salesTransaction;
        }

        public string TransactionId { get; set; }

        public SalesTransaction SalesTransaction { get; set; }


    }
}
