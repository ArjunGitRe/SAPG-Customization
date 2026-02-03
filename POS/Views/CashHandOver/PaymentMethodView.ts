import * as Views from "PosApi/Create/Views"
import * as Controls from "PosApi/Consume/Controls";
import { ObjectExtensions } from "PosApi/TypeExtensions";
import { ProxyEntities, ClientEntities } from "PosApi/Entities";
import * as CustomRequest from "../../DataService/DataServiceRequests.g"
import * as CustomEntities from "../../DataService/DataServiceEntities.g"
import CashDenominationHolder from "../../Data/CashDenominationHolder";
import * as Peripherals from "PosApi/Consume/Peripherals";
import { INumericInputDialogOptions, ShowMessageDialogClientRequest, ShowMessageDialogClientResponse, ShowNumericInputDialogClientRequest, ShowNumericInputDialogClientResponse } from "PosApi/Consume/Dialogs";
import { IExtensionContext } from "PosApi/Framework/ExtensionContext";


export interface PaymentMethodData {
    paymentmethodid: string,
    paymentmethodname: string,
    count: string,
    total: number,


}
export interface CashDenominatonData {
    denoValue: string;
    denoQty: string;
    denoTotal: string;


}

export default class PaymentMethodView extends Views.CustomViewControllerBase {
    public loadedData: PaymentMethodData[] = [];
    public paginatedDataList: Controls.IPaginatedDataList<PaymentMethodData>;
    public selectedpaymentmethod: PaymentMethodData;
    private static readonly DATA_LIST_QUERY_SELECTOR: string = "#PaymentMethodView_DataList";
    public total: number;
    public totalAmountSum:number = 0;
    public paymentData: CashDenominationHolder;
    public handOverHeader: CustomEntities.Entities.CashHandOverHeader;

    constructor(context: Views.ICustomViewControllerContext) {
       
        //let config: Views.ICustomViewControllerConfiguration = {
        //    title: "Payment Method",
        //    commandBar: {
        //        commands: [
        //            {
        //                name: "savePayment_appBarCommand",
        //                label: "Save",
        //                icon: Views.Icons.Save,
        //                isVisible: true,
        //                canExecute: true,
        //                execute: (args: Views.CustomViewControllerExecuteCommandArgs): void => {
        //                    this.appBarCommandExecute();
        //                }
        //            }
        //        ]
        //    }
        //};
        super(context, {
            title: "Payment Method",
            commandBar: {
                commands: [
                    {
                        name: "savePayment_appBarCommand",
                        label: "Save",
                        icon: Views.Icons.Save,
                        isVisible: true,
                        canExecute: true,
                        execute: (args: Views.CustomViewControllerExecuteCommandArgs): void => {
                            this.appBarCommandExecute();
                        }
                    },
                    {
                        name: "AddTotal",
                        label: "AddAmount",
                        icon: Views.Icons.Money,
                        isVisible: true,
                        canExecute: true,
                        execute: (args: Views.CustomViewControllerExecuteCommandArgs): void => {
                            this.onclicked();
                        }
                    }
                ]

            }


        });
        this.total = 0;
        CashDenominationHolder.cashTotal = 0;
    }



