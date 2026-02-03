
import { GetCustomerClientRequest, GetCustomerClientResponse } from "PosApi/Consume/Customer";
import { GetDeviceConfigurationClientRequest, GetDeviceConfigurationClientResponse } from "PosApi/Consume/Device";
import {
    IAlphanumericInputDialogOptions,
    IMessageDialogOptions,
    ShowAlphanumericInputDialogClientRequest,
    ShowAlphanumericInputDialogClientResponse,
    ShowMessageDialogClientRequest,
    ShowMessageDialogClientResponse
} from "PosApi/Consume/Dialogs";
import { ClientEntities, ProxyEntities } from "PosApi/Entities";
import * as Triggers from "PosApi/Extend/Triggers/PaymentTriggers";
import { Entities, StoreOperations } from "../DataService/DataServiceRequests.g";
import AdditionalCustomerInfo from "../Models/AdditionalInfo/AdditionalCustomerInfo"
export default class PreAddTenderLineTrigger extends Triggers.PreAddTenderLineTrigger {

    public execute(options: Triggers.IPreAddTenderLineTriggerOptions): Promise<ClientEntities.ICancelable> {
        let correlationId: string = this.context.logger.getNewCorrelationId();

        let deviceReq: GetDeviceConfigurationClientRequest<GetDeviceConfigurationClientResponse> = new
            GetDeviceConfigurationClientRequest<GetDeviceConfigurationClientResponse>(correlationId)
        return this.context.runtime.executeAsync(deviceReq)  

            .then((response: ClientEntities.ICancelableDataResult<GetDeviceConfigurationClientResponse>) => {
                let loyaltyTenderId: ProxyEntities.CommerceProperty[] = response.data.result.ExtensionProperties.filter((extension: ProxyEntities.CommerceProperty) => {
                    if (extension.Key === "TSCLOYALTYTENDERTYPEID") {
                        return extension.Value.StringValue;
                    }
                    else {
                        return null;
                    }

                });

                if (loyaltyTenderId[0].Value.StringValue == options.tenderLine.TenderTypeId) {
                    let otp: string = "";
                    let interReq: StoreOperations.InternationalCustomerCheckAsyncRequest<StoreOperations.InternationalCustomerCheckAsyncResponse> =
                        new StoreOperations.InternationalCustomerCheckAsyncRequest<StoreOperations.InternationalCustomerCheckAsyncResponse>(options.cart.CustomerId);

                    return this.context.runtime.executeAsync(interReq)
                        .then((interResp: ClientEntities.ICancelableDataResult<StoreOperations.InternationalCustomerCheckAsyncResponse>) => {
                            if (interResp.data.result.IsInternationalCustomer) {
                                // Handle the case where IsInternational is true
                                return { canceled: false };
                            }
                            else
                             {

                                let redemptionOtpEnabled: ProxyEntities.CommerceProperty[] = response.data.result.ExtensionProperties.filter((extension: ProxyEntities.CommerceProperty) => {
                                    if (extension.Key === "TSC_LOYALTY_POINTS_REDEMPTION_OTP_ENABLED") {
                                        return extension.Value.StringValue;
                                    }
                                    else {
                                        return null;
                                    }

                                });
                                if (redemptionOtpEnabled ===undefined ||redemptionOtpEnabled[0].Value.StringValue == "1") {
                                    if (options.cart.LoyaltyCardId == options.tenderLine.LoyaltyCardId) {
                                        let cust: GetCustomerClientRequest<GetCustomerClientResponse> = new
                                            GetCustomerClientRequest<GetCustomerClientResponse>(options.cart.CustomerId)
                                        return this.context.runtime.executeAsync(cust)
                                            .then((cust: ClientEntities.ICancelableDataResult<GetCustomerClientResponse>) => {

                                                return this.getadditionalcustinfo(cust)
                                                    .then((additionalInfo: AdditionalCustomerInfo) => {
                                                        if (/*additionalInfo.dateOfBirth.toISOString().slice(0, 10) !== "1900-01-01" &&*/
                                                            additionalInfo.gender !== 0
                                                            && additionalInfo.phone !== ""
                                                            /* && additionalInfo.email !== ""*/
                                                            && additionalInfo.nationality !== "") {
                                                            return this.generateOtpAndSendSms(options)
                                                                .then((loyaltyOtpSmsResp: ClientEntities.ICancelableDataResult<StoreOperations.GenerateLoyaltyPaymentOtpAndSendSmsResponse>) => {

                                                                    let textCouponCode: IAlphanumericInputDialogOptions = {
                                                                        title: "Loyalty payment OTP",
                                                                        numPadLabel: "Enter OTP",
                                                                        subTitle: "",
                                                                        enableBarcodeScanner: false
                                                                    };

                                                                    let couponNumberRequest: ShowAlphanumericInputDialogClientRequest<ShowAlphanumericInputDialogClientResponse> =
                                                                        new ShowAlphanumericInputDialogClientRequest<ShowAlphanumericInputDialogClientResponse>(textCouponCode);
                                                                    return this.context.runtime.executeAsync(couponNumberRequest);

                                                                })
                                                                .then((numpadResp: ClientEntities.ICancelableDataResult<ShowAlphanumericInputDialogClientResponse>) => {
                                                                    otp = numpadResp.data.result.value;
                                                                    let valReq: StoreOperations.ValidateLoyaltyPaymentOtpRequest<StoreOperations.ValidateLoyaltyPaymentOtpResponse> =
                                                                        new StoreOperations.ValidateLoyaltyPaymentOtpRequest<StoreOperations.ValidateLoyaltyPaymentOtpResponse>(options.cart.CustomerId,
                                                                            otp, options.cart.Id, options.cart.LoyaltyCardId, options.tenderLine.Amount);
                                                                    return this.context.runtime.executeAsync(valReq);
                                                                })
                                                                .then((valResp: ClientEntities.ICancelableDataResult<StoreOperations.ValidateLoyaltyPaymentOtpResponse>) => {

                                                                    if (valResp.data.result.Validated) {
                                                                        let updateReq: StoreOperations.UpdateLoyaltyPaymentOTPUsedRequest<StoreOperations.UpdateLoyaltyPaymentOTPUsedResponse> =
                                                                            new StoreOperations.UpdateLoyaltyPaymentOTPUsedRequest<StoreOperations.UpdateLoyaltyPaymentOTPUsedResponse>(options.cart.CustomerId, otp);

                                                                        return this.context.runtime.executeAsync(updateReq)
                                                                            .then((updateResp: ClientEntities.ICancelableDataResult<StoreOperations.UpdateLoyaltyPaymentOTPUsedResponse>) => {
                                                                                return { canceled: false };
                                                                            });
                                                                    } else {
                                                                        let messageDialogOptions: IMessageDialogOptions = {
                                                                            message: valResp.data.result.Message
                                                                        };
                                                                        let errorMessageRequest: ShowMessageDialogClientRequest<ShowMessageDialogClientResponse> =
                                                                            new ShowMessageDialogClientRequest(messageDialogOptions);

                                                                        return this.context.runtime.executeAsync(errorMessageRequest)
                                                                            .then(() => {
                                                                                return { canceled: true };
                                                                            });
                                                                    }
                                                                });
                                                        }
                                                        else {
                                                            let messageDialogOptions: IMessageDialogOptions = {
                                                                title: "Partial Customer Details",
                                                                message: "Mandatory Fields Are Missing"
                                                            };
                                                            let errorMessageRequest: ShowMessageDialogClientRequest<ShowMessageDialogClientResponse> =
                                                                new ShowMessageDialogClientRequest(messageDialogOptions);

                                                            this.context.runtime.executeAsync(errorMessageRequest)
                                                            return Promise.resolve({ canceled: true });

                                                        }
                                                    })
                                            });
                                    }
                                    else {
                                        let messageDialogOptions: IMessageDialogOptions = {
                                            title: "Oops!",
                                            message: "Loyalty Card Changed"
                                        };
                                        let errorMessageRequest: ShowMessageDialogClientRequest<ShowMessageDialogClientResponse> =
                                            new ShowMessageDialogClientRequest(messageDialogOptions);

                                        this.context.runtime.executeAsync(errorMessageRequest)
                                        return Promise.resolve({ canceled: true });
                                    }
                                }
                                return Promise.resolve({ canceled: false });
                            }
                          

                        });
                }
                else {
                    return Promise.resolve({ canceled: false });
                }
            });
    }

