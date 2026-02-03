
/* tslint:disable */
import { ProxyEntities } from "PosApi/Entities";

import { Entities } from "./DataServiceEntities.g";

import { DataServiceRequest, DataServiceResponse } from "PosApi/Consume/DataService";
export { ProxyEntities };

export { Entities };

  export namespace StoreOperations {

  export class ValidateDiscountOtpAsyncResponse extends DataServiceResponse {
    public result: Entities.ValidateLoyaltyCustomerOtpResponse;
  }

  export class ValidateDiscountOtpAsyncRequest<TResponse extends ValidateDiscountOtpAsyncResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(customerId: string, otp: string) {
        super();

        this._entitySet = "";
        this._entityType = "";
        this._method = "ValidateDiscountOtpAsync";
        this._parameters = { customerId: customerId, otp: otp };
        this._isAction = true;
        this._returnType = Entities.ValidateLoyaltyCustomerOtpResponse;
        this._isReturnTypeCollection = false;
        
      }
  }

  export class InternationalCustomerCheckAsyncResponse extends DataServiceResponse {
    public result: Entities.InternationalCustomerCheckResponse;
  }

  export class InternationalCustomerCheckAsyncRequest<TResponse extends InternationalCustomerCheckAsyncResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(customerId: string) {
        super();

        this._entitySet = "";
        this._entityType = "";
        this._method = "InternationalCustomerCheckAsync";
        this._parameters = { customerId: customerId };
        this._isAction = true;
        this._returnType = Entities.InternationalCustomerCheckResponse;
        this._isReturnTypeCollection = false;
        
      }
  }

  export class GetInternationalCustomerLoyaltyDiscountResponse extends DataServiceResponse {
    public result: string;
  }

  export class GetInternationalCustomerLoyaltyDiscountRequest<TResponse extends GetInternationalCustomerLoyaltyDiscountResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor() {
        super();

        this._entitySet = "";
        this._entityType = "";
        this._method = "GetInternationalCustomerLoyaltyDiscount";
        this._parameters = {  };
        this._isAction = true;
        this._returnType = null;
        this._isReturnTypeCollection = false;
        
      }
  }

  export class SaveCashHandOverDetailsResponse extends DataServiceResponse {
    public result: Entities.InsertCashHandOverDetailsResponse;
  }

  export class SaveCashHandOverDetailsRequest<TResponse extends SaveCashHandOverDetailsResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(cashHandOverHeader: Entities.CashHandOverHeader) {
        super();

        this._entitySet = "";
        this._entityType = "";
        this._method = "SaveCashHandOverDetails";
        this._parameters = { cashHandOverHeader: cashHandOverHeader };
        this._isAction = true;
        this._returnType = Entities.InsertCashHandOverDetailsResponse;
        this._isReturnTypeCollection = false;
        
      }
  }

  export class GetAllPaymentMethodsResponse extends DataServiceResponse {
    public result: Entities.PaymentMethod[];
  }

  export class GetAllPaymentMethodsRequest<TResponse extends GetAllPaymentMethodsResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor() {
        super();

        this._entitySet = "";
        this._entityType = "";
        this._method = "GetAllPaymentMethods";
        this._parameters = {  };
        this._isAction = false;
        this._returnType = Entities.PaymentMethod;
        this._isReturnTypeCollection = true;
        
      }
  }

  export class GetCashDenominationsByCurrencyResponse extends DataServiceResponse {
    public result: Entities.CashDenominations[];
  }

  export class GetCashDenominationsByCurrencyRequest<TResponse extends GetCashDenominationsByCurrencyResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(curencyType: string) {
        super();

        this._entitySet = "";
        this._entityType = "";
        this._method = "GetCashDenominationsByCurrency";
        this._parameters = { curencyType: curencyType };
        this._isAction = false;
        this._returnType = Entities.CashDenominations;
        this._isReturnTypeCollection = true;
        
      }
  }

  export class GetRecepitPrintDetailsResponse extends DataServiceResponse {
    public result: Entities.GetRecepitPrintDetailsResponse;
  }

  export class GetRecepitPrintDetailsRequest<TResponse extends GetRecepitPrintDetailsResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor() {
        super();

        this._entitySet = "";
        this._entityType = "";
        this._method = "GetRecepitPrintDetails";
        this._parameters = {  };
        this._isAction = false;
        this._returnType = Entities.GetRecepitPrintDetailsResponse;
        this._isReturnTypeCollection = false;
        
      }
  }

  export class GetCountryRegionDetailsResponse extends DataServiceResponse {
    public result: Entities.GetCountryRegionsDataResponse;
  }

  export class GetCountryRegionDetailsRequest<TResponse extends GetCountryRegionDetailsResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(languageId: string) {
        super();

        this._entitySet = "";
        this._entityType = "";
        this._method = "GetCountryRegionDetails";
        this._parameters = { languageId: languageId };
        this._isAction = true;
        this._returnType = Entities.GetCountryRegionsDataResponse;
        this._isReturnTypeCollection = false;
        
      }
  }

  export class GetCityDetailsResponse extends DataServiceResponse {
    public result: Entities.GetAddressCityDataResponse;
  }

  export class GetCityDetailsRequest<TResponse extends GetCityDetailsResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(regionId: string) {
        super();

        this._entitySet = "";
        this._entityType = "";
        this._method = "GetCityDetails";
        this._parameters = { regionId: regionId };
        this._isAction = true;
        this._returnType = Entities.GetAddressCityDataResponse;
        this._isReturnTypeCollection = false;
        
      }
  }

  export class GetInfoDetailsResponse extends DataServiceResponse {
    public result: Entities.GetMarketingChannelInformationResponse;
  }

  export class GetInfoDetailsRequest<TResponse extends GetInfoDetailsResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(typeId: string) {
        super();

        this._entitySet = "";
        this._entityType = "";
        this._method = "GetInfoDetails";
        this._parameters = { typeId: typeId };
        this._isAction = true;
        this._returnType = Entities.GetMarketingChannelInformationResponse;
        this._isReturnTypeCollection = false;
        
      }
  }

  export class GetGenderDetailsResponse extends DataServiceResponse {
    public result: Entities.GetGenderDetailsResponse;
  }

  export class GetGenderDetailsRequest<TResponse extends GetGenderDetailsResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor() {
        super();

        this._entitySet = "";
        this._entityType = "";
        this._method = "GetGenderDetails";
        this._parameters = {  };
        this._isAction = true;
        this._returnType = Entities.GetGenderDetailsResponse;
        this._isReturnTypeCollection = false;
        
      }
  }

  export class GetCustomerAddressResponse extends DataServiceResponse {
    public result: Entities.GetCustomerAddressResponse;
  }

  export class GetCustomerAddressRequest<TResponse extends GetCustomerAddressResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(accountNum: string) {
        super();

        this._entitySet = "";
        this._entityType = "";
        this._method = "GetCustomerAddress";
        this._parameters = { accountNum: accountNum };
        this._isAction = true;
        this._returnType = Entities.GetCustomerAddressResponse;
        this._isReturnTypeCollection = false;
        
      }
  }

  export class GetArabicNamesOfproductsResponse extends DataServiceResponse {
    public result: Entities.ItemNamesArabic[];
  }

  export class GetArabicNamesOfproductsRequest<TResponse extends GetArabicNamesOfproductsResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(productIds: Entities.ItemNameRequest) {
        super();

        this._entitySet = "";
        this._entityType = "";
        this._method = "GetArabicNamesOfproducts";
        this._parameters = { productIds: productIds };
        this._isAction = true;
        this._returnType = Entities.ItemNamesArabic;
        this._isReturnTypeCollection = true;
        
      }
  }

  export class GetCustomersDetailsResponse extends DataServiceResponse {
    public result: Entities.GetCustomersAdditionalInformationResponse;
  }

  export class GetCustomersDetailsRequest<TResponse extends GetCustomersDetailsResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(accountNumber: string[]) {
        super();

        this._entitySet = "";
        this._entityType = "";
        this._method = "GetCustomersDetails";
        this._parameters = { accountNumber: accountNumber };
        this._isAction = true;
        this._returnType = Entities.GetCustomersAdditionalInformationResponse;
        this._isReturnTypeCollection = false;
        
      }
  }

  export class GetCustomerDetailsResponse extends DataServiceResponse {
    public result: Entities.GetCustomerAdditionalInformationResponse;
  }

  export class GetCustomerDetailsRequest<TResponse extends GetCustomerDetailsResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(accountNumber: string) {
        super();

        this._entitySet = "";
        this._entityType = "";
        this._method = "GetCustomerDetails";
        this._parameters = { accountNumber: accountNumber };
        this._isAction = true;
        this._returnType = Entities.GetCustomerAdditionalInformationResponse;
        this._isReturnTypeCollection = false;
        
      }
  }

  export class GetMobileNumberCountryCodeResponse extends DataServiceResponse {
    public result: Entities.GetMobileNumberCountryCodesResponse;
  }

  export class GetMobileNumberCountryCodeRequest<TResponse extends GetMobileNumberCountryCodeResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(languageId: string) {
        super();

        this._entitySet = "";
        this._entityType = "";
        this._method = "GetMobileNumberCountryCode";
        this._parameters = { languageId: languageId };
        this._isAction = true;
        this._returnType = Entities.GetMobileNumberCountryCodesResponse;
        this._isReturnTypeCollection = false;
        
      }
  }

  export class GetOutBoundInventoryBatchesResponse extends DataServiceResponse {
    public result: Entities.OutboundInventoryBatchLine[];
  }

  export class GetOutBoundInventoryBatchesRequest<TResponse extends GetOutBoundInventoryBatchesResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(workDocumentId: string) {
        super();

        this._entitySet = "";
        this._entityType = "";
        this._method = "GetOutBoundInventoryBatches";
        this._parameters = { workDocumentId: workDocumentId };
        this._isAction = true;
        this._returnType = Entities.OutboundInventoryBatchLine;
        this._isReturnTypeCollection = true;
        
      }
  }

  export class GetOutBoundInventoryLinesResponse extends DataServiceResponse {
    public result: ProxyEntities.InventoryInboundOutboundDocumentLine[];
  }

  export class GetOutBoundInventoryLinesRequest<TResponse extends GetOutBoundInventoryLinesResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(workDocumentId: string) {
        super();

        this._entitySet = "";
        this._entityType = "";
        this._method = "GetOutBoundInventoryLines";
        this._parameters = { workDocumentId: workDocumentId };
        this._isAction = true;
        this._returnType = ProxyEntities.InventoryInboundOutboundDocumentLineClass;
        this._isReturnTypeCollection = true;
        
      }
  }

  export class SaveOutBoundInventoryBatchLinesResponse extends DataServiceResponse {
    public result: Entities.SaveOutBoundInventoryBatchesServiceResponse;
  }

  export class SaveOutBoundInventoryBatchLinesRequest<TResponse extends SaveOutBoundInventoryBatchLinesResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(inventoryBatches: Entities.OutboundInventoryBatchLine[]) {
        super();

        this._entitySet = "";
        this._entityType = "";
        this._method = "SaveOutBoundInventoryBatchLines";
        this._parameters = { inventoryBatches: inventoryBatches };
        this._isAction = true;
        this._returnType = Entities.SaveOutBoundInventoryBatchesServiceResponse;
        this._isReturnTypeCollection = false;
        
      }
  }

  export class GetItemAvailableBatchesResponse extends DataServiceResponse {
    public result: Entities.Batch[];
  }

  export class GetItemAvailableBatchesRequest<TResponse extends GetItemAvailableBatchesResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(itemId: string) {
        super();

        this._entitySet = "";
        this._entityType = "";
        this._method = "GetItemAvailableBatches";
        this._parameters = { itemId: itemId };
        this._isAction = true;
        this._returnType = Entities.Batch;
        this._isReturnTypeCollection = true;
        
      }
  }

  export class GetItemsAvailableBatchesResponse extends DataServiceResponse {
    public result: Entities.ItemWiseBatch[];
  }

  export class GetItemsAvailableBatchesRequest<TResponse extends GetItemsAvailableBatchesResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(itemIds: string[]) {
        super();

        this._entitySet = "";
        this._entityType = "";
        this._method = "GetItemsAvailableBatches";
        this._parameters = { itemIds: itemIds };
        this._isAction = true;
        this._returnType = Entities.ItemWiseBatch;
        this._isReturnTypeCollection = true;
        
      }
  }

  export class GetLoyaltyCardDetailsResponse extends DataServiceResponse {
    public result: ProxyEntities.LoyaltyCard;
  }

  export class GetLoyaltyCardDetailsRequest<TResponse extends GetLoyaltyCardDetailsResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(loyaltyCardNumber: string) {
        super();

        this._entitySet = "";
        this._entityType = "";
        this._method = "GetLoyaltyCardDetails";
        this._parameters = { loyaltyCardNumber: loyaltyCardNumber };
        this._isAction = true;
        this._returnType = ProxyEntities.LoyaltyCardClass;
        this._isReturnTypeCollection = false;
        
      }
  }

  export class GetLoyaltyCardDataResponse extends DataServiceResponse {
    public result: Entities.GetCustomerLoyaltyCardResponse;
  }

  export class GetLoyaltyCardDataRequest<TResponse extends GetLoyaltyCardDataResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(AccountNumber: string) {
        super();

        this._entitySet = "";
        this._entityType = "";
        this._method = "GetLoyaltyCardData";
        this._parameters = { AccountNumber: AccountNumber };
        this._isAction = true;
        this._returnType = Entities.GetCustomerLoyaltyCardResponse;
        this._isReturnTypeCollection = false;
        
      }
  }

  export class UpdateLoyaltyPaymentOTPUsedResponse extends DataServiceResponse {
    public result: Entities.UpdateLoyaltyOtpUsedDataResponse;
  }

  export class UpdateLoyaltyPaymentOTPUsedRequest<TResponse extends UpdateLoyaltyPaymentOTPUsedResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(customerId: string, otp: string) {
        super();

        this._entitySet = "";
        this._entityType = "";
        this._method = "UpdateLoyaltyPaymentOTPUsed";
        this._parameters = { customerId: customerId, otp: otp };
        this._isAction = true;
        this._returnType = Entities.UpdateLoyaltyOtpUsedDataResponse;
        this._isReturnTypeCollection = false;
        
      }
  }

  export class GenerateLoyaltyPaymentOtpAndSendSmsResponse extends DataServiceResponse {
    public result: Entities.NullResponse;
  }

  export class GenerateLoyaltyPaymentOtpAndSendSmsRequest<TResponse extends GenerateLoyaltyPaymentOtpAndSendSmsResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(loyaltyPaymentOtpModel: Entities.LoyaltyPaymentOtp, phone: string) {
        super();

        this._entitySet = "";
        this._entityType = "";
        this._method = "GenerateLoyaltyPaymentOtpAndSendSms";
        this._parameters = { loyaltyPaymentOtpModel: loyaltyPaymentOtpModel, phone: phone };
        this._isAction = true;
        this._returnType = Entities.NullResponse;
        this._isReturnTypeCollection = false;
        
      }
  }

  export class ValidateLoyaltyPaymentOtpResponse extends DataServiceResponse {
    public result: Entities.ValidateLoyaltyPaymentOtpResponse;
  }

  export class ValidateLoyaltyPaymentOtpRequest<TResponse extends ValidateLoyaltyPaymentOtpResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(customerId: string, otp: string, transactionId: string, loyaltyCardId: string, amountPaid: number) {
        super();

        this._entitySet = "";
        this._entityType = "";
        this._method = "ValidateLoyaltyPaymentOtp";
        this._parameters = { customerId: customerId, otp: otp, transactionId: transactionId, loyaltyCardId: loyaltyCardId, amountPaid: amountPaid };
        this._isAction = true;
        this._returnType = Entities.ValidateLoyaltyPaymentOtpResponse;
        this._isReturnTypeCollection = false;
        
      }
  }

  export class SearchLoyaltyCustomerDiscountOtpDetailsResponse extends DataServiceResponse {
    public result: Entities.SearchLoyaltyCustomerDiscountOtpResponse;
  }

  export class SearchLoyaltyCustomerDiscountOtpDetailsRequest<TResponse extends SearchLoyaltyCustomerDiscountOtpDetailsResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(searchModel: Entities.DataTableModel) {
        super();

        this._entitySet = "";
        this._entityType = "";
        this._method = "SearchLoyaltyCustomerDiscountOtpDetails";
        this._parameters = { searchModel: searchModel };
        this._isAction = true;
        this._returnType = Entities.SearchLoyaltyCustomerDiscountOtpResponse;
        this._isReturnTypeCollection = false;
        
      }
  }

  export class SearchLoyaltyPaymentOtpDetailsResponse extends DataServiceResponse {
    public result: Entities.SearchLoyaltyPaymentOtpResponse;
  }

  export class SearchLoyaltyPaymentOtpDetailsRequest<TResponse extends SearchLoyaltyPaymentOtpDetailsResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(searchModel: Entities.DataTableModel) {
        super();

        this._entitySet = "";
        this._entityType = "";
        this._method = "SearchLoyaltyPaymentOtpDetails";
        this._parameters = { searchModel: searchModel };
        this._isAction = true;
        this._returnType = Entities.SearchLoyaltyPaymentOtpResponse;
        this._isReturnTypeCollection = false;
        
      }
  }

  export class CalculateLoyaltyAmountResponse extends DataServiceResponse {
    public result: Entities.CalculateLoyaltyAmountResponse;
  }

  export class CalculateLoyaltyAmountRequest<TResponse extends CalculateLoyaltyAmountResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(loyaltycardId: string, availabaleBalance: number, rewardPointId: string) {
        super();

        this._entitySet = "";
        this._entityType = "";
        this._method = "CalculateLoyaltyAmount";
        this._parameters = { loyaltycardId: loyaltycardId, availabaleBalance: availabaleBalance, rewardPointId: rewardPointId };
        this._isAction = true;
        this._returnType = Entities.CalculateLoyaltyAmountResponse;
        this._isReturnTypeCollection = false;
        
      }
  }

  export class GetStoreDefaultCustomerAccountResponse extends DataServiceResponse {
    public result: string;
  }

  export class GetStoreDefaultCustomerAccountRequest<TResponse extends GetStoreDefaultCustomerAccountResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(StoreId: string) {
        super();

        this._entitySet = "";
        this._entityType = "";
        this._method = "GetStoreDefaultCustomerAccount";
        this._parameters = { StoreId: StoreId };
        this._isAction = true;
        this._returnType = null;
        this._isReturnTypeCollection = false;
        
      }
  }

  export class GetStoreTaxNumberResponse extends DataServiceResponse {
    public result: string;
  }

  export class GetStoreTaxNumberRequest<TResponse extends GetStoreTaxNumberResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(storeNumber: string) {
        super();

        this._entitySet = "";
        this._entityType = "";
        this._method = "GetStoreTaxNumber";
        this._parameters = { storeNumber: storeNumber };
        this._isAction = true;
        this._returnType = null;
        this._isReturnTypeCollection = false;
        
      }
  }

  export class GetStoreItemNameResponse extends DataServiceResponse {
    public result: Entities.GetItemNameProductsDataResponse;
  }

  export class GetStoreItemNameRequest<TResponse extends GetStoreItemNameResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(productIds: Entities.ItemNameRequest) {
        super();

        this._entitySet = "";
        this._entityType = "";
        this._method = "GetStoreItemName";
        this._parameters = { productIds: productIds };
        this._isAction = true;
        this._returnType = Entities.GetItemNameProductsDataResponse;
        this._isReturnTypeCollection = false;
        
      }
  }

  export class GetCustomerCountyNameResponse extends DataServiceResponse {
    public result: Entities.CustomerCountryResponse;
  }

  export class GetCustomerCountyNameRequest<TResponse extends GetCustomerCountyNameResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(custId: string) {
        super();

        this._entitySet = "";
        this._entityType = "";
        this._method = "GetCustomerCountyName";
        this._parameters = { custId: custId };
        this._isAction = true;
        this._returnType = Entities.CustomerCountryResponse;
        this._isReturnTypeCollection = false;
        
      }
  }

  export class GetCustomerTRNResponse extends DataServiceResponse {
    public result: Entities.GetCustomerTRNResponse;
  }

  export class GetCustomerTRNRequest<TResponse extends GetCustomerTRNResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(custId: string) {
        super();

        this._entitySet = "";
        this._entityType = "";
        this._method = "GetCustomerTRN";
        this._parameters = { custId: custId };
        this._isAction = true;
        this._returnType = Entities.GetCustomerTRNResponse;
        this._isReturnTypeCollection = false;
        
      }
  }

  export class GetA4HeaderResponse extends DataServiceResponse {
    public result: Entities.GetA4HeaderResponse;
  }

  export class GetA4HeaderRequest<TResponse extends GetA4HeaderResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(storeId: string) {
        super();

        this._entitySet = "";
        this._entityType = "";
        this._method = "GetA4Header";
        this._parameters = { storeId: storeId };
        this._isAction = true;
        this._returnType = Entities.GetA4HeaderResponse;
        this._isReturnTypeCollection = false;
        
      }
  }

  export class GetVoucherDiscountResponse extends DataServiceResponse {
    public result: Entities.CalculateCartThresholdVoucherResponse;
  }

  export class GetVoucherDiscountRequest<TResponse extends GetVoucherDiscountResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(cart: ProxyEntities.Cart) {
        super();

        this._entitySet = "";
        this._entityType = "";
        this._method = "GetVoucherDiscount";
        this._parameters = { cart: cart };
        this._isAction = true;
        this._returnType = Entities.CalculateCartThresholdVoucherResponse;
        this._isReturnTypeCollection = false;
        
      }
  }

  export class RedeemThresholdVoucherResponse extends DataServiceResponse {
    public result: Entities.AddThresholdVoucherToCartResponse;
  }

  export class RedeemThresholdVoucherRequest<TResponse extends RedeemThresholdVoucherResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(voucherCode: string, cartId: string) {
        super();

        this._entitySet = "";
        this._entityType = "";
        this._method = "RedeemThresholdVoucher";
        this._parameters = { voucherCode: voucherCode, cartId: cartId };
        this._isAction = true;
        this._returnType = Entities.AddThresholdVoucherToCartResponse;
        this._isReturnTypeCollection = false;
        
      }
  }

  export class GetZatcaTextResponse extends DataServiceResponse {
    public result: string;
  }

  export class GetZatcaTextRequest<TResponse extends GetZatcaTextResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(salesOrder: ProxyEntities.SalesOrder) {
        super();

        this._entitySet = "";
        this._entityType = "";
        this._method = "GetZatcaText";
        this._parameters = { salesOrder: salesOrder };
        this._isAction = true;
        this._returnType = null;
        this._isReturnTypeCollection = false;
        
      }
  }

  export class GetZatcaQrTextResponse extends DataServiceResponse {
    public result: string;
  }

  export class GetZatcaQrTextRequest<TResponse extends GetZatcaQrTextResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(transactionId: string) {
        super();

        this._entitySet = "";
        this._entityType = "";
        this._method = "GetZatcaQrText";
        this._parameters = { transactionId: transactionId };
        this._isAction = true;
        this._returnType = null;
        this._isReturnTypeCollection = false;
        
      }
  }

  export class SendZatcaDetailsResponse extends DataServiceResponse {
    public result: Entities.SendZatcaResponse;
  }

  export class SendZatcaDetailsRequest<TResponse extends SendZatcaDetailsResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(transactionId: string) {
        super();

        this._entitySet = "";
        this._entityType = "";
        this._method = "SendZatcaDetails";
        this._parameters = { transactionId: transactionId };
        this._isAction = true;
        this._returnType = Entities.SendZatcaResponse;
        this._isReturnTypeCollection = false;
        
      }
  }

  export class GetZatcaDetailsResponse extends DataServiceResponse {
    public result: Entities.QrCodeModel[];
  }

  export class GetZatcaDetailsRequest<TResponse extends GetZatcaDetailsResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(searchText: string, size: number, skip: number) {
        super();

        this._entitySet = "";
        this._entityType = "";
        this._method = "GetZatcaDetails";
        this._parameters = { searchText: searchText, size: size, skip: skip };
        this._isAction = true;
        this._returnType = Entities.QrCodeModel;
        this._isReturnTypeCollection = true;
        
      }
  }

  export class GetZatcaShiftDetailsResponse extends DataServiceResponse {
    public result: number;
  }

  export class GetZatcaShiftDetailsRequest<TResponse extends GetZatcaShiftDetailsResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor() {
        super();

        this._entitySet = "";
        this._entityType = "";
        this._method = "GetZatcaShiftDetails";
        this._parameters = {  };
        this._isAction = true;
        this._returnType = null;
        this._isReturnTypeCollection = false;
        
      }
  }

}

