import { GetDeviceConfigurationClientRequest, GetDeviceConfigurationClientResponse } from "PosApi/Consume/Device";
import { IMessageDialogOptions, ShowMessageDialogClientRequest, ShowMessageDialogClientResponse } from "PosApi/Consume/Dialogs";
import { ClientEntities, ProxyEntities } from "PosApi/Entities";
import { IExtensionCommandContext } from "PosApi/Extend/Views/AppBarCommands";
import {  IShowJournalToExtensionCommandMessageTypeMap, ShowJournalExtensionCommandBase, ShowJournalJournalSelectedData } from "PosApi/Extend/Views/ShowJournalView";
import { StoreOperations } from "../DataService/DataServiceRequests.g";


export default class ShowJournalZatcaReSendAppBar extends ShowJournalExtensionCommandBase {
   
    public _salesOrder: ProxyEntities.SalesOrder;
    public _transId: string;
    constructor(context: IExtensionCommandContext<IShowJournalToExtensionCommandMessageTypeMap>) {
        super(context);
        this.id = "viewShowJournalTax";
        this.label = "Zatca ReSend";
        this.canExecute = true;
        this.extraClass = "iconPageList";
        this.isVisible = true;
        this.journalSelectionHandler = (data: ShowJournalJournalSelectedData) => {
            this._salesOrder = data.salesOrder;

        }

    }

    protected init(state: Commerce.Extensibility.IShowJournalExtensionCommandState): void {

        let correlationId: string = this.context.logger.getNewCorrelationId();
        let deviceReq: GetDeviceConfigurationClientRequest<GetDeviceConfigurationClientResponse> =
            new GetDeviceConfigurationClientRequest<GetDeviceConfigurationClientResponse>(correlationId);

        this.context.runtime.executeAsync(deviceReq)
            .then((response: ClientEntities.ICancelableDataResult<GetDeviceConfigurationClientResponse>) => {

                let qrInvoice: ProxyEntities.CommerceProperty[] = response.data.result.ExtensionProperties.filter((ext: ProxyEntities.CommerceProperty) => {
                    return ext.Key === "TSC_ZATCA_ENABLED";
                });
                if (qrInvoice[0].Value.StringValue == "1") {
                    this.isVisible = true;
                }
                else {
                    this.isVisible = false;
                }

            });
    }

    protected execute(): void {
        this._transId = this._salesOrder.Id;
        if (this._transId) {

            let qrCheckRequest: StoreOperations.GetZatcaQrTextRequest<StoreOperations.GetZatcaQrTextResponse> =
                new StoreOperations.GetZatcaQrTextRequest<StoreOperations.GetZatcaQrTextResponse>(this._salesOrder.Id);

            this.context.runtime.executeAsync(qrCheckRequest)
                .then((qrResponse: ClientEntities.ICancelableDataResult<StoreOperations.GetZatcaQrTextResponse>) => {
                    if (qrResponse.data && qrResponse.data.result) {
                        // QR code exists, show message and don't proceed
                        this.warningMessage("Invoice already created");
                    }
                    else {

                        let sendData: StoreOperations.SendZatcaDetailsRequest<StoreOperations.SendZatcaDetailsResponse> =
                            new StoreOperations.SendZatcaDetailsRequest<StoreOperations.SendZatcaDetailsResponse>(this._salesOrder.Id)
                        this.context.runtime.executeAsync(sendData)
                            .then((response: ClientEntities.ICancelableDataResult<StoreOperations.SendZatcaDetailsResponse>) => {
                                if (response.data.result) {
                                    this.warningMessage("Data sent successfully!");
                                }
                                else if (response.canceled) {
                                    this.warningMessage("Request Canceled.");
                                }
                                else {
                                    this.warningMessage("Failed to send Data.");
                                }

                            })
                            .catch((error) => {

                                console.error("Error in sending data :", error)
                                this.warningMessage("Error in sending data :" + error)
                            });
                    }
                })
        }
        else {
            this.warningMessage("Warning");
        }

    }
    warningMessage(message: string) {

        let messageDialogOptions: IMessageDialogOptions = {
            title: "Message",
            message: message, 
            showCloseX: true,
            button1: {
                id: "button1OK",
                label: "OK",
                result: "OKResult"
            },
            button2: {
                id: "Button2Cancel",
                label: "Cancel",
                result: "CancelResult"
            }
        };
        let errorMessageRequest: ShowMessageDialogClientRequest<ShowMessageDialogClientResponse> = new ShowMessageDialogClientRequest(messageDialogOptions);
        this.context.runtime.executeAsync(errorMessageRequest).then((result: ClientEntities.ICancelableDataResult<ShowMessageDialogClientResponse>) => {
            

        });
    }
}