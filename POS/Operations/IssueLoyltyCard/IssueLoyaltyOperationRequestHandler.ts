
import { AddLoyaltyCardToCartOperationRequest, AddLoyaltyCardToCartOperationResponse, GetCurrentCartClientRequest, GetCurrentCartClientResponse, RefreshCartClientRequest, RefreshCartClientResponse } from "PosApi/Consume/Cart";
import { GetCustomerClientRequest, GetCustomerClientResponse } from "PosApi/Consume/Customer";
import { IAlphanumericInputDialogOptions, ShowAlphanumericInputDialogClientRequest, ShowAlphanumericInputDialogClientResponse, ShowMessageDialogClientRequest, ShowMessageDialogClientResponse } from "PosApi/Consume/Dialogs";
import { IssueLoyaltyCardOperationRequest, IssueLoyaltyCardOperationResponse} from "PosApi/Consume/StoreOperations";

import { ExtensionOperationRequestHandlerBase, ExtensionOperationRequestType } from "PosApi/Create/Operations";
import { ClientEntities } from "PosApi/Entities";
import { StoreOperations } from "../../DataService/DataServiceRequests.g";
import IssueLoyaltyOperationRequest from "./IssueLoyaltyOperationRequest";
import IssueLoyaltyOperationResponse from "./IssueLoyaltyOperationResponse";

export default class IssueLoyaltyOperationRequestHandler<TResponse extends IssueLoyaltyOperationResponse>
    extends ExtensionOperationRequestHandlerBase<TResponse> {
    supportedRequestType(): ExtensionOperationRequestType<TResponse> {
        return IssueLoyaltyOperationRequest;
    }
executeAsync(request: IssueLoyaltyOperationRequest<TResponse>):
    Promise<ClientEntities.ICancelableDataResult<TResponse>> {

    let getCurrentCartReq: GetCurrentCartClientRequest<GetCurrentCartClientResponse> =
        new GetCurrentCartClientRequest<GetCurrentCartClientResponse>();

    return this.context.runtime.executeAsync(getCurrentCartReq)
        .then((cartResp: ClientEntities.ICancelableDataResult<GetCurrentCartClientResponse>) => {

            if (cartResp.data.result.CustomerId && cartResp.data.result.CustomerId !== "") {
                let custReq: GetCustomerClientRequest<GetCustomerClientResponse> =
                    new GetCustomerClientRequest<GetCustomerClientResponse>(cartResp.data.result.CustomerId);

                return this.context.runtime.executeAsync(custReq)
                    .then((custResp: ClientEntities.ICancelableDataResult<GetCustomerClientResponse>) => {
          
                        if (custResp.data.result.AccountNumber) {
                            let loyaltyCard: StoreOperations.GetLoyaltyCardDataRequest<StoreOperations.GetLoyaltyCardDataResponse> =
                                new StoreOperations.GetLoyaltyCardDataRequest<StoreOperations.GetLoyaltyCardDataResponse>(custResp.data.result.AccountNumber);

                            return this.context.runtime.executeAsync(loyaltyCard)
                                .then((loyaltyResp: ClientEntities.ICancelableDataResult<StoreOperations.GetLoyaltyCardDataResponse>) => {

                                    if (loyaltyResp.data.result.LoyaltyCard.length === 0) {
                                        let textCouponCode: IAlphanumericInputDialogOptions = {
                                            title: "Issue Loyalty Card",
                                            numPadLabel: "Card ID",
                                            subTitle: "",
                                            enableBarcodeScanner: false,
                                            defaultValue: custResp.data.result.Phone
                                        };

                                        let couponNumberRequest: ShowAlphanumericInputDialogClientRequest<ShowAlphanumericInputDialogClientResponse> =
                                            new ShowAlphanumericInputDialogClientRequest<ShowAlphanumericInputDialogClientResponse>(textCouponCode);

                                        return this.context.runtime.executeAsync(couponNumberRequest)
                                            .then((numpadResp: ClientEntities.ICancelableDataResult<ShowAlphanumericInputDialogClientResponse>) => {

                                                let issueLoyalty: IssueLoyaltyCardOperationRequest =
                                                    new IssueLoyaltyCardOperationRequest(request.correlationId, numpadResp.data.result.value, custResp.data.result.AccountNumber);

                                                return this.context.runtime.executeAsync(issueLoyalty)
                                                    .then((issueResp: ClientEntities.ICancelableDataResult<IssueLoyaltyCardOperationResponse>) => {
                                                        let refresh: RefreshCartClientRequest<RefreshCartClientResponse> =
                                                            new RefreshCartClientRequest<RefreshCartClientResponse>();

                                                        return this.context.runtime.executeAsync(refresh)
                                                            .then(() => {
                                                                let addloyalty: AddLoyaltyCardToCartOperationRequest<AddLoyaltyCardToCartOperationResponse> = new
                                                                    AddLoyaltyCardToCartOperationRequest<AddLoyaltyCardToCartOperationResponse>("", issueResp.data.loyaltyCard.CardNumber)
                                                                return this.context.runtime.executeAsync(addloyalty)
                                                                    .then(() => {
                                                                        this.message("Card Issued", "Your Cardnumber is" + "::" + issueResp.data.loyaltyCard.CardNumber);
                                                                        return Promise.resolve({ canceled: false, data: null });
                                                                    });                                                                
                                                            })
                                                            .catch((error: any) => {
                                                                this.message("Failed", error);
                                                                return Promise.resolve({ canceled: true, data: null });
                                                            });
                                                    })
                                                    .catch((error: any) => {
                                                        this.message("Failed", error);
                                                        return Promise.resolve({ canceled: true, data: null });
                                                    });
                                            });
                                    } else {
                                        this.message("Error", "Multiple Cards Not allowed");
                                        return Promise.resolve({ canceled: true, data: null });
                                    }
                                });
                        } else {
                            this.message("Error", "Invalid Customer Account Number");
                            return Promise.resolve({ canceled: true, data: null });
                        }
                    });
            } else {
                this.message("Error", "Add Customer");
                return Promise.resolve({ canceled: true, data: null });
            }
        });
}


    message(title:string,text:string) {
        let dialogOptions: ClientEntities.Dialogs.IMessageDialogOptions = {
            title: title,
            subTitle: "",
            showCloseX: true,
            message: text
        };
        let messageReq: ShowMessageDialogClientRequest<ShowMessageDialogClientResponse>
            = new ShowMessageDialogClientRequest<ShowMessageDialogClientResponse>(dialogOptions, this.context.logger.getNewCorrelationId());
        this.context.runtime.executeAsync(messageReq);
    }

    
}