export namespace Cashier {
  // Entity Set Cashier
  export class GetAllCashiersResponse extends DataServiceResponse {
    public result: Entities.Cashier[];
  }

  export class GetAllCashiersRequest<TResponse extends GetAllCashiersResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(StoreNumber: string) {
        super();

        this._entitySet = "Cashier";
        this._entityType = "Cashier";
        this._method = "GetAllCashiers";
        this._parameters = { StoreNumber: StoreNumber };
        this._isAction = true;
        this._returnType = Entities.Cashier;
        this._isReturnTypeCollection = true;
        
      }
  }

  export class ValidateCashierResponse extends DataServiceResponse {
    public result: Entities.ValidateCashierResponse;
  }

  export class ValidateCashierRequest<TResponse extends ValidateCashierResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(cashierIn: string, cashierOut: string) {
        super();

        this._entitySet = "Cashier";
        this._entityType = "Cashier";
        this._method = "ValidateCashier";
        this._parameters = { cashierIn: cashierIn, cashierOut: cashierOut };
        this._isAction = true;
        this._returnType = Entities.ValidateCashierResponse;
        this._isReturnTypeCollection = false;
        
      }
  }

}

export namespace PlanetIntegration {
  // Entity Set PlanetIntegration
  export class SavePlanetIntegrationDetailsResponse extends DataServiceResponse {
    public result: Entities.SavePlanetIntegrationDataResponse;
  }

