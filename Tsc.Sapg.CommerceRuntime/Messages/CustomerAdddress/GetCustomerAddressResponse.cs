using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Model;

namespace Tsc.Sapg.CommerceRuntime.Messages.CustomerAdddress
{
    public class GetCustomerAddressResponse:Response
    {
        public GetCustomerAddressResponse(PagedResult<CustomerAddressModel> customerAddress)
        {
            this.CustomerAddress = customerAddress;
        }
        public PagedResult<CustomerAddressModel> CustomerAddress { get; set; }
    }
}
