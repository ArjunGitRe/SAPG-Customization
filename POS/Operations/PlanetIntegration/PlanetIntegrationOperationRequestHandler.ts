import { ExtensionOperationRequestType, ExtensionOperationRequestHandlerBase } from "PosApi/Create/Operations";
import PlanetIntegrationOperationResponse from "./PlanetIntegrationOperationResponse";
import PlanetIntegrationOperationRequest from "./PlanetIntegrationOperationRequest";
import TouristCustomerDetailsDialog  from "../../Dialogs/PlanetIntegration/InputPlanetIntegrationDetailsDialog"
import { ClientEntities, ProxyEntities } from "PosApi/Entities";


import { GetCurrentCartClientRequest, GetCurrentCartClientResponse } from "PosApi/Consume/Cart";
import { IMessageDialogOptions, ShowMessageDialogClientRequest, ShowMessageDialogClientResponse } from "PosApi/Consume/Dialogs";
import { Entities } from "../../DataService/DataServiceEntities.g";
import { PlanetIntegration } from "../../DataService/DataServiceRequests.g";
import PlanetIntegrationDetailsDataDialog from "../../Dialogs/PlanetIntegration/ViewPlanetIntegrationCustomerDetailsDialog";



export default class PlanetOperationRequestHandler<TResponse extends PlanetIntegrationOperationResponse> extends ExtensionOperationRequestHandlerBase<TResponse> {

    
    public supportedRequestType(): ExtensionOperationRequestType<TResponse> {
        return PlanetIntegrationOperationRequest;
    }

    public async executeAsync(printRequest: PlanetIntegrationOperationRequest<TResponse>) {

        let getCartRequest: GetCurrentCartClientRequest<GetCurrentCartClientResponse> =
            new GetCurrentCartClientRequest<GetCurrentCartClientResponse>();
        this.context.runtime.executeAsync(getCartRequest)
            .then((catRes: ClientEntities.ICancelableDataResult<GetCurrentCartClientResponse>) => {
                if (catRes.data.result.Id == null || catRes.data.result.Id == undefined || catRes.data.result.Id == "") { 
                    // if there are no lines in the cart, the show error message

                    let messageDialogOptions: IMessageDialogOptions;
                    messageDialogOptions = {
                        message: "Please begin a transaction before adding details "
                    }
                    let errorMessageRequest: ShowMessageDialogClientRequest<ShowMessageDialogClientResponse> = new ShowMessageDialogClientRequest(messageDialogOptions);
                    this.context.runtime.executeAsync(errorMessageRequest);

                }
                else if (catRes.data.result.CartLines == null || catRes.data.result.CartLines == undefined || catRes.data.result.CartLines.length == 0)
                {
                    let messageDialogOptions: IMessageDialogOptions;
                    messageDialogOptions = {
                        message: "Please add some products before adding details"
                    }
                    let errorMessageRequest: ShowMessageDialogClientRequest<ShowMessageDialogClientResponse> = new ShowMessageDialogClientRequest(messageDialogOptions);
                    this.context.runtime.executeAsync(errorMessageRequest);

                }
                else
                {
                   
                    let req: PlanetIntegration.GetPlanetIntegrationDetailsRequest<PlanetIntegration.GetPlanetIntegrationDetailsResponse>
                        = new PlanetIntegration.GetPlanetIntegrationDetailsRequest<PlanetIntegration.GetPlanetIntegrationDetailsResponse>(catRes.data.result.Id)
                    this.context.runtime.executeAsync(req)
                        .then((resp: ClientEntities.ICancelableDataResult<PlanetIntegration.GetPlanetIntegrationDetailsResponse>) => {

                            if (resp.data.result != undefined && resp.data.result != null) {

                                let detailsMessage: PlanetIntegrationDetailsDataDialog = new PlanetIntegrationDetailsDataDialog(resp.data.result);
                                detailsMessage.open(resp.data.result, resp.data.result.TransactionId);

                            }
                            else {

                                this.openPlantIntegrationDialog(null, catRes.data.result.Id);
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
               
            });

        return Promise.resolve({ canceled: false, data: <TResponse>new PlanetIntegrationOperationResponse });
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
                    let cartReq: GetCurrentCartClientRequest<GetCurrentCartClientResponse> = new
                        GetCurrentCartClientRequest<GetCurrentCartClientResponse>()
                    this.context.runtime.executeAsync(cartReq)
                        .then((cart: ClientEntities.ICancelableDataResult<GetCurrentCartClientResponse>) => {
                            let PlanetCustomerExtension: ProxyEntities.CommerceProperty = {
                                Key: "TSCPLANETCUSTOMER",
                                Value: <ProxyEntities.CommercePropertyValue>{ StringValue: "Planet" }
                            };
                            
                            cart.data.result.ExtensionProperties.push((PlanetCustomerExtension));
                            
                    
                    let messageDialogOptions: IMessageDialogOptions;
                    messageDialogOptions = {
                        message: "Saved Successfully"
                    }
                    let errorMessageRequest: ShowMessageDialogClientRequest<ShowMessageDialogClientResponse> = new ShowMessageDialogClientRequest(messageDialogOptions);
                    this.context.runtime.executeAsync(errorMessageRequest);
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
}