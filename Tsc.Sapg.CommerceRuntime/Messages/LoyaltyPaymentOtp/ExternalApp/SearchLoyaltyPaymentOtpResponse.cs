using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.Serialization;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.LoyaltyPaymentOtp.ExternalApp
{
    [DataContract]
    public class SearchLoyaltyPaymentOtpResponse: Response
    {
        public SearchLoyaltyPaymentOtpResponse(Collection<Model.LoyaltyPaymentOtp> loyaltyPaymentOtps, int totalRecords)
        {
            this.LoyaltyPaymentOtps = loyaltyPaymentOtps;
            this.TotalRecords = totalRecords;
        }

        [DataMember]
        public Collection<Model.LoyaltyPaymentOtp> LoyaltyPaymentOtps { get; set; }

        [DataMember]
        public int TotalRecords { get; set; }

    }
}
