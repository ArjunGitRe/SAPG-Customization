using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.Zatca
{
    public class GetQrCodeDataResponse:Response
    {
        public GetQrCodeDataResponse(string qrCode)
        {
            QrCode = qrCode;
        }
        public string QrCode { get; set; }
    }
}
