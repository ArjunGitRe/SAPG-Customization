using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Model.ExternalApp;

namespace Tsc.Sapg.CommerceRuntime.Messages.Customer.ExternalApp
{
    public class SearchLoyaltyCustomerDiscountOtpRequest:Request
    {
        public SearchLoyaltyCustomerDiscountOtpRequest(DataTableModel searchSettings)
        {
            this.SearchSettings = searchSettings;
        }

        public DataTableModel SearchSettings { get; set; }

    }
}
