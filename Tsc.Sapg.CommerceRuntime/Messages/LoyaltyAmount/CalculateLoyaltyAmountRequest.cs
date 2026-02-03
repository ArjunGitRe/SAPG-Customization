using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.LoyaltyAmount
{
    public class CalculateLoyaltyAmountRequest:Request
    {

        public CalculateLoyaltyAmountRequest(string loyaltyCardId, decimal availabaleBalance, string rewardPointId)
        {
            this.LoyaltyCardId = loyaltyCardId;
            this.AvailableBalance = availabaleBalance;
            this.RewardPointId = rewardPointId;
        }
        public string LoyaltyCardId { get; set; }
        public decimal AvailableBalance { get; set; }
        public string RewardPointId { get; set; }
    }
  
}
