using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.Zatca
{
    public class GetQrCodeDataRequest:Request
    {
        public GetQrCodeDataRequest(string transactionId)
        {
            TransactionId = transactionId;
        }
        public string TransactionId { get; set; }
    }
}
