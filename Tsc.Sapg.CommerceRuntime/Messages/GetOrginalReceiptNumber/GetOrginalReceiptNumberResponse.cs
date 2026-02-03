using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.GetOrginalReceiptNumber
{
    public class GetOrginalReceiptNumberResponse:Response
    {
        public GetOrginalReceiptNumberResponse(string receiptId)
        {
            this.ReceiptId = receiptId;
        }
        public string ReceiptId { get; set; }
    }
}
