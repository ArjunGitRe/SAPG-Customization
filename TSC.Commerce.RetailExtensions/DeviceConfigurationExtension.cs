using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace TSC.CommerceExtensions
{
    public static class DeviceConfigurationExtension
    {
        private const string VoucherEnabledString = "TSCVOUCHERENABLED";

        public static void SetIsVoucherEnabled(this DeviceConfiguration deviceConfiguration, bool enabled)
        {
            deviceConfiguration.SetProperty(VoucherEnabledString, enabled);
        }

        public static bool GetIsVoucherEnabled(this DeviceConfiguration deviceConfiguration)
        {
            object voucherEnabledObj =  deviceConfiguration.GetProperty(VoucherEnabledString);
            if(voucherEnabledObj == null)
            {
                return false;
            }
            return (bool)voucherEnabledObj;
        }
    }
}
