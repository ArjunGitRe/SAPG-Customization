using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Model;

namespace Tsc.Sapg.CommerceRuntime.Messages.Zatca.Data
{
    public class GetZatcaDataResponse:Response
    {
        public GetZatcaDataResponse(PagedResult<QrCodeModel> qrCodeModel)
        {
            QrCodeModel = qrCodeModel;
        }
        public PagedResult<QrCodeModel> QrCodeModel { get; set; }
    }
}
