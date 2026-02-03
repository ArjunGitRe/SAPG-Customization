import { CustomViewControllerBase,  ICustomViewControllerContext } from "PosApi/Create/Views";
//import * as Views from "PosApi/Create/Views";
import * as Controls from "PosApi/Consume/Controls";
import { Entities, ProxyEntities } from "../../DataService/DataServiceEntities.g";
import ko from "knockout";
import { StoreOperations } from "../../DataService/DataServiceRequests.g";
import { ClientEntities } from "PosApi/Entities";
//import { ClientEntities } from "PosApi/Entities";

export default class ZatcaTransactionDetailsView extends CustomViewControllerBase {

    public ExtensionProperties: ProxyEntities.CommerceProperty[];
    paginatedNormalCustList: Controls.IPaginatedDataList<Entities.QrCodeModel>;
    searchInputElement: HTMLInputElement;

    constructor(context: ICustomViewControllerContext) {

        super(context);
    }


    onReady(element: HTMLElement): void {
        ko.applyBindings(this, element);
        this.createDataListForNormalCustomer(element);
        document.getElementById("doctorSearch").addEventListener("click", () => {
            this.searchButtonClicked();
        });

        
    }

    createDataListForNormalCustomer(element: HTMLElement) {



        let paginatedDataSource: Controls.IPaginatedDataSource<Entities.QrCodeModel> = {
            pageSize: 20,
            loadDataPage: this.loadMyEntities.bind(this)
        };
        let dataListOptions: Readonly<Controls.IPaginatedDataListOptions<Entities.QrCodeModel>> = {
            columns: [
                {
                    title: "TERMINAL",
                    ratio: 15,
                    collapseOrder: 7,
                    minWidth: 100,
                    computeValue: (value: Entities.QrCodeModel): string => {
                        return value.Terminal?.toString() ?? '';
                    }
                },
                {
                    title: "STORE",
                    ratio: 15,
                    collapseOrder: 6,
                    minWidth: 100,
                    computeValue: (value: Entities.QrCodeModel): string => {
                        return value.Store?.toString() ?? '';
                    }
                },
                {
                    title: "TRANSDATE",
                    ratio: 15,
                    collapseOrder: 5,
                    minWidth: 100,
                    computeValue: (value: Entities.QrCodeModel): string => {
                        //return value.TRANSDATE instanceof Date ? value.TRANSDATE.toDateString() : '';
                        if (value.TRANSDATE instanceof Date) {
                            const isoString = value.TRANSDATE.toISOString();
                            return isoString.split('T')[0];
                        }
                        return '';
                    }
                },

                {
                    title: "RECEIPT ID",
                    ratio: 15,
                    collapseOrder: 4,
                    minWidth: 100,
                    computeValue: (value: Entities.QrCodeModel): string => {
                        return value.RECEIPTID?.toString() ?? '';
                    }
                },
                {
                    title: "STATUS",
                    ratio: 15,
                    collapseOrder: 3,
                    minWidth: 100,
                    computeValue: (value: Entities.QrCodeModel): string => {
                        return value.STATUS?.toString() ?? '';
                    }
                },
                {
                    title: "TRANSACTION ID",
                    ratio: 13,
                    collapseOrder: 2,
                    minWidth: 100,
                    computeValue: (value: Entities.QrCodeModel): string => {
                        return value.TransactionId?.toString() ?? '';
                    }
                },
                {
                    title: "ERROR MESSAGE",
                    ratio: 12,
                    collapseOrder: 1,
                    minWidth: 100,
                    computeValue: (value: Entities.QrCodeModel): string => {
                        return value.ERRORMESSAGE?.toString() ?? '';
                    }
                }
            ],



            data: paginatedDataSource,
            interactionMode: Controls.DataListInteractionMode.SingleSelect
        };
        this.searchInputElement = element.querySelector("#searchBox") as HTMLInputElement;
        let normalCustDataListRootElem: HTMLDivElement = element.querySelector("#normalCustomersDataList") as HTMLDivElement;
        this.paginatedNormalCustList = this.context.controlFactory.create("", "PaginatedDataList", dataListOptions, normalCustDataListRootElem);
        this.paginatedNormalCustList.addEventListener("SelectionChanged", (eventData: { items: Entities.QrCodeModel[] }) => {
           
        });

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

    private loadMyEntities(size: number, skip: number):  Promise<Entities.QrCodeModel[]> {

        let searchText: string = this.searchInputElement.value;
   
        let displayDetails: StoreOperations.GetZatcaDetailsRequest<StoreOperations.GetZatcaDetailsResponse> =
            new StoreOperations.GetZatcaDetailsRequest<StoreOperations.GetZatcaDetailsResponse>(searchText, size, skip);
        return this.context.runtime.executeAsync(displayDetails)
            .then((detailsResp: ClientEntities.ICancelableDataResult<StoreOperations.GetZatcaDetailsResponse>) => {

                let displayResult: Entities.QrCodeModel[] = detailsResp.data.result;

                return displayResult;
            });
    }

    dispose(): void {
       
    }


}