    public onReady(element: HTMLElement): void {
    
    
        let paginatedDataSource: Controls.IPaginatedDataSource<PaymentMethodData> = {
            pageSize: 10,

            loadDataPage: this._getAllItems.bind(this)
        }
        let dataListElement: HTMLDivElement = element.querySelector(PaymentMethodView.DATA_LIST_QUERY_SELECTOR) as HTMLDivElement;

        let dataListOptions: Readonly<Controls.IPaginatedDataListOptions<PaymentMethodData>> = {
            columns: [
                {
                    title: "Payment Method",
                    ratio: 30,
                    collapseOrder: 1,
                    minWidth: 100,
                    computeValue: (value: PaymentMethodData): string => {
                        return value.paymentmethodname;
                    }
                },
                {
                    title: "Count",
                    ratio: 40,
                    collapseOrder: 2,
                    minWidth: 100,
                    computeValue: (value: PaymentMethodData): string => {
                        /*  return value.count;*/
                        let ht: string = "<button role=\"link\"  class=\"win-interactive iconCount icon-18x18 denominationsModeButton\"></button>";
                        //data-bind=\"click: hello.bind(this)\"
                        //let ht: string = "<button id=selectcountbutton " + "role=" + "link" + "  class=" + "win-interactive iconCount icon - 18x18 denominationsModeButton" + " type=" + "click" + ">Count</button>";
                        return ht;
                    }
                },
                // Inside your dataListOptions definition
                {
                    title: "Total",
                    ratio: 30,
                    collapseOrder: 3,
                    minWidth: 100,
                    computeValue: (value: PaymentMethodData): string => {
                        //let ht: string = `<button  id="totalButton" role="link" class="win-interactive iconCount icon--100x-100 denominationsModeButton">${value.total.toString()}</button>`;
                        //return ht;
                        
                        return this.total.toString();
                    }
                },


            ],

            data: paginatedDataSource,
            interactionMode: Controls.DataListInteractionMode.SingleSelect,



        }

        this.paginatedDataList = this.context.controlFactory.create("", "PaginatedDataList", dataListOptions, dataListElement);

        this.paginatedDataList.addEventListener("SelectionChanged", (eventData: { items: PaymentMethodData[] }) => {
            let newData: string = this._dataListSelectionChanged(eventData.items);
            eventData.items[0].total = Number(newData);

            
        });
        //Commerce.Extensibility.IDataListBaseEventMap
        //this.paginatedDataList.addEventListener(co"")

        //const totalButton = element.querySelector("#totalButton") as HTMLButtonElement;
        //if (totalButton) {
        //    totalButton.addEventListener("click", this.onclicked.bind(this));
        //}
        /* $("#totalButton").on("click", () => this.onclicked());*/

    }

  
  

    public async onclicked(): Promise<void> {
        this.selectedpaymentmethod = {
            paymentmethodid: "",
            paymentmethodname: "",
            count: "",
            total: 0,
        };
        CashDenominationHolder.denoData = [];
        let subtitle: string = "Add Total";
        let options: INumericInputDialogOptions = { numPadLabel: "Enter Total", defaultNumber: "0", title: "Add Total", subTitle: subtitle };

        let numericDialog: ShowNumericInputDialogClientRequest<ShowNumericInputDialogClientResponse> =
            new ShowNumericInputDialogClientRequest<ShowNumericInputDialogClientResponse>(options);

        try {


            const response = await this.context.runtime.executeAsync(numericDialog);
            const now = new Date();

            this.handOverHeader = {

                Terminal: "",
                BusinessDate: now,
                Staff: "",
                Currency: this.selectedpaymentmethod.paymentmethodname,
                Store: "",
                TransDate: now,
                TransTime: now,
                Shift: "",
                ShiftDate: now,
                PosCurrency: "",

                AmountTendered: Number(response.data.result.value),
                CashierOut: CashDenominationHolder.cashierOutgoing,
                CashierIn: CashDenominationHolder.cashierIncoming,
                Tendertype: this.selectedpaymentmethod.paymentmethodname,
                Remarks: CashDenominationHolder.remarks,
                Dataareaid: "",
                DenominationLines: []
            }
            this.totalAmountSum = Number(response.data.result.value);
            let handOverLine: CustomEntities.Entities.CashHandOverLines = {
                LineNum: 0,
                Channel: 0,
                Denomination: 0,
                DenominationQty: 0,
                AmountTendered: Number(response.data.result.value),
                Store: "",
                DataAreaId: "",
                CashHandOverID: ""
            };

            // Ensure that CashDenominationHolder.denoData is initialized
            // if (!CashDenominationHolder.denoData) {
            //     CashDenominationHolder.denoData = [];
            // }

            // Now you can safely push the value onto the array
            CashDenominationHolder.denoData.push(handOverLine);
            this.total = Number(response.data.result.value);
            this.selectedpaymentmethod.paymentmethodname = "CASH";
            this.selectedpaymentmethod.count = "1";
            this.selectedpaymentmethod.paymentmethodid = "1";
            this.selectedpaymentmethod.total = 0;
           
            if (this.total != 0) {this.paginatedDataList.reloadData(); }
            
        } catch (error) {
            console.error("Error:", error);
        }
    }

