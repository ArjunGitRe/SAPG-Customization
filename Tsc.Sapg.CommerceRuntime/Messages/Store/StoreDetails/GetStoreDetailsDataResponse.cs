using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Model.Zatca;

namespace Tsc.Sapg.CommerceRuntime.Messages.Store
{
    public class GetStoreDetailsDataResponse:Response
    {
        public GetStoreDetailsDataResponse(PagedResult<StoreInfoModel>storeDetails)
        {
            StoreDetails = storeDetails;
        }
        public PagedResult<StoreInfoModel> StoreDetails { get; set; }
    }
}
