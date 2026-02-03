using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.Data;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Messages.CustomerAdddress;
using Tsc.Sapg.CommerceRuntime.Messages.GetA4Header;
using Tsc.Sapg.CommerceRuntime.Messages.GetPhoneNumber;
using Tsc.Sapg.CommerceRuntime.Messages.LoyaltyCustomerDiscount;
using Tsc.Sapg.CommerceRuntime.Messages.StoreTradeLicense;

namespace Tsc.Sapg.CommerceRuntime.Services
{
    public class A4HeaderService : IRequestHandlerAsync
    {
        public IEnumerable<Type> SupportedRequestTypes
        {
            get
            {
                return new[]
                {
                    typeof(GetA4HeaderRequest)
    

                };
            }
        }
        public async Task<Response> Execute(Request request)
        {
            if (request == null)
            {
                throw new ArgumentNullException("request");
            }
            else if (request is GetA4HeaderRequest getA4HeaderRequest)
            {
                string operatingUnitAddress = getA4HeaderRequest.RequestContext.GetOrgUnit().OrgUnitFullAddress;
                GetStoreTradeLiscenceRequest req = new GetStoreTradeLiscenceRequest(getA4HeaderRequest.StoreId);
                GetStoreTradeLiscenceResponse res = await request.RequestContext.ExecuteAsync<GetStoreTradeLiscenceResponse>(req).ConfigureAwait(false);
               List<string>header= new List<string>();
                header.Add(res.StoreTradeLiscence.ToString());
                header.Add(operatingUnitAddress);
                return new GetA4HeaderResponse(header);
            }
            else
            {
                return new GetA4HeaderResponse(null);
            }

        }
    }
}
