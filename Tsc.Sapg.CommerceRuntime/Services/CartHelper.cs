using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using Microsoft.Dynamics.Commerce.Runtime;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Tsc.Sapg.CommerceRuntime.Services
{
    public class CartHelper
    {
        public static async Task<Cart> GetCartAsync(string cartId, RequestContext context)
        {
            if (string.IsNullOrWhiteSpace(cartId))
            {
                throw new ArgumentNullException("cartId");
            }
            CartSearchCriteria searchCriteria = new CartSearchCriteria(cartId);
            GetCartRequest request = new GetCartRequest(searchCriteria, QueryResultSettings.SingleRecord);
            GetCartResponse getCartResponse = await context.ExecuteAsync<GetCartResponse>(request).ConfigureAwait(false);
            return getCartResponse.Carts.SingleOrDefault();
        }
    }
}
