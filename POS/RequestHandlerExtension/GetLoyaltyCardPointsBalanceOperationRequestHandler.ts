import { GetCurrentCartClientRequest, GetCurrentCartClientResponse } from "PosApi/Consume/Cart";
import { IAlphanumericInputDialogOptions, ShowAlphanumericInputDialogClientRequest, ShowAlphanumericInputDialogClientResponse, ShowMessageDialogClientRequest, ShowMessageDialogClientResponse } from "PosApi/Consume/Dialogs";
import { LoyaltyCardPointsBalanceOperationRequest, LoyaltyCardPointsBalanceOperationResponse } from "PosApi/Consume/StoreOperations";
import { ClientEntities } from "PosApi/Entities";
import { LoyaltyCardPointsBalanceOperationRequestHandler } from "PosApi/Extend/RequestHandlers/StoreOperationsRequestHandlers";
import { StoreOperations } from "../DataService/DataServiceRequests.g";

import DisplayLoyaltyPointsDialog from "../Dialogs/LoyaltyPoints/DisplayLoyaltyPointsDialog";

export default class GetLoyaltyCardPointsBalanceOperationRequestHandler extends LoyaltyCardPointsBalanceOperationRequestHandler {
    public executeAsync(request: LoyaltyCardPointsBalanceOperationRequest<LoyaltyCardPointsBalanceOperationResponse>): Promise<ClientEntities.ICancelableDataResult<LoyaltyCardPointsBalanceOperationResponse>> {
        let cardId: string = request.loyaltyCardId;

        if (cardId == undefined || cardId == "") {
            let cart: GetCurrentCartClientRequest<GetCurrentCartClientResponse> = new GetCurrentCartClientRequest<GetCurrentCartClientResponse>();
            return this.context.runtime.executeAsync(cart)
                .then((resp: ClientEntities.ICancelableDataResult<GetCurrentCartClientResponse>) => {
                    cardId = resp.data.result.LoyaltyCardId;

                    if (cardId == undefined || cardId == "") {
                        let textCouponCode: IAlphanumericInputDialogOptions = {
                            title: "Loyalty Card",
                            numPadLabel: "Card ID",
                            subTitle: "",
                            enableBarcodeScanner: false,
                            defaultValue: ""
                        };

                        let couponNumberRequest: ShowAlphanumericInputDialogClientRequest<ShowAlphanumericInputDialogClientResponse> =
                            new ShowAlphanumericInputDialogClientRequest<ShowAlphanumericInputDialogClientResponse>(textCouponCode);


                        return this.context.runtime.executeAsync(couponNumberRequest)
                            .then((numpadResp: ClientEntities.ICancelableDataResult<ShowAlphanumericInputDialogClientResponse>) => {
                                cardId = numpadResp.data.result.value;

                                // Proceed with the GetLoyaltyCardDetailsRequest after cardId is assigned
                                let loyaltyDetails: StoreOperations.GetLoyaltyCardDetailsRequest<StoreOperations.GetLoyaltyCardDetailsResponse> =
                                    new StoreOperations.GetLoyaltyCardDetailsRequest<StoreOperations.GetLoyaltyCardDetailsResponse>(cardId);

                                return this.context.runtime.executeAsync(loyaltyDetails);
                            });
                    }

                    // Proceed with the GetLoyaltyCardDetailsRequest after cardId is assigned
                    let loyaltyDetails: StoreOperations.GetLoyaltyCardDetailsRequest<StoreOperations.GetLoyaltyCardDetailsResponse> =
                        new StoreOperations.GetLoyaltyCardDetailsRequest<StoreOperations.GetLoyaltyCardDetailsResponse>(cardId);

                    return this.context.runtime.executeAsync(loyaltyDetails);
                })
                .then((loyaltyResp: ClientEntities.ICancelableDataResult<StoreOperations.GetLoyaltyCardDetailsResponse>) => {
                    if (loyaltyResp.data.result != null || loyaltyResp.data.result!= undefined) {
                        let detailsMessage: DisplayLoyaltyPointsDialog = new DisplayLoyaltyPointsDialog();
                        detailsMessage.open(cardId, loyaltyResp.data.result.CustomerAccount);

                        // Correct the return type here
                        return Promise.resolve({
                            canceled: false,
                            data: {} as LoyaltyCardPointsBalanceOperationResponse,
                        });
                    }
                    else {
                        let messageOptions: ClientEntities.Dialogs.IMessageDialogOptions = {
                            title: "OOPS..!",
                            message: "Invalid Card...."
                        };

                        let messageRequest: ShowMessageDialogClientRequest<ShowMessageDialogClientResponse>
                            = new ShowMessageDialogClientRequest<ShowMessageDialogClientResponse>(messageOptions);

                        this.context.runtime.executeAsync(messageRequest);
                        return Promise.resolve({
                            canceled: false,
                            data: {} as LoyaltyCardPointsBalanceOperationResponse,
                        });
                    }
                });
        }
        
        

        // If cardId is not undefined or empty, proceed with the GetLoyaltyCardDetailsRequest immediately
        let loyaltyDetails: StoreOperations.GetLoyaltyCardDetailsRequest<StoreOperations.GetLoyaltyCardDetailsResponse> =
            new StoreOperations.GetLoyaltyCardDetailsRequest<StoreOperations.GetLoyaltyCardDetailsResponse>(cardId);

        return this.context.runtime.executeAsync(loyaltyDetails)
            .then((loyaltyResp: ClientEntities.ICancelableDataResult<StoreOperations.GetLoyaltyCardDetailsResponse>) => {
                let detailsMessage: DisplayLoyaltyPointsDialog = new DisplayLoyaltyPointsDialog();
                detailsMessage.open(cardId, loyaltyResp.data.result.CustomerAccount);

                // Correct the return type here
                return Promise.resolve({
                    canceled: false,
                    data: {} as LoyaltyCardPointsBalanceOperationResponse,
                });
            });
    }
}
