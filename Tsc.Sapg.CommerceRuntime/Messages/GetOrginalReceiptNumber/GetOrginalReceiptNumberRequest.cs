using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.GetOrginalReceiptNumber
{
    public class GetOrginalReceiptNumberRequest:Request
    {
        public GetOrginalReceiptNumberRequest(string returnTransId)
        {
            this.ReturnTransId = returnTransId;     
        }
        public string ReturnTransId { get; set; }
    }
}
