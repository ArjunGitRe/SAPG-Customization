using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Model;
using Tsc.Sapg.CommerceRuntime.Model.Zatca;

namespace Tsc.Sapg.CommerceRuntime.Messages.Zatca
{
    public class SaveQrCodeDataRequest:Request
    {
        public SaveQrCodeDataRequest(QrCodeModel qrCode)
        {
            QrCode = qrCode;
        }
        public QrCodeModel QrCode { get; set; }


    }
}
