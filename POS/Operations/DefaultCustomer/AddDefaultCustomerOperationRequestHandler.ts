import { ExtensionOperationRequestType, ExtensionOperationRequestHandlerBase } from "PosApi/Create/Operations";
import AddDefaultCustomerOperationResponse from "../DefaultCustomer/AddDefaultCustomerOperationResponse";
import AddDefaultCustomerOperationRequest from "../DefaultCustomer/AddDefaultCustomerOperationRequest";
import { ClientEntities } from "PosApi/Entities";
import { GetDeviceConfigurationClientRequest, GetDeviceConfigurationClientResponse } from "PosApi/Consume/Device";
import { SetCustomerOnCartOperationRequest, SetCustomerOnCartOperationResponse } from "PosApi/Consume/Cart"
import { IMessageDialogOptions, ShowMessageDialogClientRequest, ShowMessageDialogClientResponse } from "PosApi/Consume/Dialogs";
import { GetCurrentCartClientRequest, GetCurrentCartClientResponse } from "PosApi/Consume/Cart";
import { StoreOperations } from "../../DataService/DataServiceRequests.g";



export default class AddDefaultCustomerOperationRequestHandler<TResponse extends AddDefaultCustomerOperationResponse> extends ExtensionOperationRequestHandlerBase<TResponse> {
   
    public supportedRequestType(): ExtensionOperationRequestType<TResponse> {
        return AddDefaultCustomerOperationRequest;
    }

   
    public async executeAsync(printRequest: AddDefaultCustomerOperationRequest<TResponse>): Promise<ClientEntities.ICancelableDataResult<TResponse>> {

        let getCartRequest: GetCurrentCartClientRequest<GetCurrentCartClientResponse> = new GetCurrentCartClientRequest<GetCurrentCartClientResponse>();
        this.context.runtime.executeAsync(getCartRequest)
            .then((cartResp: ClientEntities.ICancelableDataResult<GetCurrentCartClientResponse>): Promise<ClientEntities.ICancelable> => {
                
                if (cartResp.data.result.CustomerId == null || cartResp.data.result.CustomerId == undefined || cartResp.data.result.CustomerId == '') {
                    // Customer is not added to the cart, proceed with the rest of the logic
                    this.context.runtime.executeAsync(new GetDeviceConfigurationClientRequest())
                        .then((response: ClientEntities.ICancelableDataResult<GetDeviceConfigurationClientResponse>) => {
                            let getCustRequest: StoreOperations.GetStoreDefaultCustomerAccountRequest<StoreOperations.GetStoreDefaultCustomerAccountResponse> =
                                new StoreOperations.GetStoreDefaultCustomerAccountRequest<StoreOperations.GetStoreDefaultCustomerAccountResponse>(response.data.result.StoreNumber);
                            return this.context.runtime.executeAsync(getCustRequest);

                        })
                        .then((defaultCustResp: ClientEntities.ICancelableDataResult<StoreOperations.GetStoreDefaultCustomerAccountResponse>) => {
                           

                            let setDefaultCust: SetCustomerOnCartOperationRequest<SetCustomerOnCartOperationResponse> = new
                                SetCustomerOnCartOperationRequest<SetCustomerOnCartOperationResponse>("", defaultCustResp.data.result);
                            return this.context.runtime.executeAsync(setDefaultCust);
                        })
                        .then((setCust: ClientEntities.ICancelableDataResult<SetCustomerOnCartOperationResponse>) => {
                            let messageDialogOptions: IMessageDialogOptions;
                            messageDialogOptions = {
                                message: "Default customer is set on this transaction"
                            }
                            let errorMessageRequest: ShowMessageDialogClientRequest<ShowMessageDialogClientResponse> = new ShowMessageDialogClientRequest(messageDialogOptions);
                            this.context.runtime.executeAsync(errorMessageRequest);
                        })
                        .catch((reason: any) => {
                            let messageDialogOptions: IMessageDialogOptions;
                            messageDialogOptions = {
                                message: reason
                            }
                            let errorMessageRequest: ShowMessageDialogClientRequest<ShowMessageDialogClientResponse> = new ShowMessageDialogClientRequest(messageDialogOptions);
                            this.context.runtime.executeAsync(errorMessageRequest);
                        });
                    return Promise.resolve({ canceled: true });
                }
                else {
                    // Customer is already added to the cart, return without executing the default customer logic
                    return Promise.resolve({ canceled: false });
                }
            })
            .catch((reason: any) => {
                let messageDialogOptions: IMessageDialogOptions;
                messageDialogOptions = {
                    message: reason
                }
                let errorMessageRequest: ShowMessageDialogClientRequest<ShowMessageDialogClientResponse> = new ShowMessageDialogClientRequest(messageDialogOptions);
                this.context.runtime.executeAsync(errorMessageRequest);
            });
        return Promise.resolve({ canceled: false, data: <TResponse>new AddDefaultCustomerOperationResponse });
    }

}

/*

import { ExtensionOperationRequestType, ExtensionOperationRequestHandlerBase } from "PosApi/Create/Operations";
import AddDefaultCustomerOperationResponse from "../DefaultCustomer/AddDefaultCustomerOperationResponse";
import AddDefaultCustomerOperationRequest from "../DefaultCustomer/AddDefaultCustomerOperationRequest";
import { ClientEntities } from "PosApi/Entities";
import DisplayLoyaltyPointsDialog from "../../Dialogs/LoyaltyPoints/DisplayLoyaltyPointsDialog"



export default class AddDefaultCustomerOperationRequestHandler<TResponse extends AddDefaultCustomerOperationResponse> extends ExtensionOperationRequestHandlerBase<TResponse> {

    public supportedRequestType(): ExtensionOperationRequestType<TResponse> {
        return AddDefaultCustomerOperationRequest;
    }


    public async executeAsync(printRequest: AddDefaultCustomerOperationRequest<TResponse>): Promise<ClientEntities.ICancelableDataResult<TResponse>> {

        let detailsMessage: DisplayLoyaltyPointsDialog = new DisplayLoyaltyPointsDialog();
        detailsMessage.open();

        return Promise.resolve({ canceled: false, data: <TResponse>new AddDefaultCustomerOperationResponse });
    }

}
*/
