using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Model
{
    public class ValidateLoyaltyPaymentOtp
    {
       
        public string TransactionId { get; set; }

        public string CustomerId { get; set; }

        public string LoyaltyCardId { get; set; }

        public decimal AmountPaid { get; set; }

        public string Otp { get; set; }
    }
}
