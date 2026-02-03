using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.Zatca
{
    public class GetOrginalReceiptIdDataRequest:Request
    {
        public GetOrginalReceiptIdDataRequest(string returnTransId)
        {
            this.ReturnTransId = returnTransId;
        }
        public string ReturnTransId { get; set; }
    }
}
