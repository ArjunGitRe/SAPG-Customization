using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.GetPhoneDetails
{
    public class GetCountryWisePhoneNumberLengthResponse:Response
    {
        public GetCountryWisePhoneNumberLengthResponse(int mobileNumberLength)
        {
            this.MobileNumberLength = mobileNumberLength;
        }
        public int MobileNumberLength { get; set; }

    }
}
