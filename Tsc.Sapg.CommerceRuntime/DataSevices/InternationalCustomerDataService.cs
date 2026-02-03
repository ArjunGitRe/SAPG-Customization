using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.Data;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Messages.CustomerExtension;
using Tsc.Sapg.CommerceRuntime.Messages.UpdateIntCustomerLoyalty;
using Tsc.Sapg.CommerceRuntime.Model;

namespace Tsc.Sapg.CommerceRuntime.DataSevices
{
    public class InternationalCustomerDataService : IRequestHandlerAsync
    {
        public IEnumerable<Type> SupportedRequestTypes
        {
            get
            {
                return new[]
                {
                    typeof(UpdateInternationalCustomerLoyaltyDiscountUsedRequest)
                    
                };
            }
        }
        public async Task<Response> Execute(Request request)
        {

            Type reqType = request.GetType();

            if (reqType == typeof(UpdateInternationalCustomerLoyaltyDiscountUsedRequest))
            {
                return await this.UpdateInternationalCustomerLoyaltyDiscountUsed((UpdateInternationalCustomerLoyaltyDiscountUsedRequest)request).ConfigureAwait(false);
            }
            else
            {
                string message = string.Format("Request '{0}' is not Supported", reqType);
            }
            throw new NotImplementedException();
        }

        private async Task<Response> UpdateInternationalCustomerLoyaltyDiscountUsed(UpdateInternationalCustomerLoyaltyDiscountUsedRequest request)
        {
            string sql = @"update [ext].[TSCCUSTOMERADDITIONALINFO] set LOYALTYPROMOTIONINT=@Status where ACCOUNTNUM=@accountNumber";
            using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
            {
                SqlQuery query = new SqlQuery();
                query.QueryString = sql;
                query.Parameters.Add("@accountNumber", request.CustomerId);
                query.Parameters.Add("@Status", (int)request.Status);
                await dbContext.ExecuteNonQueryAsync(query).ConfigureAwait(false);
                return new UpdateInternationalCustomerLoyaltyDiscountUsedResponse();
            }
        }
    }
}
