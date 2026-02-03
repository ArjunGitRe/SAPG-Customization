import * as Triggers from "PosApi/Extend/Triggers/PaymentTriggers";
import { ClientEntities } from "PosApi/Entities";
import { GetCurrentCartClientRequest, GetCurrentCartClientResponse } from "PosApi/Consume/Cart";
import { IMessageDialogOptions, ShowMessageDialogClientRequest, ShowMessageDialogClientResponse } from "PosApi/Consume/Dialogs";
export default class PrePaymentTrigger extends Triggers.PrePaymentTrigger {

    public execute(options: Triggers.IPrePaymentTriggerOptions): Promise<ClientEntities.ICancelable>{

        
        let getCartRequest: GetCurrentCartClientRequest<GetCurrentCartClientResponse> = new GetCurrentCartClientRequest<GetCurrentCartClientResponse>();
       return this.context.runtime.executeAsync(getCartRequest)
            .then((cartResp: ClientEntities.ICancelableDataResult<GetCurrentCartClientResponse>): Promise<ClientEntities.ICancelable> => {

                if (cartResp.data.result.CustomerId == null || cartResp.data.result.CustomerId == undefined || cartResp.data.result.CustomerId == '')
                {
                    let messageDialogOptions: IMessageDialogOptions;
                    messageDialogOptions = {
                        message:"Customer is mandatory to continue with the transaction"
                    }
                    let errorMessageRequest: ShowMessageDialogClientRequest<ShowMessageDialogClientResponse> = new ShowMessageDialogClientRequest(messageDialogOptions);
                    this.context.runtime.executeAsync(errorMessageRequest);
                   // alert("Customer is mandatory to continue with the transaction");
                     return Promise.resolve({ canceled: true });  
                }
                else
                {
                    return Promise.resolve({ canceled: false });
                }
                
            });      
            
        //return Promise.resolve({ canceled: true });
    }

}

