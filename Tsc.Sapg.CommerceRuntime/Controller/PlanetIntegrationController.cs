using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.DataServices.Messages;
using Microsoft.Dynamics.Commerce.Runtime.Hosting.Contracts;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Messages.Customer;
using Tsc.Sapg.CommerceRuntime.Messages.PlanetIntegrationDetails;
using Tsc.Sapg.CommerceRuntime.Messages.PlanetIntegrationDetails.Data;
using Tsc.Sapg.CommerceRuntime.Messages.PlanetIntegrationDetails.PlanetData;
using Tsc.Sapg.CommerceRuntime.Model;

namespace Tsc.Sapg.CommerceRuntime.Controller
{
    [RoutePrefix("PlanetIntegration")]
    [BindEntity(typeof(PlanetIntegration))]
    public class PlanetIntegrationController : IController
    {
        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        public async Task<SavePlanetIntegrationDataResponse> SavePlanetIntegrationDetails(IEndpointContext context, PlanetIntegration planetIntegration)
        {


            object dateObj = planetIntegration.GetProperty("TSCPLANETCUSTDOBEXTENSION");
            object dateExpObj = planetIntegration.GetProperty("TSCPLANETCUSTDOCEXPDATEEXTENSION");
            TimeZoneInfo uaeTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Arabian Standard Time");
            if (dateObj != null)
            {
               
                string dateString = dateObj.ToString();
                DateTime dateTimeObject = DateTime.ParseExact(dateString, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                DateTime birthDateUtc = dateTimeObject.ToUniversalTime();
                DateTime birthDateUae = TimeZoneInfo.ConvertTimeFromUtc(birthDateUtc, uaeTimeZone);
                planetIntegration.BirthDate = birthDateUae;
              
            }
            if(dateExpObj != null)
            {
                string dateExpString = dateExpObj.ToString();
                DateTime expDateTimeObject = DateTime.ParseExact(dateExpString, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                DateTime expDateUtc = expDateTimeObject.ToUniversalTime();
                DateTime expDateUae = TimeZoneInfo.ConvertTimeFromUtc(expDateUtc, uaeTimeZone);
                planetIntegration.ShopperIdentityDocumentExpirationDate = expDateUae;
            }
            SavePlanetIntegrationDataRequest request = new SavePlanetIntegrationDataRequest(planetIntegration);
            SavePlanetIntegrationDataResponse response = await context.ExecuteAsync<SavePlanetIntegrationDataResponse>(request).ConfigureAwait(false);
            return response;
        }

        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        public async Task<Model.PlanetIntegration> GetPlanetIntegrationDetails(IEndpointContext context, string transactionId)
        {
            GetPlanetIntegrationDataRequest request = new GetPlanetIntegrationDataRequest(transactionId);
            GetPlanetIntegrationDataResponse response = await context.ExecuteAsync<GetPlanetIntegrationDataResponse>(request).ConfigureAwait(false);
            if (response.PlanetDetails != null) 
            {
                TimeZoneInfo uaeTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Arabian Standard Time");
                response.PlanetDetails.BirthDate = TimeZoneInfo.ConvertTimeFromUtc(response.PlanetDetails.BirthDate.ToUniversalTime(), uaeTimeZone);
                response.PlanetDetails.ShopperIdentityDocumentExpirationDate = TimeZoneInfo.ConvertTimeFromUtc(response.PlanetDetails.ShopperIdentityDocumentExpirationDate.ToUniversalTime(), uaeTimeZone);

            }
            return response.PlanetDetails;

        }

        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        public async Task<UpdatePlanetIntegrationDataResponse> UpdatePlanetIntegrationDetails(IEndpointContext context, PlanetIntegration planetIntegration)
        {

            object dateObj = planetIntegration.GetProperty("TSCPLANETCUSTDOBEXTENSION");
            object dateExpObj = planetIntegration.GetProperty("TSCPLANETCUSTDOCEXPDATEEXTENSION");
            TimeZoneInfo uaeTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Arabian Standard Time");
            if (dateObj != null)
            {

                string dateString = dateObj.ToString();
                DateTime dateTimeObject = DateTime.ParseExact(dateString, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                DateTime birthDateUtc = dateTimeObject.ToUniversalTime();
                DateTime birthDateUae = TimeZoneInfo.ConvertTimeFromUtc(birthDateUtc, uaeTimeZone);
                planetIntegration.BirthDate = birthDateUae;

            }
            if (dateExpObj != null)
            {
                string dateExpString = dateExpObj.ToString();
                DateTime expDateTimeObject = DateTime.ParseExact(dateExpString, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                DateTime expDateUtc = expDateTimeObject.ToUniversalTime();
                DateTime expDateUae = TimeZoneInfo.ConvertTimeFromUtc(expDateUtc, uaeTimeZone);
                planetIntegration.ShopperIdentityDocumentExpirationDate = expDateUae;
            }
            UpdatePlanetIntegrationDataRequest request = new UpdatePlanetIntegrationDataRequest(planetIntegration, planetIntegration.TransactionId);
            UpdatePlanetIntegrationDataResponse response = await context.ExecuteAsync<UpdatePlanetIntegrationDataResponse>(request).ConfigureAwait(false);
            return response;
        }

        

        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        public async Task<List<string>> GetDocumentType(IEndpointContext context)
        {
            List<string> docType = new List<string> {
                "Select Document",
                "PASSPORT",
              

            };

            return docType;
        }

        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        public async Task<List<string>> GetGenderType(IEndpointContext context)
        {
            List<string> genderType = new List<string> {
                "Select Gender",
                "Male",
                "Female",
                "Others"

            };

            return genderType;
        }
        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        public async Task<PagedResult<PlanetIntegration>> GetPlanetIntegrationDataList(IEndpointContext context, QueryResultSettings queryResultSettings,string searchText,int size,int skip)
        {
            GetPlanetIntegrationListDataRequest request = new GetPlanetIntegrationListDataRequest(searchText,size,skip) {
                QueryResultSettings = queryResultSettings,
               
            };
            GetPlanetIntegrationListDataResponse response = await context.ExecuteAsync<GetPlanetIntegrationListDataResponse>(request).ConfigureAwait(false);
            return response.PlanetDetailsDataList;
        }

        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        public async Task<SendDataPlanetIntegrationResponse> SendPlanetIntegration(IEndpointContext context, string transactionId)
        {
            SendDataPlanetIntegrationRequest request = new SendDataPlanetIntegrationRequest(transactionId, null);
            SendDataPlanetIntegrationResponse response = await context.ExecuteAsync<SendDataPlanetIntegrationResponse>(request).ConfigureAwait(false);
            return response;
        }

        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        public async Task<CancelDataPlanetIntegrationResponse> CancelPlanetIntegration(IEndpointContext context, string transactionId)
        {
            CancelDataPlanetIntegrationRequest request = new CancelDataPlanetIntegrationRequest(transactionId);
            CancelDataPlanetIntegrationResponse response = await context.ExecuteAsync<CancelDataPlanetIntegrationResponse>(request).ConfigureAwait(false);
            return response;
        }


        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        public async Task<GetTaxFreeCodeResponse> GetTaxFreeCode(IEndpointContext context, string transactionId)
        {
            GetTaxFreeCodeRequest request = new GetTaxFreeCodeRequest(transactionId);
            GetTaxFreeCodeResponse response = await context.ExecuteAsync<GetTaxFreeCodeResponse>(request).ConfigureAwait(false);
            return response;
        }




    }
}