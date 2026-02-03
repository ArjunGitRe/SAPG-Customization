using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.Zatca
{
    public class GetOrginalReceiptIdDataResponse:Response
    {
        public GetOrginalReceiptIdDataResponse(string originalReceiptId)
        {
            this.OriginalReceiptId = originalReceiptId;
        }
        public string OriginalReceiptId { get; set; }
    }
}
