
import { IMessageDialogOptions, ShowMessageDialogClientRequest, ShowMessageDialogClientResponse } from "PosApi/Consume/Dialogs";
import { ClientEntities, ProxyEntities } from "PosApi/Entities";
import { IExtensionCommandContext } from "PosApi/Extend/Views/AppBarCommands";
import { IShowJournalToExtensionCommandMessageTypeMap, ShowJournalExtensionCommandBase, ShowJournalJournalSelectedData } from "PosApi/Extend/Views/ShowJournalView";
import { Entities, PlanetIntegration } from "../DataService/DataServiceRequests.g";
import TouristCustomerDetailsDialog from "../Dialogs/PlanetIntegration/InputPlanetIntegrationDetailsDialog";
import PlanetIntegrationDetailsDataDialog from "../Dialogs/PlanetIntegration/ViewPlanetIntegrationCustomerDetailsDialog";


export default class ShowJournalPlanetAppBar extends ShowJournalExtensionCommandBase {
    public _salesOrder: ProxyEntities.SalesOrder;
    constructor(context: IExtensionCommandContext<IShowJournalToExtensionCommandMessageTypeMap>) {
        super(context);
        this.id = "viewShowJournalTax";
        this.label = "Planet Data";
        this.canExecute = true;      
        this.extraClass = "iconLightningBolt";
        this.isVisible = true;
        this.journalSelectionHandler=(data: ShowJournalJournalSelectedData)=> {
            this._salesOrder = data.salesOrder;
            
        }
       
    }
    protected init(state: Commerce.Extensibility.IShowJournalExtensionCommandState): void {
        this.isVisible = true;
    }
    protected execute(): void {
        if (this._salesOrder.AmountPaid > 0) {
            let req: PlanetIntegration.GetPlanetIntegrationDetailsRequest<PlanetIntegration.GetPlanetIntegrationDetailsResponse>
                = new PlanetIntegration.GetPlanetIntegrationDetailsRequest<PlanetIntegration.GetPlanetIntegrationDetailsResponse>(this._salesOrder.Id)
            this.context.runtime.executeAsync(req)
                .then((resp: ClientEntities.ICancelableDataResult<PlanetIntegration.GetPlanetIntegrationDetailsResponse>) => {
                    if (resp.data.result != undefined && resp.data.result != null) {
                        let fromshowjournel: number = 1;
                        let detailsMessage: PlanetIntegrationDetailsDataDialog = new PlanetIntegrationDetailsDataDialog(resp.data.result);
                        detailsMessage.open(resp.data.result, resp.data.result.TransactionId, fromshowjournel);

                    }
                    else {

                        this.openPlantIntegrationDialog(null, this._salesOrder.Id);
                    }
                })
                .catch((exp: any) => {
                    let messageDialogOptions: IMessageDialogOptions;
                    messageDialogOptions = {
                        message: exp
                    }
                    let errorMessageRequest: ShowMessageDialogClientRequest<ShowMessageDialogClientResponse> = new ShowMessageDialogClientRequest(messageDialogOptions);
                    this.context.runtime.executeAsync(errorMessageRequest);


                });
        }
        else {
            let messageDialogOptions: IMessageDialogOptions;
            messageDialogOptions = {
                message: "Transaction Type is not correct"
            }
            let errorMessageRequest: ShowMessageDialogClientRequest<ShowMessageDialogClientResponse> = new ShowMessageDialogClientRequest(messageDialogOptions);
            this.context.runtime.executeAsync(errorMessageRequest);
        }
    }
    openPlantIntegrationDialog(planetIntegration: Entities.PlanetIntegration, transId: string) {
        let planetDetail: Entities.PlanetIntegration = null;
        let detailsDialog: TouristCustomerDetailsDialog = new TouristCustomerDetailsDialog();

        detailsDialog.open(planetIntegration, transId)
            .then((planetRes: Entities.PlanetIntegration) => {
                planetDetail = planetRes;
                let req: PlanetIntegration.SavePlanetIntegrationDetailsRequest<PlanetIntegration.SavePlanetIntegrationDetailsResponse> =
                    new PlanetIntegration.SavePlanetIntegrationDetailsRequest<PlanetIntegration.SavePlanetIntegrationDetailsResponse>(planetRes);
                return this.context.runtime.executeAsync(req);

            })
            .then((saveResponse: ClientEntities.ICancelableDataResult<PlanetIntegration.SavePlanetIntegrationDetailsResponse>) => {

                if (saveResponse.canceled || saveResponse.data.result.Message == "success") {
                    let sendData: PlanetIntegration.SendPlanetIntegrationRequest<PlanetIntegration.SendPlanetIntegrationResponse> =
                        new PlanetIntegration.SendPlanetIntegrationRequest<PlanetIntegration.SendPlanetIntegrationResponse>(this._salesOrder.Id)
                    this.context.runtime.executeAsync(sendData)
                        .then(() => {
                            let PlanetCustomerExtension: ProxyEntities.CommerceProperty = {
                                Key: "TSCPLANETCUSTOMER",
                                Value: <ProxyEntities.CommercePropertyValue>{ StringValue: "Planet" }
                            };
                    this._salesOrder.ExtensionProperties.push((PlanetCustomerExtension));
                       /*     cart.data.result.ExtensionProperties.push((PlanetCustomerExtension));*/


                            let messageDialogOptions: IMessageDialogOptions;
                            messageDialogOptions = {
                                message: "Saved Successfully"
                            }
                            let errorMessageRequest: ShowMessageDialogClientRequest<ShowMessageDialogClientResponse> = new ShowMessageDialogClientRequest(messageDialogOptions);
                            this.context.runtime.executeAsync(errorMessageRequest);
                
                       
                     
                   
                            })
                            .catch((error) => {
                             
                                console.error("Error in sending data :", error)
                                this.warningMessage("Error in sending data :" + error)
                            });
                   
                }
                else {
                    this.openPlantIntegrationDialog(planetDetail, transId);
                }
            })
            .catch((saveError: any) => {
                let messageDialogOptions: IMessageDialogOptions;
                messageDialogOptions = {
                    message: saveError
                }
                let errorMessageRequest: ShowMessageDialogClientRequest<ShowMessageDialogClientResponse> = new ShowMessageDialogClientRequest(messageDialogOptions);
                this.context.runtime.executeAsync(errorMessageRequest);

            });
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
            if (result.data.result.dialogResult === "OKResult") {
               
            }

        });
    }

}


