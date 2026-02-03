using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.Store
{
    public class GetAffiliationDataResponse:Response
    {
        public GetAffiliationDataResponse(PagedResult<Affiliation> affiliation)
        {
                this.Affiliation = affiliation; 
        }
        public PagedResult<Affiliation> Affiliation { get; set; }
    }
}
