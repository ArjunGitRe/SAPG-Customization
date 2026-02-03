using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Model;

namespace Tsc.Sapg.CommerceRuntime.Messages.CustomerExtension
{
    public class UpdateCustomerAdditionalInformationDataRequest:Request
    {
        public UpdateCustomerAdditionalInformationDataRequest(CustomerAdditionalInfomation customerAdditionalInfomation)
        {
            this.CustomerAdditionalInfomation = customerAdditionalInfomation;
        }
        public CustomerAdditionalInfomation CustomerAdditionalInfomation { get; set; }
    }
}
