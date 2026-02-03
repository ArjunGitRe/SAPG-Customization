import * as Dialogs from "PosApi/Create/Dialogs";
import { ShowMessageDialogClientRequest, ShowMessageDialogClientResponse } from "PosApi/Consume/Dialogs";
//import { CashHandOverDialogResult } from "./CashHandOverDialogResult";
import { ClientEntities } from "PosApi/Entities";
import * as CustomRequest from "../../DataService/DataServiceRequests.g"
//import ko from "knockout";
import { ObjectExtensions } from "PosApi/TypeExtensions";
import { IExtensionContext } from "PosApi/Framework/ExtensionContext";
import CashDenominationHolder from "../../Data/CashDenominationHolder";
import { GetLoggedOnEmployeeClientRequest, GetLoggedOnEmployeeClientResponse } from "PosApi/Consume/Employees";


type CashHandOverDialogResolve = (value: any) => void;
type CashHandOverDialogReject = (reason: any) => void;
export default class CashHandOverDialog extends Dialogs.ExtensionTemplatedDialogBase {
    public outgoing;
    public incoming;
    public remarks;
    private resolve: CashHandOverDialogResolve;
  


    constructor() {
        super();

        CashDenominationHolder.cashierIncoming = "";
        CashDenominationHolder.cashierOutgoing = "";
        CashDenominationHolder.remarks = "";
    }
    public onReady(element: HTMLElement): void {
        let outgoingCashier: HTMLInputElement = element.querySelector("#outgoing") as HTMLInputElement;
        outgoingCashier.onchange = () => {
            CashDenominationHolder.cashierOutgoing = outgoingCashier.value;

        }
        let incomingCashier: HTMLInputElement = element.querySelector("#incoming") as HTMLInputElement;
        incomingCashier.onchange = () => {
            CashDenominationHolder.cashierIncoming = incomingCashier.value;

        }
        let remarks: HTMLTextAreaElement = element.querySelector("#remarks") as HTMLTextAreaElement;
        remarks.onchange = () => {
            CashDenominationHolder.remarks = remarks.value;

        }
        //ko.applyBindings(this, element);
    }

    public open(): Promise<any> {
        let promise: Promise<any> =
            new Promise((resolve: CashHandOverDialogResolve, reject: CashHandOverDialogReject) => {
                this.resolve = resolve;
                let option: Dialogs.ITemplatedDialogOptions = {
                    title: "Cash HandOver Information",

                    onCloseX: this.onCloseX.bind(this),
                    button1: {
                        id: "Button1",
                        label: "OK",
                        isPrimary: true,
                        onClick: this.button1ClickHandler.bind(this)
                    },
                    button2: {
                        id: "Button2",
                        label: "Cancel",
                        onClick: this.button2ClickHandler.bind(this)
                    }
                };


                this.openDialog(option);

            });

        return promise;
    }



    private onCloseX(): boolean {
        this.resolvePromise(false);
        return true;
    }

    private button1ClickHandler(): boolean {
        
        let staffReq: GetLoggedOnEmployeeClientRequest<GetLoggedOnEmployeeClientResponse> = new GetLoggedOnEmployeeClientRequest<GetLoggedOnEmployeeClientResponse>();
        this.context.runtime.executeAsync(staffReq)
            .then((staffRes: ClientEntities.ICancelableDataResult<GetLoggedOnEmployeeClientResponse>) => {
              
                if (CashDenominationHolder.cashierOutgoing !== staffRes.data.result.StaffId) {
                    CashHandOverDialog.showMessageBox(this.context, "Warning!!", "Outgoing cashier is not valid", "");
                    return false;
                } else {
                    // Continue with the logic that depends on the result of the first asynchronous operation
                    if (CashDenominationHolder.cashierOutgoing.length === 0) {
                        CashHandOverDialog.showMessageBox(this.context, "Warning!!", "Select Outgoing Cashier", "");
                        return false;
                    }

                    if (CashDenominationHolder.cashierIncoming.length === 0) {
                        CashHandOverDialog.showMessageBox(this.context, "Warning!!", "Select Incoming Cashier", "");
                        return false;
                    }

                    if (CashDenominationHolder.cashierOutgoing === CashDenominationHolder.cashierIncoming) {
                        CashHandOverDialog.showMessageBox(this.context, "Warning!!", "Incoming and outgoing cashier should not be the same", "");
                        return false;
                    }

                    let validateCashierRequest: CustomRequest.Cashier.ValidateCashierRequest<CustomRequest.Cashier.ValidateCashierResponse>
                        = new CustomRequest.Cashier.ValidateCashierRequest(CashDenominationHolder.cashierIncoming, CashDenominationHolder.cashierOutgoing);
                    return this.context.runtime.executeAsync(validateCashierRequest)
                        .then((response: ClientEntities.ICancelableDataResult<CustomRequest.Cashier.ValidateCashierResponse>) => {
                            if (response.data.result.Status === false) {
                                CashHandOverDialog.showMessageBox(this.context, "Error!!", response.data.result.Message, "");
                                this.resolvePromise(false);
                                return false;
                            } else {
                                this.resolvePromise(true);
                                return true;
                            }
                        });
                }
            });

      
        return true;
    }





    private button2ClickHandler(): boolean {
        this.closeDialog();
        this.resolvePromise(false);
        return false;
    }


    private resolvePromise(success: boolean): void {

        if (ObjectExtensions.isFunction(this.resolve)) {
            this.resolve({
                data: null,
                canceled: success

            });

            this.resolve = null;
        }


    }


    public static showMessageBox(context: IExtensionContext, title: string, message: string, subTitle: string) {
        let dialogOptions: ClientEntities.Dialogs.IMessageDialogOptions = {
            title: title,
            subTitle: subTitle,
            showCloseX: true,
            message: message
        };
        let messageReq: ShowMessageDialogClientRequest<ShowMessageDialogClientResponse> = new ShowMessageDialogClientRequest<ShowMessageDialogClientResponse>(dialogOptions, context.logger.getNewCorrelationId());
        context.runtime.executeAsync(messageReq);
    }
}