  export class SavePlanetIntegrationDetailsRequest<TResponse extends SavePlanetIntegrationDetailsResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(planetIntegration: Entities.PlanetIntegration) {
        super();

        this._entitySet = "PlanetIntegration";
        this._entityType = "PlanetIntegration";
        this._method = "SavePlanetIntegrationDetails";
        this._parameters = { planetIntegration: planetIntegration };
        this._isAction = true;
        this._returnType = Entities.SavePlanetIntegrationDataResponse;
        this._isReturnTypeCollection = false;
        
      }
  }

  export class GetPlanetIntegrationDetailsResponse extends DataServiceResponse {
    public result: Entities.PlanetIntegration;
  }

  export class GetPlanetIntegrationDetailsRequest<TResponse extends GetPlanetIntegrationDetailsResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(transactionId: string) {
        super();

        this._entitySet = "PlanetIntegration";
        this._entityType = "PlanetIntegration";
        this._method = "GetPlanetIntegrationDetails";
        this._parameters = { transactionId: transactionId };
        this._isAction = true;
        this._returnType = Entities.PlanetIntegration;
        this._isReturnTypeCollection = false;
        
      }
  }

  export class UpdatePlanetIntegrationDetailsResponse extends DataServiceResponse {
    public result: Entities.UpdatePlanetIntegrationDataResponse;
  }

  export class UpdatePlanetIntegrationDetailsRequest<TResponse extends UpdatePlanetIntegrationDetailsResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(planetIntegration: Entities.PlanetIntegration) {
        super();

        this._entitySet = "PlanetIntegration";
        this._entityType = "PlanetIntegration";
        this._method = "UpdatePlanetIntegrationDetails";
        this._parameters = { planetIntegration: planetIntegration };
        this._isAction = true;
        this._returnType = Entities.UpdatePlanetIntegrationDataResponse;
        this._isReturnTypeCollection = false;
        
      }
  }

  export class GetDocumentTypeResponse extends DataServiceResponse {
    public result: string[];
  }

  export class GetDocumentTypeRequest<TResponse extends GetDocumentTypeResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor() {
        super();

        this._entitySet = "PlanetIntegration";
        this._entityType = "PlanetIntegration";
        this._method = "GetDocumentType";
        this._parameters = {  };
        this._isAction = true;
        this._returnType = null;
        this._isReturnTypeCollection = true;
        
      }
  }

  export class GetGenderTypeResponse extends DataServiceResponse {
    public result: string[];
  }

  export class GetGenderTypeRequest<TResponse extends GetGenderTypeResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor() {
        super();

        this._entitySet = "PlanetIntegration";
        this._entityType = "PlanetIntegration";
        this._method = "GetGenderType";
        this._parameters = {  };
        this._isAction = true;
        this._returnType = null;
        this._isReturnTypeCollection = true;
        
      }
  }

  export class GetPlanetIntegrationDataListResponse extends DataServiceResponse {
    public result: Entities.PlanetIntegration[];
  }

  export class GetPlanetIntegrationDataListRequest<TResponse extends GetPlanetIntegrationDataListResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(searchText: string, size: number, skip: number) {
        super();

        this._entitySet = "PlanetIntegration";
        this._entityType = "PlanetIntegration";
        this._method = "GetPlanetIntegrationDataList";
        this._parameters = { searchText: searchText, size: size, skip: skip };
        this._isAction = true;
        this._returnType = Entities.PlanetIntegration;
        this._isReturnTypeCollection = true;
        
      }
  }

  export class SendPlanetIntegrationResponse extends DataServiceResponse {
    public result: Entities.SendDataPlanetIntegrationResponse;
  }

  export class SendPlanetIntegrationRequest<TResponse extends SendPlanetIntegrationResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(transactionId: string) {
        super();

        this._entitySet = "PlanetIntegration";
        this._entityType = "PlanetIntegration";
        this._method = "SendPlanetIntegration";
        this._parameters = { transactionId: transactionId };
        this._isAction = true;
        this._returnType = Entities.SendDataPlanetIntegrationResponse;
        this._isReturnTypeCollection = false;
        
      }
  }

  export class CancelPlanetIntegrationResponse extends DataServiceResponse {
    public result: Entities.CancelDataPlanetIntegrationResponse;
  }

  export class CancelPlanetIntegrationRequest<TResponse extends CancelPlanetIntegrationResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(transactionId: string) {
        super();

        this._entitySet = "PlanetIntegration";
        this._entityType = "PlanetIntegration";
        this._method = "CancelPlanetIntegration";
        this._parameters = { transactionId: transactionId };
        this._isAction = true;
        this._returnType = Entities.CancelDataPlanetIntegrationResponse;
        this._isReturnTypeCollection = false;
        
      }
  }

  export class GetTaxFreeCodeResponse extends DataServiceResponse {
    public result: Entities.GetTaxFreeCodeResponse;
  }

  export class GetTaxFreeCodeRequest<TResponse extends GetTaxFreeCodeResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(transactionId: string) {
        super();

        this._entitySet = "PlanetIntegration";
        this._entityType = "PlanetIntegration";
        this._method = "GetTaxFreeCode";
        this._parameters = { transactionId: transactionId };
        this._isAction = true;
        this._returnType = Entities.GetTaxFreeCodeResponse;
        this._isReturnTypeCollection = false;
        
      }
  }

}

