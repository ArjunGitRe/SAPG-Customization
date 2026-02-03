using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Model.Zatca;

namespace Tsc.Sapg.CommerceRuntime.Messages.Zatca
{
    public class GetCustomerZatcaDataResponse:Response
    {
        public GetCustomerZatcaDataResponse(PagedResult<ZatcaCustomerModel> zatcaCustModel)
        {
            ZatcaCustModel = zatcaCustModel;
        }
        public PagedResult<ZatcaCustomerModel> ZatcaCustModel { get; set; }
    }
}
