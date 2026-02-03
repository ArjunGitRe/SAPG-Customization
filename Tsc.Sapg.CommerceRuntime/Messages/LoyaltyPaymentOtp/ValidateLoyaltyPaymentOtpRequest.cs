using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.LoyaltyPaymentOtp
{
    public class ValidateLoyaltyPaymentOtpRequest : Request
    {
        public ValidateLoyaltyPaymentOtpRequest(string customerId, string otp, string transactionId, string loyaltyCardId, decimal amountPaid)
        {
            this.TransactionId = transactionId;
            this.LoyaltyCardId = loyaltyCardId;
            this.AmountPaid = amountPaid;
            CustomerId = customerId;
            OTP = otp;
        }
        public string CustomerId { get; set; }

        public string OTP { get; set; }

        public string TransactionId { get; set; }

        public string LoyaltyCardId { get; set; }

        public decimal AmountPaid { get; set; }
    }
}
