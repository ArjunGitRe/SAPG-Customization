using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.GetPhoneDetails
{
    public class GetCountryWisePhoneNumberLengthRequest:Request
    {
        public GetCountryWisePhoneNumberLengthRequest(int prefix,string languageId)
        {
            this.Prefix = prefix;
            this.LanguageId = languageId;
        }
        public int Prefix { get; set; }
        public string LanguageId { get; set; }
    }
}
