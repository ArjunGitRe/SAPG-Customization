import { ExtensionOperationRequestType, ExtensionOperationRequestHandlerBase } from "PosApi/Create/Operations";
import CashHandOverOperationResponse from "./CashHandOverOperationResponse";
import CashHandOverOperationRequest from "./CashHandOverOperationRequest";
import { ClientEntities } from "PosApi/Entities";
import CashHandOverDialog from "../../Dialogs/CashHandOver/CashHandOverDialog";




export default class CashHandOverOperationHandler<TResponse extends CashHandOverOperationResponse> extends ExtensionOperationRequestHandlerBase<TResponse> {
    public supportedRequestType(): ExtensionOperationRequestType<TResponse> {
        return CashHandOverOperationRequest;
    }


    public executeAsync(printRequest: CashHandOverOperationRequest<TResponse>): Promise<ClientEntities.ICancelableDataResult<TResponse>> {

        let dialog = new CashHandOverDialog();
        dialog.open().then((result: any) => {
           
            if (result.canceled)
            { this.context.navigator.navigate("PaymentMethodView") }
            else
                return;
        });




        return Promise.resolve({
            canceled: true,
            data: null
        });




    }


}