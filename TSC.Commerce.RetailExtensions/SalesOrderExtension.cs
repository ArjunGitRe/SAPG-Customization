using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace TSC.CommerceExtensions
{
    public static class SalesOrderExtension
    {
        public const string TransactionHasVoucherString = "TSCTRANSACTIONHASVOUCHER";
        public const string TransactionVoucherValueString = "TSCTHRESHOLDVOUCHERVALUE";
        public const string TransactionVoucherValidityString = "TSCTHRESHOLDVOUCHERVALIDITY";
        public const string TransactionVoucherNumberString = "TSCTHRESHOLDVOUCHERNUMBER";

        public static void SetIsValidForThresholdVoucher(this SalesOrder salesOrder, bool hasVoucher)
        {
            salesOrder.SetProperty(TransactionHasVoucherString, hasVoucher);
        }

        public static bool GetIsValidForThresholdVoucher(this SalesOrder salesOrder)
        {
            object hasVoucherObj = salesOrder.GetProperty(TransactionHasVoucherString);
            if (hasVoucherObj == null)
            {
                return false;
            }
            return (bool)hasVoucherObj;
        }

        public static void SetThresholdVoucherValue(this SalesOrder salesOrder, decimal value)
        {
            salesOrder.SetProperty(TransactionVoucherValueString, value);
        }

        public static decimal GetThresholdVoucherValue(this SalesOrder salesOrder)
        {
            object voucherValueObj = salesOrder.GetProperty(TransactionVoucherValueString);
            if (voucherValueObj == null)
            {
                return 0;
            }
            return (decimal)voucherValueObj;
        }

        public static void SetThresholdVoucherValidity(this SalesOrder salesOrder, DateTime value)
        {
            salesOrder.SetProperty(TransactionVoucherValidityString, value);
        }

        public static DateTime GetThresholdVoucherValidity(this SalesOrder salesOrder)
        {
            object voucherValueObj = salesOrder.GetProperty(TransactionVoucherValidityString);
            if (voucherValueObj == null)
            {
                return DateTime.ParseExact("1900-01-01", "yyyy-MM-dd", CultureInfo.InvariantCulture);
            }
            return (DateTime)voucherValueObj;
        }

        public static void SetThresholdVoucherNumber(this SalesOrder salesOrder, string value)
        {
            salesOrder.SetProperty(TransactionVoucherNumberString, value);
        }

        public static string GetThresholdVoucherNumber(this SalesOrder salesOrder)
        {
            object voucherNumberObj = salesOrder.GetProperty(TransactionVoucherNumberString);
            if (voucherNumberObj == null)
            {
                return "";
            }
            return (string)voucherNumberObj;
        }


    }
}
