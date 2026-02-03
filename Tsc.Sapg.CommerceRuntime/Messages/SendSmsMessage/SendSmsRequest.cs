using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Model;

namespace Tsc.Sapg.CommerceRuntime.Messages.SendSmsMessage
{
    public class SendSmsRequest : Request
    {
        public SendSmsRequest(SmsSettings smsSettings, string content, string mobile)
        {
            SmsSettings = smsSettings;
            Content = content;
            Mobile = mobile;
        }
        public SmsSettings SmsSettings { get; set; }
        public string Content { get; set; }
        public string Mobile { get; set; }

    }
}
