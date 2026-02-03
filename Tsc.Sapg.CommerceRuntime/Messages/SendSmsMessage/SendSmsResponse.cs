using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.SendSmsMessage
{
    public class SendSmsResponse : Response
    {
        public SendSmsResponse(string response, bool success)
        {
            Response = response;
            Success = success;
        }
        public string Response { get; set; }
        public bool Success { get; set; }

    }
}
