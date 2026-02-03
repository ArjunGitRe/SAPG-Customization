using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace TSC.CommerceExtensions
{
    public static class DeviceConfigurationExtensions
    {
        public static readonly string SellerNameProperty = "TSCZATCASELLERNAME";

        public static string GetZatcaSellerName(this DeviceConfiguration configuration)
        {
            string zatcaSellerName = "";
            object zatcaSellerNameObj = configuration.GetProperty(SellerNameProperty);
            if (zatcaSellerNameObj != null)
            {
                zatcaSellerName = zatcaSellerNameObj.ToString();
            }
            return zatcaSellerName;
        }

        public static void SetZatcaSellerName(this DeviceConfiguration configuration, string sellerName)
        {
            configuration.SetProperty(SellerNameProperty, sellerName);
        }
    }
}
