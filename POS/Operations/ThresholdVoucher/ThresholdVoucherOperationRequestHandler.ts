import { ExtensionOperationRequestType, ExtensionOperationRequestHandlerBase } from "PosApi/Create/Operations"
import ThresholdVoucherOperationRequest from "./ThresholdVoucherOperationRequest"
import ThresholdVoucherOperationResponse from "./ThresholdVoucherOperationResponse"
import { ClientEntities } from "PosApi/Entities"
import {
    ShowAlphanumericInputDialogClientRequest, ShowAlphanumericInputDialogClientResponse,
    IAlphanumericInputDialogOptions,
    ShowMessageDialogClientRequest, ShowMessageDialogClientResponse,
    IMessageDialogOptions
} from "PosApi/Consume/Dialogs"
import { StoreOperations } from "../../DataService/DataServiceRequests.g"
import { GetCurrentCartClientRequest, GetCurrentCartClientResponse, RefreshCartClientRequest, RefreshCartClientResponse } from "PosApi/Consume/Cart"


export default class ThresholdVoucherOperationRequestHandler<TResponse extends ThresholdVoucherOperationResponse>
    extends ExtensionOperationRequestHandlerBase<TResponse>
{
    readonly _dialogTitle = "Redeem Voucher Coupon";

    public supportedRequestType(): ExtensionOperationRequestType<TResponse> {
        return ThresholdVoucherOperationRequest;
    }

    public executeAsync(request: ThresholdVoucherOperationRequest<TResponse>): Promise<ClientEntities.ICancelableDataResult<TResponse>> {

        let getCartRequest: GetCurrentCartClientRequest<GetCurrentCartClientResponse> =
            new GetCurrentCartClientRequest<GetCurrentCartClientResponse>();
        this.context.runtime.executeAsync(getCartRequest)
            .then((catRes: ClientEntities.ICancelableDataResult<GetCurrentCartClientResponse>) => {
                if (catRes.data.result.CartLines == null || catRes.data.result.CartLines == undefined || catRes.data.result.CartLines.length == 0) {
                    //If there is no lines in the cart,show error message
                    let options: IMessageDialogOptions = {
                        title: this._dialogTitle,
                        message: "Before applying discount voucher please add some products in the carr"
                    };
                    let showErrorMsgReq: ShowMessageDialogClientRequest<ShowMessageDialogClientResponse> =
                        new ShowMessageDialogClientRequest<ShowMessageDialogClientResponse>(options);
                    this.context.runtime.executeAsync(showErrorMsgReq)
                        .then(() => {
                            // Return early, no further action needed
                            return { data: null, canceled: true };
                        });
                } else {
                    // If there are products in the cart, proceed with the coupon input
                    let options: IAlphanumericInputDialogOptions = {
                        title: this._dialogTitle,
                        subTitle: "",
                        defaultValue: "",
                        numPadLabel: "Enter coupon code"
                    };

                    let voucherCode: string = "";
                    let voucherCouponDialog: ShowAlphanumericInputDialogClientRequest<ShowAlphanumericInputDialogClientResponse> =
                        new ShowAlphanumericInputDialogClientRequest<ShowAlphanumericInputDialogClientResponse>(options);
                    this.context.runtime.executeAsync(voucherCouponDialog)
                        .then((response: ClientEntities.ICancelableDataResult<ShowAlphanumericInputDialogClientResponse>) => {
                            voucherCode = response.data.result.value;
                            let getCartReq: GetCurrentCartClientRequest<GetCurrentCartClientResponse> =
                                new GetCurrentCartClientRequest<GetCurrentCartClientResponse>();
                            return this.context.runtime.executeAsync(getCartReq);
                        })
                        .then((cartResp: ClientEntities.ICancelableDataResult<GetCurrentCartClientResponse>) => {
                            let cartId: string = cartResp.data.result.Id;
                            let redeemRequest: StoreOperations.RedeemThresholdVoucherRequest<StoreOperations.RedeemThresholdVoucherResponse> =
                                new StoreOperations.RedeemThresholdVoucherRequest<StoreOperations.RedeemThresholdVoucherResponse>(voucherCode, cartId);
                            return this.context.runtime.executeAsync(redeemRequest);
                        })
                        .then((redeemResp: ClientEntities.ICancelableDataResult<StoreOperations.RedeemThresholdVoucherResponse>) => {
                            let options: IMessageDialogOptions = {
                                title: this._dialogTitle,
                                message: redeemResp.data.result.Message
                            };
                            let showMsgReq: ShowMessageDialogClientRequest<ShowMessageDialogClientResponse> =
                                new ShowMessageDialogClientRequest<ShowMessageDialogClientResponse>(options);
                            this.context.runtime.executeAsync(showMsgReq);
                        })
                        .then(() => {
                            let refresh: RefreshCartClientRequest<RefreshCartClientResponse> =
                                new RefreshCartClientRequest<RefreshCartClientResponse>()
                            this.context.runtime.executeAsync(refresh)

                        });
                }
                
            });
        return Promise.resolve({
            data: null, canceled: false
        });
    }
}