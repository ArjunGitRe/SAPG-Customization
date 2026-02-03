using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.PlanetIntegrationDetails
{
    public class GetAuthenticationDetailsPlanetIntegrationRequest:Request
    {
        public GetAuthenticationDetailsPlanetIntegrationRequest(string terminalId)
        {
            this.TerminalId = terminalId;
        }
        public string TerminalId { get; set; }
    }
}
