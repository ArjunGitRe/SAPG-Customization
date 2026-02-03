using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.GetA4Header
{
    public class GetA4HeaderResponse:Response
    {
        public GetA4HeaderResponse(List<string> header)
        {
            this.Header = header;
        }
        public List<string> Header { get; set; }

    }
}
