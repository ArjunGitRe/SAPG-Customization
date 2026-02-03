using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace TSC.CommerceExtensions
{
    public static class SalesTransactionVoucherExtension
    {
        public static void SetIsValidForThresholdVoucher(this SalesTransaction salesOrder, bool hasVoucher)
        {
            salesOrder.SetProperty(SalesOrderExtension.TransactionHasVoucherString, hasVoucher);
            salesOrder.AttributeValues.Add(new AttributeBooleanValue { Name = SalesOrderExtension.TransactionHasVoucherString, Value = hasVoucher });
        }

        public static bool GetIsValidForThresholdVoucher(this SalesTransaction salesOrder)
        {
            object hasVoucherObj = salesOrder.GetProperty(SalesOrderExtension.TransactionHasVoucherString);
            if (hasVoucherObj == null)
            {
                return false;
            }
            return (bool)hasVoucherObj;
        }

        public static void SetThresholdVoucherValue(this SalesTransaction salesOrder, decimal value)
        {
            salesOrder.SetProperty(SalesOrderExtension.TransactionVoucherValueString, value);
        }

        public static decimal GetThresholdVoucherValue(this SalesTransaction salesOrder)
        {
            object voucherValueObj = salesOrder.GetProperty(SalesOrderExtension.TransactionVoucherValueString);
            if (voucherValueObj == null)
            {
                return 0;
            }
            return (decimal)voucherValueObj;
        }
    }
}
