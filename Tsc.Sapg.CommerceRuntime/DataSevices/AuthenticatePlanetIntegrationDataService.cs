using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Messages.PlanetIntegrationDetails.Data;
using Tsc.Sapg.CommerceRuntime.Messages.PlanetIntegrationDetails;
using Microsoft.Dynamics.Commerce.Runtime.Data;
using Tsc.Sapg.CommerceRuntime.Model;

namespace Tsc.Sapg.CommerceRuntime.DataSevices
{
    public class AuthenticatePlanetIntegrationDataService : IRequestHandlerAsync
    {
        public IEnumerable<Type> SupportedRequestTypes
        {
            get
            {
                return new[]
                {
                    typeof(GetAuthenticationDetailsPlanetIntegrationRequest)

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
            if (request is GetAuthenticationDetailsPlanetIntegrationRequest getReq)
            {
                var resp = await GetPlanetAuthenticationDetailsAsync(getReq).ConfigureAwait(false);
                return resp;
            }
            else
            {
                string message = string.Format("Request '{0}' is not Supported", reqType);
            }
            throw new NotImplementedException();
        }
        public async Task<GetAuthenticationDetailsPlanetIntegrationResponse> GetPlanetAuthenticationDetailsAsync(GetAuthenticationDetailsPlanetIntegrationRequest request)
        {
           var DeviceConfiguration = request.RequestContext.GetDeviceConfiguration();
            string channelId = request.RequestContext.GetChannelConfiguration().ChannelNaturalId;
           var channel= request.RequestContext.GetChannel();
            string sql = @"  SELECT TOP 1 TSCTERMINALID,TSCMERCHANDISEGROUP,TSCCLIENTID,TSCCLIENTSECRET,
                              TSCGRANDTYPE,RECID FROM EXT.TSCRETAILSTOREPLANETINTEGRATIONPARAMETERS WHERE RETAILCHANNELID=@ChannelId";
            using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
            {
                SqlQuery query = new SqlQuery();
                query.QueryString = sql;
                query.Parameters.Add("@ChannelId", channelId);
                
             
                PagedResult<AuthenticatePlanetDetails> result = await dbContext.ReadEntityAsync<AuthenticatePlanetDetails>(query).ConfigureAwait(false);
                return new GetAuthenticationDetailsPlanetIntegrationResponse(result.FirstOrDefault());
            }
        }
    }
}
