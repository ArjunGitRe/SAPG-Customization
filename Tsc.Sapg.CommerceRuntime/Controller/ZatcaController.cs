using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.Hosting.Contracts;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Messages.Customer;

using Tsc.Sapg.CommerceRuntime.Models.Receipt;
using static Tsc.Sapg.CommerceRuntime.Model.ReportModel;
using Tsc.Sapg.CommerceRuntime.Services;
using TSC.CommerceExtensions;
using Tsc.Sapg.CommerceRuntime.Messages.Zatca;
using Tsc.Sapg.CommerceRuntime.Model;
using Tsc.Sapg.CommerceRuntime.Messages.Zatca.Send;
using Tsc.Sapg.CommerceRuntime.Messages.Zatca.Data;
using Tsc.Sapg.CommerceRuntime.Enums;

namespace Tsc.Sapg.CommerceRuntime.Controller
{
    public class ZatcaController : IController
    {
        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        public async Task<string> GetZatcaText(IEndpointContext context, SalesOrder salesOrder)
        {
          

            GetDeviceConfigurationRequest configReq = new GetDeviceConfigurationRequest();
            GetDeviceConfigurationResponse configResponse = await context.ExecuteAsync<GetDeviceConfigurationResponse>(configReq).ConfigureAwait(false);

            ZatcaModel zatca = new ZatcaModel();
            zatca.InvoiceTotalWithVAT = salesOrder.TotalAmount;
            zatca.SellersName = configResponse.DeviceConfiguration.GetZatcaSellerName();
            zatca.TimeStamp = salesOrder.BusinessDate.HasValue ? salesOrder.BusinessDate.Value.DateTime : salesOrder.TransactionDateTime.DateTime;
            zatca.VatRegistrationNumber = configResponse.DeviceConfiguration.TaxIdNumber;
            zatca.VATTotal = salesOrder.TaxAmount;
            string qrText = ZatcaQrServiceV1.GetERecipetDataQREncoded(zatca);


          
            return qrText;
        }

        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        public async Task<string> GetZatcaQrText(IEndpointContext context, string transactionId)
        {
            GetQrCodeDataRequest request = new GetQrCodeDataRequest(transactionId);
            GetQrCodeDataResponse response = await context.ExecuteAsync<GetQrCodeDataResponse>(request).ConfigureAwait(false);
            return response.QrCode;
        }

        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        public async Task<SendZatcaResponse> SendZatcaDetails(IEndpointContext context, string transactionId)
        {
            SendZatcaRequest request = new SendZatcaRequest(transactionId, null);
            SendZatcaResponse response = await context.ExecuteAsync<SendZatcaResponse>(request).ConfigureAwait(false);
            return response;
        }

        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        public async Task<PagedResult<QrCodeModel>> GetZatcaDetails(IEndpointContext context, QueryResultSettings queryResultSettings, string searchText, int size, int skip)
        {
            GetZatcaDataRequest request = new GetZatcaDataRequest(searchText, size, skip)
            {
                QueryResultSettings = queryResultSettings,
            };
            GetZatcaDataResponse response = await context.ExecuteAsync<GetZatcaDataResponse>(request).ConfigureAwait(false);
            return response.QrCodeModel;
        }

        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        public async Task<int> GetZatcaShiftDetails(IEndpointContext context)
        {
            GetZatcaShiftDetailsRequest request = new GetZatcaShiftDetailsRequest();
            GetZatcaShiftDetailsResponse response = await context.ExecuteAsync<GetZatcaShiftDetailsResponse>(request).ConfigureAwait(false);
            return response.StatusCode;
        }

        

    }
}
