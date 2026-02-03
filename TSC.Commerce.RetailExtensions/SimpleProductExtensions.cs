using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace TSC.CommerceExtensions
{
    public static class SimpleProductExtensions
    {
        public static bool GetBatchEnabled(this SimpleProduct product)
        {
            bool batchEnabled = false;
            object batchEnabledObj = product.GetProperty("TSCINVENTBATCHENABLED");
            if (batchEnabledObj != null)
            {
                batchEnabled = (bool)batchEnabledObj;
            }
            return batchEnabled;
        }

        public static void SetBatchEnabled(this SimpleProduct product, int batchEnabled)
        {
            product.SetProperty("TSCINVENTBATCHENABLED", batchEnabled);
        }

    }
}