export namespace StaffDiscount {
  // Entity Set StaffDiscount
  export class GetStaffDiscountResponse extends DataServiceResponse {
    public result: Entities.StaffDiscount;
  }

  export class GetStaffDiscountRequest<TResponse extends GetStaffDiscountResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(StaffId: string) {
        super();

        this._entitySet = "StaffDiscount";
        this._entityType = "StaffDiscount";
        this._method = "GetStaffDiscount";
        this._parameters = { StaffId: StaffId };
        this._isAction = true;
        this._returnType = Entities.StaffDiscount;
        this._isReturnTypeCollection = false;
        
      }
  }

  export class UpdateStaffDiscountLimitResponse extends DataServiceResponse {
    public result: string;
  }

  export class UpdateStaffDiscountLimitRequest<TResponse extends UpdateStaffDiscountLimitResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(StaffId: string, DiscountAmount: number, TransactionId: string, TransactionAmount: number) {
        super();

        this._entitySet = "StaffDiscount";
        this._entityType = "StaffDiscount";
        this._method = "UpdateStaffDiscountLimit";
        this._parameters = { StaffId: StaffId, DiscountAmount: DiscountAmount, TransactionId: TransactionId, TransactionAmount: TransactionAmount };
        this._isAction = true;
        this._returnType = null;
        this._isReturnTypeCollection = false;
        
      }
  }

  export class RemoveDiscountResponse extends DataServiceResponse {
    public result: string;
  }

  export class RemoveDiscountRequest<TResponse extends RemoveDiscountResponse> extends DataServiceRequest<TResponse> {
    /**
     * Constructor
     */
      public constructor(CartId: string, DiscountCode: string) {
        super();

        this._entitySet = "StaffDiscount";
        this._entityType = "StaffDiscount";
        this._method = "RemoveDiscount";
        this._parameters = { CartId: CartId, DiscountCode: DiscountCode };
        this._isAction = true;
        this._returnType = null;
        this._isReturnTypeCollection = false;
        
      }
  }

}
