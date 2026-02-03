using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.Data;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.DataServices.Messages;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using Microsoft.Dynamics.Commerce.Runtime.Services.Messages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Messages.Customer;
using Tsc.Sapg.CommerceRuntime.Messages.LoyaltyAmount;
using Tsc.Sapg.CommerceRuntime.Messages.Store;

namespace Tsc.Sapg.CommerceRuntime.DataSevices
{
    public class CustomerStoreDataService : IRequestHandlerAsync
    {

        public IEnumerable<Type> SupportedRequestTypes
        {
            get
            {
                return new[]
                {
                    typeof(GetDefaultStoreCustomerDataRequest),
                    typeof(GetStoreNameDataRequest)
                };
            }
        }
        public async Task<Response> Execute(Request request)
        {
            if (request == null)
            {
                throw new ArgumentNullException("request");
            }

            Type reqType = request.GetType();

            if (reqType == typeof(GetDefaultStoreCustomerDataRequest))
            {
                return await this.GetDefaultCustomer((GetDefaultStoreCustomerDataRequest)request).ConfigureAwait(false);
            }
            if (reqType == typeof(GetStoreNameDataRequest))
            {
                return await this.GetStoreName((GetStoreNameDataRequest)request).ConfigureAwait(false);
            }
            else
            {
                string message = string.Format("Request '{0}' is not Supported", reqType);
            }
            throw new NotImplementedException();
        }
        public async Task<Response> GetDefaultCustomer(GetDefaultStoreCustomerDataRequest request)
        {
            //var SalesAffiliationLoyaltyTier = new Collection<SalesAffiliationLoyaltyTier>();


            //request.QueryResultSettings
            string sql = "SELECT DEFAULTCUSTACCOUNT FROM EXT.TSCSTOREVIEWEXT WHERE STORENUMBER=@STORENUMBER";
            using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
            {
                SqlQuery query = new SqlQuery();
                query.QueryString = sql;
                query.Parameters.Add("@STORENUMBER", request.StoreId);
                string result = await dbContext.ExecuteScalarAsync<string>(query).ConfigureAwait(false);
                return new GetDefaultStoreCustomerDataResponse(result);
            }
        }
        public async Task<Response> GetStoreName(GetStoreNameDataRequest request)
        {

            string sql = "SELECT STORENAME FROM EXT.TSCSTOREVIEWEXT WHERE STORENUMBER=@STORENUMBER";
            using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
            {
                SqlQuery query = new SqlQuery();
                query.QueryString = sql;
                query.Parameters.Add("@STORENUMBER", request.StoreId);
                string result = await dbContext.ExecuteScalarAsync<string>(query).ConfigureAwait(false);
                return new GetStoreNameDataResponse(result);
            }

        }
    }
}
