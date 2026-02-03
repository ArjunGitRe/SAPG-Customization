import ko from "knockout";
import * as Views from "PosApi/Create/Views";
import { CustomViewControllerBase, CustomViewControllerExecuteCommandArgs, ICustomViewControllerConfiguration, ICustomViewControllerContext } from "PosApi/Create/Views";
import * as Controls from "PosApi/Consume/Controls";
import { Entities } from "../DataService/DataServiceEntities.g";
import { PlanetIntegration } from "../DataService/DataServiceRequests.g";
import { ClientEntities, ProxyEntities } from "PosApi/Entities";
import { IMessageDialogOptions, ShowMessageDialogClientRequest, ShowMessageDialogClientResponse } from "PosApi/Consume/Dialogs";
export default class PlanetCustomersDetailsView extends CustomViewControllerBase {

    public RECID: ko.Observable<number>;
    public firstName: ko.Observable<string>;
    public nationality: ko.Observable<string>;
    public shoppersIdentityDocument: ko.Observable<string>;
    public shoppersIdentityNumber: ko.Observable<string>;
    public TaxRefundCode: ko.Observable<string>;
    public ExtensionProperties: ProxyEntities.CommerceProperty[];
    paginatedNormalCustList: Controls.IPaginatedDataList<Entities.PlanetIntegration>;
    searchInputElement: HTMLInputElement;
    private selectedTransactionId: string;

    constructor(context: ICustomViewControllerContext) {
        let config: ICustomViewControllerConfiguration =
        {
            title: "Planet Customer Details",
            commandBar:
            {
                commands:
                    [
                        {
                            name: "Send Details",
                            label: "Send",
                            icon: Views.Icons.Save,
                            isVisible: false,
                            canExecute: false,
                            execute: (args: CustomViewControllerExecuteCommandArgs): void => {
                                this.sendOption();
                            }
                        },
                        {
                            name: "Cancel Data",
                            label: "Cancel",
                            icon: Views.Icons.Cancel,
                            isVisible: false,
                            canExecute: false,
                            execute: (args: CustomViewControllerExecuteCommandArgs): void => {
                                this.warningMessage(" Are you sure do you want to cancel.? ")
                                //this.cancelOperation();
                            }
                        }
                    ]
            }
        };
        
        super(context, config);
        
    }
    onReady(element: HTMLDivElement): void {

        ko.applyBindings(this, element);
        this.createDataListForNormalCustomer(element);
        document.getElementById("doctorSearch").addEventListener("click", () => {
            this.searchButtonClicked();
        });

        
    }

    createDataListForNormalCustomer(element: HTMLElement) {



        let paginatedDataSource: Controls.IPaginatedDataSource<Entities.PlanetIntegration> = {
            pageSize: 20,
            loadDataPage: this.loadMyEntities.bind(this)
        };
        let dataListOptions: Readonly<Controls.IPaginatedDataListOptions<Entities.PlanetIntegration>> = {
            columns: [
                {
                    title: "FIRSTNAME",
                    ratio: 15,
                    collapseOrder: 7,
                    minWidth: 100,
                    computeValue: (value: Entities.PlanetIntegration): string => {
                        return value.FirstName.toString();
                    }
                },
                {
                    title: "PHONENUMBER",
                    ratio: 15,
                    collapseOrder: 6,
                    minWidth: 100,
                    computeValue: (value: Entities.PlanetIntegration): string => {
                        return value.PhoneNumber.toString();
                    }
                },
                {
                    title: "NATIONALITY",
                    ratio: 15,
                    collapseOrder: 5,
                    minWidth: 100,
                    computeValue: (value: Entities.PlanetIntegration): string => {
                        return value.Nationality;
                    }
                },

                {
                    title: "SHOPPER DOCUMENT",
                    ratio: 15,
                    collapseOrder: 4,
                    minWidth: 100,
                    computeValue: (value: Entities.PlanetIntegration): string => {
                        return value.ShopperIdentityDocumentType.toString();
                    }
                },
                {
                    title: "DOCUMENT NUMBER",
                    ratio: 15,
                    collapseOrder: 3,
                    minWidth: 100,
                    computeValue: (value: Entities.PlanetIntegration): string => {
                        return value.ShopperIdentityDocumentNumber.toString();
                    }
                },
                {
                    title: "TAX REFUNDCODE",
                    ratio: 13,
                    collapseOrder: 2,
                    minWidth: 100,
                    computeValue: (value: Entities.PlanetIntegration): string => {
                        return value.TaxRefundCode.toString();
                    }
                },
                {
                    title: "STATUS",
                    ratio: 12,
                    collapseOrder: 1,
                    minWidth: 100,
                    computeValue: (value: Entities.PlanetIntegration): string => {
                        return value.Status.toString();
                    }
                }
            ],



            data: paginatedDataSource,
            interactionMode: Controls.DataListInteractionMode.SingleSelect
        };
        this.searchInputElement = element.querySelector("#searchBox") as HTMLInputElement;
        let normalCustDataListRootElem: HTMLDivElement = element.querySelector("#normalCustomersDataList") as HTMLDivElement;
        this.paginatedNormalCustList = this.context.controlFactory.create("", "PaginatedDataList", dataListOptions, normalCustDataListRootElem);
        this.paginatedNormalCustList.addEventListener("SelectionChanged", (eventData: { items: Entities.PlanetIntegration[] }) => {
            this.normalCustomerSelectionChanged(eventData.items);
        });
       
    }
    normalCustomerSelectionChanged(items: Entities.PlanetIntegration[])
    {

        if (items.length == 1)
        {
            const selectedCustomer = items[0];
            if (selectedCustomer.TaxRefundCode != ""&& selectedCustomer.Status=="ACTIVE")
            {
                this.state.commandBar.commands[1].isVisible = true;
                this.state.commandBar.commands[1].canExecute = true;

                this.state.commandBar.commands[0].isVisible = false;
                this.state.commandBar.commands[0].canExecute = false;

                this.selectedTransactionId = selectedCustomer.TransactionId;
                
            }
            else if (selectedCustomer.TaxRefundCode != "" && selectedCustomer.Status == "CANCELLED")
            {
                this.state.commandBar.commands[0].isVisible = false;
                this.state.commandBar.commands[0].canExecute = false;

                this.state.commandBar.commands[1].isVisible = false;
                this.state.commandBar.commands[1].canExecute = false;

                this.selectedTransactionId = selectedCustomer.TransactionId;
            }
            else
            {
                this.state.commandBar.commands[0].isVisible = true;
                this.state.commandBar.commands[0].canExecute = true;

                this.state.commandBar.commands[1].isVisible = false;
                this.state.commandBar.commands[1].canExecute = false;

                this.selectedTransactionId = selectedCustomer.TransactionId;
   
            }
        }
        else
        {
            this.selectedTransactionId = null;
        }
        throw new Error("Method not implemented.");

        
    }