    generateOtpAndSendSms(options: Triggers.IPreAddTenderLineTriggerOptions) {
        let loyaltyPaymentOtpModel: Entities.LoyaltyPaymentOtp = new Entities.LoyaltyPaymentOtp();
        loyaltyPaymentOtpModel.TransactionId = options.cart.Id;
        loyaltyPaymentOtpModel.CustomerId = options.cart.CustomerId;
        loyaltyPaymentOtpModel.LoyaltyCardId = options.cart.LoyaltyCardId;
        loyaltyPaymentOtpModel.AmountPaid = options.tenderLine.Amount;
        loyaltyPaymentOtpModel.Otp = "";
        loyaltyPaymentOtpModel.TerminalId = options.cart.TerminalId;
        loyaltyPaymentOtpModel.StoreId = "";
        loyaltyPaymentOtpModel.DataAreaId = "";
        loyaltyPaymentOtpModel.CreatedDate = new Date();
        loyaltyPaymentOtpModel.CreatedStaff = options.cart.StaffId;

        let loyaltyOtpReq: StoreOperations.GenerateLoyaltyPaymentOtpAndSendSmsRequest<StoreOperations.GenerateLoyaltyPaymentOtpAndSendSmsResponse> = new
            StoreOperations.GenerateLoyaltyPaymentOtpAndSendSmsRequest<StoreOperations.GenerateLoyaltyPaymentOtpAndSendSmsResponse>(loyaltyPaymentOtpModel, options.cart.CustomerId);
        return this.context.runtime.executeAsync(loyaltyOtpReq);
    }


    getadditionalcustinfo(response: ClientEntities.ICancelableDataResult<GetCustomerClientResponse>): Promise<AdditionalCustomerInfo> {
        let additionalInfo: AdditionalCustomerInfo = {
            gender: null,
            dateOfBirth: null,
            nationality: null,
            phone: null,
            email: null
        };

        return new Promise((resolve, reject) => {
            let custDetails: StoreOperations.GetCustomerDetailsRequest<StoreOperations.GetCustomerDetailsResponse> = new
                StoreOperations.GetCustomerDetailsRequest<StoreOperations.GetCustomerDetailsResponse>(response.data.result.AccountNumber);
            this.context.runtime.executeAsync(custDetails)
                .then((resp: ClientEntities.ICancelableDataResult<StoreOperations.GetCustomerDetailsResponse>) => {
                    additionalInfo.email = response.data.result.Email;
                    additionalInfo.phone = response.data.result.Phone;
                    additionalInfo.gender = resp.data.result.CustAdditionalInfo.Gender;
                    additionalInfo.dateOfBirth = resp.data.result.CustAdditionalInfo.DateOfBirth;
                    additionalInfo.nationality = resp.data.result.CustAdditionalInfo.Nationality;
                    resolve(additionalInfo);
                })
                .catch((error) => {
                    reject(error);
                });
        });
    }



}


