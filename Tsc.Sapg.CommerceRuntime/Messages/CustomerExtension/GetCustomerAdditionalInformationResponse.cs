using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Model;

namespace Tsc.Sapg.CommerceRuntime.Messages.CustomerExtension
{
    public class GetCustomerAdditionalInformationResponse:Response
    {
        public GetCustomerAdditionalInformationResponse(CustomerAdditionalInfomation custAdditionalInfo)
        {
            this.CustAdditionalInfo = custAdditionalInfo;   
        }
        public CustomerAdditionalInfomation CustAdditionalInfo { get; set; }
    }
}