    public _dataListSelectionChanged(items: PaymentMethodData[]): any {
        this.selectedpaymentmethod = items[0];
        //if (this.selectedpaymentmethod.total == 0.00) {
        //    this.showNumberPad();
        //    // this.paginatedDataList.reloadData();

        //}
        //else {

            const now = new Date();

            this.handOverHeader = {

                Terminal: "",
                BusinessDate: now,
                Staff: "",
                Currency: this.selectedpaymentmethod.paymentmethodname,
                Store: "",
                TransDate: now,
                TransTime: now,
                Shift: "",
                ShiftDate: now,
                PosCurrency: "",

                AmountTendered: this.total,
                CashierOut: CashDenominationHolder.cashierOutgoing,
                CashierIn: CashDenominationHolder.cashierIncoming,
                Tendertype: this.selectedpaymentmethod.paymentmethodname,
                Remarks: CashDenominationHolder.remarks,
                Dataareaid: "",
                DenominationLines: []
            }
            this.CashDenominationView();
        //}
    }
    onShown(){
        this.totalAmountSum = 0;
        if (CashDenominationHolder.denoData !== undefined) {
            // Calculate totalAmountSum from CashDenominationHolder.denoData
            CashDenominationHolder.denoData.forEach(item => {
                this.totalAmountSum += Number(item.AmountTendered);
            });

            this.total = this.totalAmountSum;
            this.loadedData.forEach((value: PaymentMethodData) => {
                if (value.paymentmethodname == this.selectedpaymentmethod.paymentmethodname) {

                    value.total = this.total;

                }
            });
            if (this.paginatedDataList !== undefined) {
                this.paginatedDataList.reloadData();
            }
        }
       
    }

    //public hello() {

    //    alert("hello");
    //}

    public CashDenominationView(): Promise<any> {

        this.context.navigator.navigate("CashDenominationView", '')




        return Promise.resolve({
            canceled: true,
            data: null
        });
    }


    public appBarCommandExecute(): Promise<void> {
        let validtotal: number;
        validtotal = CashDenominationHolder.cashTotal;

        if (this.total == 0) {
            // Show an error message and return a Promise.
             this.showMessageBox(this.context, "Error", "No Payment Details!!", "")
           
        }

        console.log(validtotal + " " + this.total);

        // Initialize the DenominationLines and AmountTendered.
        this.handOverHeader.DenominationLines = [];
        CashDenominationHolder.denoData.forEach((value: CustomEntities.Entities.CashHandOverLines, index: number) => {
            this.handOverHeader.DenominationLines.push(value);
        });

        CashDenominationHolder.denoData = [];
        this.handOverHeader.AmountTendered = this.totalAmountSum;

        // Create the saveCashHandOverRequest.
        let saveCashHandOverRequest: CustomRequest.StoreOperations.SaveCashHandOverDetailsRequest<CustomRequest.StoreOperations.SaveCashHandOverDetailsResponse>
            = new CustomRequest.StoreOperations.SaveCashHandOverDetailsRequest<CustomRequest.StoreOperations.SaveCashHandOverDetailsResponse>(this.handOverHeader);

        // Execute the saveCashHandOverRequest.
        return this.context.runtime.executeAsync(saveCashHandOverRequest)
            .then((result: ClientEntities.ICancelableDataResult<CustomRequest.StoreOperations.SaveCashHandOverDetailsResponse>) => {
                if (result.data.result.Status == "success") {
                    // Show a success message and return a Promise.
                     this.showMessageBox(this.context, "Save Status", "Saved Successfully!!", "");
                }
            })
            .then(() => {
              
                this.RecepitPrint();
                this.context.navigator.navigateToPOSView("HomeView");
            })
            .catch((reason: any) => {
                // Handle errors and show an error message.
                console.log(reason);
                this.showMessageBox(this.context, "ERROR", JSON.stringify(reason), "Cash Hand Over Information Not Saved\n");
            });
    }



