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
using Tsc.Sapg.CommerceRuntime.Messages.City;
using Tsc.Sapg.CommerceRuntime.Messages.Country;
using Tsc.Sapg.CommerceRuntime.Messages.CustomerExtension;
using Tsc.Sapg.CommerceRuntime.Messages.Info;
using Tsc.Sapg.CommerceRuntime.Model;


namespace Tsc.Sapg.CommerceRuntime.DataSevices
{
    public class AddressDataService : IRequestHandlerAsync
    {
        public IEnumerable<Type> SupportedRequestTypes
        {
            get
            {
                return new[]
                {
                    typeof(GetCountryRegionsDataRequest),
                    typeof(GetAddressCityDataRequest),
                    typeof(GetMarketingChannelInformationRequest)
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

            if (reqType == typeof(GetCountryRegionsDataRequest))
            {

                return await this.GetCountryRegionAsync((GetCountryRegionsDataRequest)request).ConfigureAwait(false);
            }
            if (reqType == typeof(GetAddressCityDataRequest))
            {

                return await this.GetAddressCityAsync((GetAddressCityDataRequest)request).ConfigureAwait(false);
            }
            if (reqType == typeof(GetMarketingChannelInformationRequest))
            {

                return await this.GetRefInformationAsync((GetMarketingChannelInformationRequest)request).ConfigureAwait(false);
            }
            else
            {
                string message = string.Format("Request '{0}' is not Supported", reqType);
            }
            throw new NotImplementedException();
        }

        public async Task<Response> GetCountryRegionAsync(GetCountryRegionsDataRequest request)
        {
            if(string.IsNullOrEmpty(request.LanguageId))
            {
                request.LanguageId = request.RequestContext.LanguageId;
            }
            string sql = @"select COUNTRYREGIONID,ISOCODE,LANGUAGEID,LONGNAME,SHORTNAME from ext.TSCCOUNTRYREGIONVIEW WHERE LANGUAGEID=@languageId";
            using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
            {
                SqlQuery query = new SqlQuery();
                query.QueryString = sql;
                query.Parameters.Add("@languageId", request.LanguageId);
                PagedResult<Model.CountryRegion> result = await dbContext.ReadEntityAsync<Model.CountryRegion>(query).ConfigureAwait(false);
                if(result != null && result.TotalCount > 0)
                {
                    result = result.OrderBy(x => x.LongName).AsPagedResult();
                }
                Collection<Model.CountryRegion> colData = new Collection<Model.CountryRegion>();
                colData.AddRange(result);
                return new GetCountryRegionsDataResponse(colData);
            }

        }

        public async Task<Response> GetAddressCityAsync(GetAddressCityDataRequest request)
        {
            
            PagingInfo pagingInfo = PagingInfo.AllRecords;
            QueryResultSettings querySetting = new QueryResultSettings(pagingInfo);
            GetCitiesDataRequest getCitiesDataRequest = new GetCitiesDataRequest(request.RegionId,"","", querySetting);
            EntityDataServiceResponse<CityInfo> entityData = await request.RequestContext.ExecuteAsync<EntityDataServiceResponse<CityInfo>>(getCitiesDataRequest).ConfigureAwait(false);
            if(entityData != null)
            {
                return new GetAddressCityDataResponse(entityData.AsEnumerable());
            }
            return new GetAddressCityDataResponse(null);
        }
        
        public async Task<Response> GetRefInformationAsync(GetMarketingChannelInformationRequest request)
        {
            string sql = @"SELECT DESCRIPTION,TYPEID,DATAAREAID,RECVERSION,RECID FROM EXT.TSCSMMACTIVITYTYPEGROUP";
            using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
            {
                SqlQuery query = new SqlQuery();
                query.QueryString = sql;
               // query.Parameters.Add("@typeId", request.TypeId);
                PagedResult<MarketingChannel> result = await dbContext.ReadEntityAsync<MarketingChannel>(query).ConfigureAwait(false);
              Collection< MarketingChannel> col = new Collection< MarketingChannel>();
                col.AddRange(result);
                return new GetMarketingChannelInformationResponse(col);
            }

        }
    }
}
