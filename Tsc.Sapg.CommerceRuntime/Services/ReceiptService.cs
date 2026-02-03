using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.Data;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Messages.GetOrginalReceiptNumber;
using Tsc.Sapg.CommerceRuntime.Messages.InternationalCustomerMessage;
using Tsc.Sapg.CommerceRuntime.Messages.SendSmsMessage;
using Tsc.Sapg.CommerceRuntime.Messages.SmsOptionMessage;
using Tsc.Sapg.CommerceRuntime.Messages.Store;

namespace Tsc.Sapg.CommerceRuntime.Services
{
    public class ReceiptService : IRequestHandlerAsync
    {
        public IEnumerable<Type> SupportedRequestTypes
        {
            get
            {
                return new[]
                {
                    typeof(GetOrginalReceiptNumberRequest)
                };
            }
        }

        public async Task<Response> Execute(Request request)
        {

            Type reqType = request.GetType();
            if (request == null)
            {
                throw new ArgumentNullException("request");
            }
            else if (reqType == typeof(GetOrginalReceiptNumberRequest))
            {
                return await GetOrginalReceiptNumberAsync((GetOrginalReceiptNumberRequest)request).ConfigureAwait(false);
            }
        
           else {  throw new NotImplementedException();
            }
           
        }

        private async Task<GetOrginalReceiptNumberResponse> GetOrginalReceiptNumberAsync(GetOrginalReceiptNumberRequest request)
        {
          
            string sql = "select RECEIPTID from ax.RETAILTRANSACTIONSALESTRANS where TRANSACTIONID=@ReturnTrans ";
            using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
            {
                SqlQuery query = new SqlQuery();
                query.QueryString = sql;
                query.Parameters.Add("@ReturnTrans", request.ReturnTransId);
                string receiptId = await dbContext.ExecuteScalarAsync<string>(query).ConfigureAwait(false);
               if(receiptId != null) {
                    return new GetOrginalReceiptNumberResponse(receiptId);
                }
                return new GetOrginalReceiptNumberResponse("");
            }


        }
    }
}
