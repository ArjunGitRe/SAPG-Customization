using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Model;

namespace Tsc.Sapg.CommerceRuntime.Messages.Zatca.Send
{
    public class UpdateZatcaRequest: Request
    {
        public UpdateZatcaRequest(QrCodeModel qrCodeDetails,string transactionId)
        {
            TransactionId = transactionId;
            QrCodeDetails = qrCodeDetails;
        }
        public string TransactionId { get; set; }
        public QrCodeModel QrCodeDetails { get; set; }
    }
}
