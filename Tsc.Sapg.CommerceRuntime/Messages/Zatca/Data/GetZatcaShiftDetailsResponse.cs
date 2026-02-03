using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.Zatca.Data
{
    public class GetZatcaShiftDetailsResponse:Response
    {
        public GetZatcaShiftDetailsResponse(int statusCode)
        {
            StatusCode = statusCode;
        }
        public int StatusCode { get; set; }

    }
}
