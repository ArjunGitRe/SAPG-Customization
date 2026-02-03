using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Model;

namespace Tsc.Sapg.CommerceRuntime.Messages.GetSmsSettingMessage
{
    public class GetSmsSettingsDataResponse : Response
    {
        public GetSmsSettingsDataResponse(SmsSettings smsSettings)
        {
            SmsSettings = smsSettings;
        }
        public SmsSettings SmsSettings { get; set; }
    }
}