    addEventHandlerOnInput(element: HTMLElement) {
        this.searchInputElement = element.querySelector("#doctorSearchInput") as HTMLInputElement;
        this.searchInputElement.addEventListener("keypress", (event) => {
            if (event.key == "Enter") {
                this.searchButtonClicked();
            }
        });
    }

    searchButtonClicked() {
        this.paginatedNormalCustList.reloadData();
    }


    private loadMyEntities(size: number, skip: number): Promise<Entities.PlanetIntegration[]> {

        let searchText: string = this.searchInputElement.value;
            let displayDetails: PlanetIntegration.GetPlanetIntegrationDataListRequest<PlanetIntegration.GetPlanetIntegrationDataListResponse> =
                new PlanetIntegration.GetPlanetIntegrationDataListRequest<PlanetIntegration.GetPlanetIntegrationDataListResponse>(searchText, size, skip);
        return this.context.runtime.executeAsync(displayDetails)
            .then((detailsResp: ClientEntities.ICancelableDataResult<PlanetIntegration.GetPlanetIntegrationDataListResponse>) => {

                let displayResult: Entities.PlanetIntegration[] = detailsResp.data.result;

                return displayResult;
            });
    }

    cancelOperation()
    {

        if (this.selectedTransactionId)
        {
            
            this.state.isProcessing = true;
            let cancelData: PlanetIntegration.CancelPlanetIntegrationRequest<PlanetIntegration.CancelPlanetIntegrationResponse> =
                new PlanetIntegration.CancelPlanetIntegrationRequest<PlanetIntegration.CancelPlanetIntegrationResponse>(this.selectedTransactionId)
            this.context.runtime.executeAsync(cancelData)
                .then(() => {
                
                    this.state.isProcessing = false;
                })
                .catch((error) => {
                    this.state.isProcessing = false;
                    console.error("Error in canceling data :", error)
                    this.warningMessage("Error in canceling data :" + error)
                });
            
        }
    }

    sendOption()
    {
        if (this.selectedTransactionId)
        {
            this.state.isProcessing = true;
            let sendData: PlanetIntegration.SendPlanetIntegrationRequest<PlanetIntegration.SendPlanetIntegrationResponse> =
                new PlanetIntegration.SendPlanetIntegrationRequest<PlanetIntegration.SendPlanetIntegrationResponse>(this.selectedTransactionId)
            this.context.runtime.executeAsync(sendData)
                .then(() => {
                 
                    this.state.isProcessing = false;
                    
                })
                .catch((error) => {
                    this.state.isProcessing = false;
                    console.error("Error in sending data :", error)
                    this.warningMessage("Error in sending data :" + error)
                });
        }
        else
        {
            this.warningMessage("Warning");
        }
    }

    warningMessage(message:string) {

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
                this.cancelOperation();
            }
            
        });
    }

    dispose(): void {


    }
}

