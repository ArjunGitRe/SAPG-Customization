using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace TSC.CommerceExtensions
{
    public static class SalesTransactionLoyaltyCustomerExtension
    {
        public static bool CheckLoyaltyCustomerDiscountApplied(this SalesTransaction salesTransaction)
        {
            CommerceProperty discountUsedExtesion = salesTransaction.ExtensionProperties.SingleOrDefault(p => p.Key == "TSCLOYALTYDISCOUNTUSED");
            if(discountUsedExtesion == null)
            {
                return false;
            }
            else
            {
                if(discountUsedExtesion.Value.IntegerValue == 1)
                {
                    return true;
                }
            }
            return false;
        }

        public static bool CheckLoyaltyDiscountIsForInternationalCustomer(this SalesTransaction salesTransaction)
        {
            CommerceProperty discountUsedExtesion = salesTransaction.ExtensionProperties.SingleOrDefault(p => p.Key == "TSCLOYALTYINTERNATIONALDISCOUNTUSED");
            if(discountUsedExtesion == null)
            {
                return false;
            }
            else
            {
                if(discountUsedExtesion.Value.IntegerValue == 1)
                {
                    return true;
                }
            }
            return false;
        }

        public static string GetLoyaltyDiscountOtp(this SalesTransaction salesTransaction)
        {
            CommerceProperty discountUsedExtesion = salesTransaction.ExtensionProperties.SingleOrDefault(p => p.Key == "TSCLOYALTYDISCOUNTOTP");
            if (discountUsedExtesion == null)
            {
                return "";
            }
            else
            {
                return discountUsedExtesion.Value.StringValue;
            }
        }

    }
}
