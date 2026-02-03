//using Microsoft.Dynamics.Commerce.Runtime;
//using Microsoft.Dynamics.Commerce.Runtime.Data;
//using Microsoft.Dynamics.Commerce.Runtime.DataAccess.SqlServer;
//using Microsoft.Dynamics.Commerce.Runtime.DataModel;
//using Microsoft.Dynamics.Commerce.Runtime.Messages;
//using System;
//using System.Collections.Generic;
//using System.Collections.ObjectModel;
//using System.Text;
//using System.Threading.Tasks;
//using Tsc.Sapg.CommerceRuntime.Messages.CustomerAdddress;
//using Tsc.Sapg.CommerceRuntime.Messages.GetPhoneNumber;
//using Tsc.Sapg.CommerceRuntime.Messages.LoyaltyCustomerDiscount;
//using Tsc.Sapg.CommerceRuntime.Messages.PhonePrefix;
//using Tsc.Sapg.CommerceRuntime.Model;

//namespace Tsc.Sapg.CommerceRuntime.Services
//{
//    public class CustomerAddressService : IRequestHandlerAsync
//    {
//        public IEnumerable<Type> SupportedRequestTypes
//        {
//            get
//            {
//                return new[]
//                {
//                    typeof(GetCustomerAddressRequest)
                   

//                };
//            }
//        }

//        public async Task<Response> Execute(Request request)
//        {
//            if (request == null)
//            {
//                throw new ArgumentNullException("request");
//            }
//            else if (request is GetCustomerAddressRequest getCustomerAddressRequest)
//            {



//                string sql = @"EXEC ext.TSCGETCUSTOMERADDRESSPROCEDURE  @accno";
//                using (var dbContext = new DatabaseContext(getCustomerAddressRequest.RequestContext))
//                {
//                    SqlQuery query = new SqlQuery();
//                    query.QueryString = sql;
//                    query.Parameters.Add("@accno", getCustomerAddressRequest.AccountNum);

//                    PagedResult<CustomerAddressModel> collections = await dbContext.ReadEntityAsync<CustomerAddressModel>(query).ConfigureAwait(false);

//                    return new GetCustomerAddressResponse(collections);
//                }



              
//            }
//            else { throw new NotImplementedException(); }
//        }
//    }
//}
