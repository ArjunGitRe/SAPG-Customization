using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.Report
{
    public class CustomerCountryResponse:Response
    {
        public CustomerCountryResponse(string country)
        {
            this.Country = country;
        }

        public string Country { get; set; }
    }
}
