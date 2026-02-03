using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.Data;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Messages.GetSmsSettingMessage;
using Tsc.Sapg.CommerceRuntime.Model;

namespace Tsc.Sapg.CommerceRuntime.DataSevices
{
    public class SMSDataService : IRequestHandlerAsync
    {
        public IEnumerable<Type> SupportedRequestTypes
        {
            get
            {
                return new[]
                {
                    typeof(GetSmsSettingsDataRequest)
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
            else if (request is GetSmsSettingsDataRequest)
            {
                return await GetSmsSettingsAsync(request).ConfigureAwait(false);
            }
            else
            {
                string message = string.Format("Request '{0}' is not supported.", "");
                //Console.WriteLine(message);
                throw new NotSupportedException(message);
            }
        }


        private async Task<Response> GetSmsSettingsAsync(Request request)
        {
            GetSmsSettingsDataRequest req = request as GetSmsSettingsDataRequest;
            string sql = @"SELECT TOP 1 DATAAREAID,TSCURL,TSCVERSION,TSCKEYS,TSCENCRYPT,TSCSEND,TSCUSERID,TSCPASS,TSCLANGUAGE,TSCFLASHSMS FROM [ext].[TSCRETAILPARAMETERSEXT] WHERE DATAAREAID=@DataAreaId";
            using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
            {
                SqlQuery query = new SqlQuery();
                query.QueryString = sql;
                query.Parameters.Add("@DataAreaId", request.RequestContext.GetChannelConfiguration().InventLocationDataAreaId);
                //query.Parameters.Add("@DataAreaId", req.DataAreaID);
                PagedResult<SmsSettings> result = await dbContext.ReadEntityAsync<SmsSettings>(query).ConfigureAwait(false);
                return new GetSmsSettingsDataResponse(result.FirstOrDefault());
            }
        }
    }
}

