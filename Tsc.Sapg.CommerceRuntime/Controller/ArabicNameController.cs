using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.Hosting.Contracts;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Messages.ArabicNameList;
using Tsc.Sapg.CommerceRuntime.Messages.Country;
using Tsc.Sapg.CommerceRuntime.Messages.Item;
using Tsc.Sapg.CommerceRuntime.Model;
using static Tsc.Sapg.CommerceRuntime.Model.ReportModel;

namespace Tsc.Sapg.CommerceRuntime.Controller
{
    public  class ArabicNameController:IController
    {

        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        public async Task<List<ItemNamesArabic>> GetArabicNamesOfproducts(IEndpointContext context, ItemNameRequest productIds)
        {
          
            GetArabicDescriptionListRequest getRequest = new GetArabicDescriptionListRequest(productIds.listItems);
            GetArabicDescriptionListResponse response = await context.ExecuteAsync<GetArabicDescriptionListResponse>(getRequest).ConfigureAwait(false);
          
            return response.ProductName;    
        }
    }
}
