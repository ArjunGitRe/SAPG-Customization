using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace TSC.CommerceExtensions
{
    public static class SalesLineExtensions
    {
        private const string LineValidForVoucherString = "TSCLINEVALIDFORVOUCHER";

        public static string GetInventBatch(this SalesLine salesLine)
        {
            string batchId = "";
            object batchIdObj = salesLine.GetProperty("TSCINVENTBATCHID");
            if (batchIdObj != null)
            {
                batchId = batchIdObj.ToString();
            }
            batchId = ReplaceGSNSpecialCharacter(batchId);
            return batchId;
        }

        public static string ReplaceGSNSpecialCharacter(string input)
        {
            return input.Replace("\u001d", "");
        }

        public static void SetIsValidForThresholdVoucher(this SalesLine salesLine, bool validForVoucher)
        {
           salesLine.SetProperty(LineValidForVoucherString, validForVoucher);
        }

        public static bool GetIsValidForThresholdVoucher(this SalesLine salesLine)
        {
            object isValidObj = salesLine.GetProperty(LineValidForVoucherString);
            if(isValidObj == null)
            {
                return false;
            }
            return (bool)isValidObj;
        }


    }
}