    private RecepitPrint() {


        let getreceptPrintRequest: CustomRequest.StoreOperations.GetRecepitPrintDetailsRequest<CustomRequest.StoreOperations.GetRecepitPrintDetailsResponse>
            = new CustomRequest.StoreOperations.GetRecepitPrintDetailsRequest<CustomRequest.StoreOperations.GetRecepitPrintDetailsResponse>();
        this.context.runtime.executeAsync(getreceptPrintRequest)
            .then((response: ClientEntities.ICancelableDataResult<CustomRequest.StoreOperations.GetRecepitPrintDetailsResponse>) => {
                let headdata = response.data.result.HeaderDetails;
                let linedata = response.data.result.LinesDetails;
                let footerdata = response.data.result.FooterDetails;

                let receiptDetails: ProxyEntities.Receipt[] = [{
                    Header: headdata.toString(),
                    Body: linedata.toString(),
                    Footer: footerdata.toString(),
                    Printers: [    //to do
                        {

                            Name: response.data.result.PrinterName,
                            PrinterType: Number(response.data.result.PrinterType),
                            Terminal: Number(response.data.result.Terminal),
                            PrintBehaviorValue: 0,
                            HardwareProfileId: response.data.result.HardwareProfileId,
                            ReceiptType: "XReport",
                            ExtensionProperties: [
                            ]
                            //Name: "Microsoft Print to PDF",
                            //PrinterType: 2,
                            //Terminal: 68719479305,
                            //PrintBehaviorValue: 0,
                            //HardwareProfileId: "HW002",
                            //ReceiptType: "XReport",
                            //ExtensionProperties: [
                            //]
                        }
                    ]
                }];


                let receptPrintRequest: Peripherals.PrinterPrintRequest<Peripherals.PrinterPrintResponse>
                    = new Peripherals.PrinterPrintRequest<Peripherals.PrinterPrintResponse>(receiptDetails);
                this.context.runtime.executeAsync(receptPrintRequest);


            });


    }
    
    public dispose(): void {
        ObjectExtensions.disposeAllProperties(this);
    }


    public showNumberPad(): any {

        let options: INumericInputDialogOptions = { numPadLabel: "Enter total Amount", defaultNumber: "$0.00", decimalPrecision: 2, title: "Declare Tender" };

        let numericDialog: ShowNumericInputDialogClientRequest<ShowNumericInputDialogClientResponse> =
            new ShowNumericInputDialogClientRequest<ShowNumericInputDialogClientResponse>(options);
        this.context.runtime.executeAsync(numericDialog)
            .then((response: ClientEntities.ICancelableDataResult<ShowNumericInputDialogClientResponse>) => {
                console.log(response.canceled);
                console.log(response.data);
                if (response.canceled) {

                    this.total = 0;
                    return;
                }
                else {
                    this.total = Number(response.data.result.value);
                    response.data = null;
                }
            }).then(() => { this.paginatedDataList.reloadData(); });


    }

    private _getAllItems(): Promise<PaymentMethodData[]> {
        if (this.loadedData.length == 0) {
            let methods: PaymentMethodData[] = [];
            let loadDatarequest: CustomRequest.StoreOperations.GetAllPaymentMethodsRequest<CustomRequest.StoreOperations.GetAllPaymentMethodsResponse>
                = new CustomRequest.StoreOperations.GetAllPaymentMethodsRequest<CustomRequest.StoreOperations.GetAllPaymentMethodsResponse>();

            return this.context.runtime.executeAsync(loadDatarequest)
                .then((response: ClientEntities.ICancelableDataResult<CustomRequest.StoreOperations.GetAllPaymentMethodsResponse>) => {

                    response.data.result.forEach((value: CustomEntities.Entities.PaymentMethod) => {
                        let method: PaymentMethodData = {
                            paymentmethodid: value.PaymentCode.toString(),
                            paymentmethodname: value.PaymentName,
                            count: "0",
                            total: 0,

                        };
                        methods.push(method);
                    });
                    this.loadedData = methods;
                    return methods;
                }).catch((reason: any): any => {
                    this.showMessageBox(this.context, "ERROR", "Data Load Error", "");

                });

        }
        else {
            this.UpdateDataList();
            return Promise.resolve(this.loadedData);

        }

    }

    public UpdateDataList(): void {
        this.loadedData.forEach((value: PaymentMethodData) => {
            if (value.paymentmethodname == this.selectedpaymentmethod.paymentmethodname) {

                value.total = this.total;

            }
        });


    }



    public showMessageBox(context: IExtensionContext, title: string, message: string, subTitle: string) {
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
