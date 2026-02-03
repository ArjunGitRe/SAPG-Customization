using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Model;

namespace Tsc.Sapg.CommerceRuntime.Messages.CustomerExtension
{
    public class CreateOrUpdateCustomerAdditionalInformationRequest: Request
    {
        public CreateOrUpdateCustomerAdditionalInformationRequest(CustomerAdditionalInfomation additionalInfo)
        {
            this.AdditionalInformaiton = additionalInfo;
        }

        public CustomerAdditionalInfomation AdditionalInformaiton;

    }
}
