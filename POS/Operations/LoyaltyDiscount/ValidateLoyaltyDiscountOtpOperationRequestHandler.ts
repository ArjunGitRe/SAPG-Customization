import { ExtensionOperationRequestType, ExtensionOperationRequestHandlerBase } from "PosApi/Create/Operations";
import ValidateLoyaltyDiscountOtpOperationResponse from "./ValidateLoyaltyDiscountOtpOperationResponse";
import { ClientEntities, ProxyEntities } from "PosApi/Entities";
import {
    IAlphanumericInputDialogOptions, ShowAlphanumericInputDialogClientRequest,
    ShowAlphanumericInputDialogClientResponse, ShowMessageDialogClientRequest,
    ShowMessageDialogClientResponse
} from "PosApi/Consume/Dialogs";
import ValidateLoyaltyDiscountOtpOperationRequest from "./ValidateLoyaltyDiscountOtpOperationRequest";
import {
    AddAffiliationOperationRequest, AddAffiliationOperationResponse,
    GetCurrentCartClientRequest, GetCurrentCartClientResponse,
    SaveExtensionPropertiesOnCartClientRequest
} from "PosApi/Consume/Cart";
import { StoreOperations } from "../../DataService/DataServiceRequests.g";
import { GetDeviceConfigurationClientRequest, GetDeviceConfigurationClientResponse } from "PosApi/Consume/Device";



