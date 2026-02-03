using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.PhonePrefix
{
    public class GetMobileNumberCountryCodesRequest:Request
    {
        public GetMobileNumberCountryCodesRequest(string languageId) {
            this.LanguageId = languageId;
        }
        public string LanguageId { get; set; }
    }
}
