using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Model.ExternalApp;

namespace Tsc.Sapg.CommerceRuntime.Messages.LoyaltyPaymentOtp.ExternalApp
{
    public class SearchLoyaltyPaymentOtpRequest: Request
    {
        public SearchLoyaltyPaymentOtpRequest(DataTableModel searchSettings)
        {
            this.SearchSettings = searchSettings;
        }

        public DataTableModel SearchSettings { get; set; }

    }
}