export default class ValidateLoyaltyDiscountOtpOperationRequestHandler<TResponse extends ValidateLoyaltyDiscountOtpOperationResponse>
    extends ExtensionOperationRequestHandlerBase<TResponse> {

    dialogueTitle: string = "Loyalty Customer Discount";

    supportedRequestType(): ExtensionOperationRequestType<TResponse> {
        return ValidateLoyaltyDiscountOtpOperationRequest;
    }

    executeAsync(request: ValidateLoyaltyDiscountOtpOperationRequest<TResponse>):
        Promise<ClientEntities.ICancelableDataResult<TResponse>> {
        let cart: ProxyEntities.Cart = null;
        let correlationId: string = this.context.logger.getNewCorrelationId();
        return this.getCurrentCart(correlationId)
            .then((cartResp: ClientEntities.ICancelableDataResult<GetCurrentCartClientResponse>) => {
                if (cartResp != null && cartResp.data.result.CustomerId != null && cartResp.data.result.CustomerId != "") {
                    let extnProperties: ProxyEntities.CommerceProperty[] = [];
                    let loyaltyDiscountUsed: ProxyEntities.CommerceProperty =
                        Commerce.ArrayExtensions.firstOrUndefined(extnProperties, (property: ProxyEntities.CommerceProperty) => {
                            return property.Key === "TSCLOYALTYDISCOUNTUSED";
                        });
                    if (loyaltyDiscountUsed == null || loyaltyDiscountUsed == undefined || loyaltyDiscountUsed.Value == 0) {
                        cart = cartResp.data.result;
                        let interReq: StoreOperations.InternationalCustomerCheckAsyncRequest<StoreOperations.InternationalCustomerCheckAsyncResponse>
                            = new StoreOperations.InternationalCustomerCheckAsyncRequest<StoreOperations.InternationalCustomerCheckAsyncResponse>(cartResp.data.result.CustomerId);
                        return this.context.runtime.executeAsync(interReq)
                            .then((interResp: ClientEntities.ICancelableDataResult<StoreOperations.InternationalCustomerCheckAsyncResponse>) => {
                                if (interResp.data.result.IsInternationalCustomer) {
                                    let getInternationalCustAff: StoreOperations.GetInternationalCustomerLoyaltyDiscountRequest<StoreOperations.GetInternationalCustomerLoyaltyDiscountResponse>
                                        = new StoreOperations.GetInternationalCustomerLoyaltyDiscountRequest<StoreOperations.GetInternationalCustomerLoyaltyDiscountResponse>();
                                    return this.context.runtime.executeAsync(getInternationalCustAff)
                                        .then((getIntCustDiscountResp: ClientEntities.ICancelableDataResult<StoreOperations.GetInternationalCustomerLoyaltyDiscountResponse>) => {
                                            if (getIntCustDiscountResp.data.result == "") {
                                                return this.showMessage("Discount code is not configured for international customers");
                                            } else {
                                                let discStatus: StoreOperations.GetCustomerDetailsRequest<StoreOperations.GetCustomerDetailsResponse> =
                                                    new StoreOperations.GetCustomerDetailsRequest<StoreOperations.GetCustomerDetailsResponse>(cartResp.data.result.CustomerId);
                                                this.context.runtime.executeAsync(discStatus)
                                                    .then((discResp: ClientEntities.ICancelableDataResult<StoreOperations.GetCustomerDetailsResponse>) => {
                                                        if (discResp.data.result.CustAdditionalInfo.InternationalLoyaltyPromotion == 1) {
                                                            return this.showMessage("Discount Already Used...!!");

                                                        }
                                                        else {
                                                            return this.handleInternationalCustomer(getIntCustDiscountResp.data.result);
                                                        }
                                                    });
                                                return { canceled: false, data: null };
                                            }
                                        });
                                } else {
                                    return this.handleNonInternationalCustomer(cart);
                                }
                            })
                            .then(() => {
                                return { canceled: false, data: null };
                            })
                            .catch(() => {
                                // Handle errors here if needed

                                return { canceled: true, data: null };
                            });
                    } else {
                        return this.showMessage("Discount Already Added").then(() => {
                            return { canceled: true, data: null };
                        });
                    }
                } else {
                    return this.showMessage("Add customer").then(() => {
                        return { canceled: true, data: null };
                    });
                }
            });
    }


    handleInternationalCustomer(affilationName: string) {
        let affiliations: string[] = [affilationName];
        let addAffiliationReq: AddAffiliationOperationRequest<AddAffiliationOperationResponse>
            = new AddAffiliationOperationRequest<AddAffiliationOperationResponse>(affiliations, [], this.context.logger.getNewCorrelationId());

        return this.context.runtime.executeAsync(addAffiliationReq)
            .then((affResp: ClientEntities.ICancelableDataResult<AddAffiliationOperationResponse>) => {
                let intDiscountUsedProperty: ProxyEntities.CommerceProperty = {
                    Key: "TSCLOYALTYINTERNATIONALDISCOUNTUSED",
                    Value: <ProxyEntities.CommercePropertyValue>{ IntegerValue: 1 }
                };

                let loyaltyDiscountUsedProperty: ProxyEntities.CommerceProperty = {
                    Key: "TSCLOYALTYDISCOUNTUSED",
                    Value: <ProxyEntities.CommercePropertyValue>{ IntegerValue: 1 }
                };

                return this.context.runtime.executeAsync(new SaveExtensionPropertiesOnCartClientRequest([intDiscountUsedProperty, loyaltyDiscountUsedProperty]))
                    .then(() => {
                        return this.showMessage("Discount applied");
                    });
            });
    }



    handleNonInternationalCustomer(cart: ProxyEntities.Cart) {
        let discStatus: StoreOperations.GetCustomerDetailsRequest<StoreOperations.GetCustomerDetailsResponse> =
            new StoreOperations.GetCustomerDetailsRequest<StoreOperations.GetCustomerDetailsResponse>(cart.CustomerId);
       return  this.context.runtime.executeAsync(discStatus)
            .then((discResp: ClientEntities.ICancelableDataResult<StoreOperations.GetCustomerDetailsResponse>) => {
                if (discResp.data.result.CustAdditionalInfo.LoyaltyPromotion == 0)
                {
                    let correlationId: string = this.context.logger.getNewCorrelationId();
                    let deviceReq: GetDeviceConfigurationClientRequest<GetDeviceConfigurationClientResponse> = new
                        GetDeviceConfigurationClientRequest<GetDeviceConfigurationClientResponse>(correlationId)
                    return this.context.runtime.executeAsync(deviceReq)

                        .then((response: ClientEntities.ICancelableDataResult<GetDeviceConfigurationClientResponse>) => {

                            let redemptionOtpEnabled: ProxyEntities.CommerceProperty[] = response.data.result.ExtensionProperties.filter((extension: ProxyEntities.CommerceProperty) => {
                                if (extension.Key === "TSC_LOYALTY_POINTS_REDEMPTION_OTP_ENABLED") {
                                    return extension.Value.StringValue;
                                }
                                else {
                                    return null;
                                }

                            });

                            if (redemptionOtpEnabled ===undefined ||redemptionOtpEnabled[0].Value.StringValue == "1") {
                                let otp: string = "";
                                let textCouponCode: IAlphanumericInputDialogOptions = {
                                    title: "Enter OTP",
                                    numPadLabel: "",
                                    subTitle: "Sms OTP",
                                    enableBarcodeScanner: false
                                };

                                let couponNumberRequest: ShowAlphanumericInputDialogClientRequest<ShowAlphanumericInputDialogClientResponse> =
                                    new ShowAlphanumericInputDialogClientRequest<ShowAlphanumericInputDialogClientResponse>(textCouponCode);

                                return this.context.runtime.executeAsync(couponNumberRequest)
                                    .then((numpadResp: ClientEntities.ICancelableDataResult<ShowAlphanumericInputDialogClientResponse>) => {
                                        otp = numpadResp.data.result.value;
                                        let inputReq: StoreOperations.ValidateDiscountOtpAsyncRequest<StoreOperations.ValidateDiscountOtpAsyncResponse> =
                                            new StoreOperations.ValidateDiscountOtpAsyncRequest<StoreOperations.ValidateDiscountOtpAsyncResponse>(cart.CustomerId, otp);
                                        return this.context.runtime.executeAsync(inputReq)
                                    })
                                    .then((valResp: ClientEntities.ICancelableDataResult<StoreOperations.ValidateDiscountOtpAsyncResponse>) => {
                                        if (valResp.data.result.Valid) {
                                            return this.addAffiliationForNonInternationalCustomer(valResp.data.result.Affiliation, otp);

                                        } else {
                                            return this.showMessage(valResp.data.result.Message);
                                        }
                                    })
                                    .catch((exception: any) => {

                                        return this.showMessage("Discount Validation Failed");

                                    });
                            }
                            else {
                                let inputReq: StoreOperations.ValidateDiscountOtpAsyncRequest<StoreOperations.ValidateDiscountOtpAsyncResponse> =
                                    new StoreOperations.ValidateDiscountOtpAsyncRequest<StoreOperations.ValidateDiscountOtpAsyncResponse>(cart.CustomerId, "");
                                return this.context.runtime.executeAsync(inputReq)
                                    .then((valResp: ClientEntities.ICancelableDataResult<StoreOperations.ValidateDiscountOtpAsyncResponse>) => {

                                        return this.addAffiliationForNonInternationalCustomer(valResp.data.result.Affiliation, "");
                                    })


                            }
                        });
                }
                else {
                    return this.showMessage("Discount already used");
                }
            });
    }


    addAffiliationForNonInternationalCustomer(affilation: ProxyEntities.Affiliation[], otp: string) {
        //let affiliation: ProxyEntities.Affiliation[] = [affilationName];
        let otpExtensionProperty: ProxyEntities.CommerceProperty = {
            Key: "TSCLOYALTYDISCOUNTOTP",
            Value: <ProxyEntities.CommercePropertyValue>{ StringValue: otp }
        };

        let loyaltyDiscountUsedProperty: ProxyEntities.CommerceProperty = {
            Key: "TSCLOYALTYDISCOUNTUSED",
            Value: <ProxyEntities.CommercePropertyValue>{ IntegerValue: 1 }
        };

        let loyaltyAffiliationExtension: ProxyEntities.CommerceProperty = {
            Key: "TSCDISCOUNTAFFILIATION",
            Value: <ProxyEntities.CommercePropertyValue>{ LongValue: affilation[0].RecordId }
        };

        return this.getCurrentCart(this.context.logger.getNewCorrelationId())
            .then((cartResp: ClientEntities.ICancelableDataResult<GetCurrentCartClientResponse>) => {
                //let affiliationId: string = cartResp.data.result.AffiliationLines[0].AffiliationId;
                let affReq: AddAffiliationOperationRequest<AddAffiliationOperationResponse>
                    = new AddAffiliationOperationRequest<AddAffiliationOperationResponse>([], affilation, this.context.logger.getNewCorrelationId());

                return this.context.runtime.executeAsync(affReq)
                    .then((affResp: ClientEntities.ICancelableDataResult<AddAffiliationOperationResponse>) => {
                        return this.context.runtime.executeAsync(new SaveExtensionPropertiesOnCartClientRequest([otpExtensionProperty, loyaltyDiscountUsedProperty, loyaltyAffiliationExtension]))
                            //.then(() => {
                            //    let passCartreq: StoreOperations.GetCurrentCartAffiliationsRequest<StoreOperations.GetCurrentCartAffiliationsResponse> =
                            //        new StoreOperations.GetCurrentCartAffiliationsRequest<StoreOperations.GetCurrentCartAffiliationsResponse>();
                            //    return this.context.runtime.executeAsync(passCartreq)
                            .then(() => {
                                return this.showMessage("Discount applied");
                            });
                        // });
                    });
            })
            .catch(() => {

                return this.showMessage("Error occurred while applying discount");
            });
    }



    getCurrentCart(correlationId: string): Promise<ClientEntities.ICancelableDataResult<GetCurrentCartClientResponse>> {
        let getCurrentCartReq: GetCurrentCartClientRequest<GetCurrentCartClientResponse> =
            new GetCurrentCartClientRequest<GetCurrentCartClientResponse>(correlationId);

        return new Promise((resolve, reject) => {
            this.context.runtime.executeAsync(getCurrentCartReq)
                .then((cartResp: ClientEntities.ICancelableDataResult<GetCurrentCartClientResponse>) => {
                    resolve(cartResp);
                })
                .catch((error) => {
                    reject(error);
                });
        });
    }


    showMessage(message: string) {
        let dialogOptions: ClientEntities.Dialogs.IMessageDialogOptions = {
            title: this.dialogueTitle,
            subTitle: "",
            showCloseX: true,
            message: message
        };
        let messageReq: ShowMessageDialogClientRequest<ShowMessageDialogClientResponse>
            = new ShowMessageDialogClientRequest<ShowMessageDialogClientResponse>(dialogOptions, this.context.logger.getNewCorrelationId());
        return this.context.runtime.executeAsync(messageReq);
    }

}

