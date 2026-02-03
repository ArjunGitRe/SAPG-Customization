import * as Views from "PosApi/Create/Views"

import { ObjectExtensions } from "PosApi/TypeExtensions";
import { ClientEntities } from "PosApi/Entities";
import * as CustomRequest from "../../DataService/DataServiceRequests.g"
import * as CustomEntities from "../../DataService/DataServiceEntities.g"

import { INumericInputDialogOptions, ShowMessageDialogClientRequest, ShowMessageDialogClientResponse, ShowNumericInputDialogClientRequest, ShowNumericInputDialogClientResponse } from "PosApi/Consume/Dialogs";
import { IExtensionContext } from "PosApi/Framework/ExtensionContext";
import CashDenominationHolder from "../../Data/CashDenominationHolder";
import { GetDeviceConfigurationClientRequest, GetDeviceConfigurationClientResponse } from "PosApi/Consume/Device";
import ko from "knockout";
export interface CashDenomination {
    denominationValue: number,
    denominationName: string,
    quantity: string,
    total: number,

}
export default class CashDenominationView extends Views.CustomViewControllerBase {
    public loadedData: CashDenomination[] = [];

    public selectedpaymentmethod: CashDenomination;
   // private static readonly DATA_LIST_QUERY_SELECTOR: string = "#CashDenominationView_DataList";
    public currencyType: string;
    public qty: number;
    public total: number;
     amountSum: ko.Observable<number>;
    public netTotal: number;
    public denoResult1: CustomEntities.Entities.CashHandOverLines[];
    denominations: ko.ObservableArray<CashDenomination>;

    constructor(context: Views.ICustomViewControllerContext, currency: string) {
       
     
        super(context, {
            title: "Cash Denomination",
            commandBar: {
                commands: [
                    {
                        name: "saveDenomination_appBarCommand",
                        label: "Save",
                        icon: Views.Icons.Save,
                        isVisible: true,
                        canExecute: true,
                        execute: (args: Views.CustomViewControllerExecuteCommandArgs): void => {
                            this.appBarCommandExecute();
                        }
                    }
                ]
            }
        });
        this.amountSum = ko.observable(0.00);
        this.currencyType = currency;
        this.denominations = ko.observableArray([]);
     
    }
 
    public onReady(element: HTMLElement): void {
        ko.applyBindings(this, element);
       
        this._getAllItems().then((data) => {
            this.loadedData = data;
            this.denominations(this.loadedData);
        });
    }

 

    //public _dataListSelectionChanged(items: CashDenomination[]): any {
    //    this.selectedpaymentmethod = items[0];
    //    items.forEach((value: CashDenomination) => {
    //        this.selectedpaymentmethod = value;
    //        this.CashDenominationDialogOpen(value.denominationValue.toString());
    //    });
    //}




    public CashDenominationDialogOpen(denominationvalue: number,): void {
        let subtitle: string = "Denomination" + "\t" + denominationvalue.toString();
        let options: INumericInputDialogOptions = { numPadLabel: "Enter Quantity", defaultNumber: "0", title: "Add Quantity", subTitle: subtitle };

        let numericDialog: ShowNumericInputDialogClientRequest<ShowNumericInputDialogClientResponse> =
            new ShowNumericInputDialogClientRequest<ShowNumericInputDialogClientResponse>(options);

        this.context.runtime.executeAsync(numericDialog)
            .then((response: ClientEntities.ICancelableDataResult<ShowNumericInputDialogClientResponse>) => {
                if (response.canceled) {
                    this.qty = 0;
                    return;
                } else {
                   
                    for (let i = 0; i < this.loadedData.length; i++) {
                        if (this.loadedData[i].denominationValue === Number(denominationvalue)) {
                         
                            this.loadedData[i].quantity = response.data.result.value;
                            this.loadedData[i].total = Number(this.loadedData[i].quantity) * this.loadedData[i].denominationValue;
                            break; 
                        }
                    }

                    this.qty = Number(response.data.result.value);
                    response.data = null;
                }
            })
            .then(() => {
                this.denominations(this.loadedData);
                this.UpdateDataListQty(denominationvalue);
            });
    }


    public CashDenominationTotalDialogOpen(denominationvalue: string): void {

        let subtitle: string = "Denomination" + "\t" + denominationvalue.toString();
        let options: INumericInputDialogOptions = { numPadLabel: "Enter Total", defaultNumber: "0", title: "Add Total", subTitle: subtitle };

        let numericDialog: ShowNumericInputDialogClientRequest<ShowNumericInputDialogClientResponse> =
            new ShowNumericInputDialogClientRequest<ShowNumericInputDialogClientResponse>(options);
        this.context.runtime.executeAsync(numericDialog)
            .then((response: ClientEntities.ICancelableDataResult<ShowNumericInputDialogClientResponse>) => {
                if (response.canceled) {
                    this.total = 0;
                    return;
                }
                else {
                    for (let i = 0; i < this.loadedData.length; i++) {
                        if (this.loadedData[i].denominationValue === Number(denominationvalue)) {

                            this.loadedData[i].total = Number(response.data.result.value);
                            let quantity: number = this.loadedData[i].total / this.loadedData[i].denominationValue;
                            this.loadedData[i].quantity = quantity.toString();
                            break;
                        }
                    }
           
                    this.total = Number(response.data.result.value)
                    response.data = null;
                }
            }).then(() => {
                this.denominations(this.loadedData);
                this.UpdateDataListTotal(denominationvalue);
              
            });

    }
  
    public appBarCommandExecute(): void {

        if (CashDenominationHolder.denoData == undefined) {
            CashDenominationHolder.denoData = [];
        }
        this.loadedData.forEach((value: CashDenomination, index: number) => {
            console.log(value.denominationValue);
            let handOverLine: CustomEntities.Entities.CashHandOverLines = {
                LineNum: index + 1,
                Channel: 0,
                Denomination: Number(value.denominationValue),
                DenominationQty: Number(value.quantity),
                AmountTendered: Number(value.total),
                Store: "",
                DataAreaId: "",
                CashHandOverID: ""

            };
            CashDenominationHolder.denoData.push(handOverLine);


        });

        this.context.navigator.navigateBack();
       
    }

    onShown() {
        if (this.loadedData != undefined) {  this.loadedData.splice(0, this.loadedData.length);}
       
        if (CashDenominationHolder.denoData != undefined) {  CashDenominationHolder.denoData.splice(0, CashDenominationHolder.denoData.length);}
       
    }

    public dispose(): void {
        ObjectExtensions.disposeAllProperties(this);
    }




    private _getAllItems(): Promise<CashDenomination[]> {
        if (this.loadedData.length == 0) {
            let methods: CashDenomination[] = [];
            let storeDetails: GetDeviceConfigurationClientRequest<GetDeviceConfigurationClientResponse> = new GetDeviceConfigurationClientRequest<GetDeviceConfigurationClientResponse>(this.context.logger.getNewCorrelationId());
            return this.context.runtime.executeAsync(storeDetails)
                .then((respo: ClientEntities.ICancelableDataResult<GetDeviceConfigurationClientResponse>) => { 
                
                 let getCashDenominationrequest: CustomRequest.StoreOperations.GetCashDenominationsByCurrencyRequest<CustomRequest.StoreOperations.GetCashDenominationsByCurrencyResponse>
                  = new CustomRequest.StoreOperations.GetCashDenominationsByCurrencyRequest<CustomRequest.StoreOperations.GetCashDenominationsByCurrencyResponse>(respo.data.result.Currency);
                    CashDenominationHolder.cashTotal = 0;
                    return this.context.runtime.executeAsync(getCashDenominationrequest)
                })
                .then((response: ClientEntities.ICancelableDataResult<CustomRequest.StoreOperations.GetCashDenominationsByCurrencyResponse>) => {

                    response.data.result.forEach((value: CustomEntities.Entities.CashDenominations) => {

                        let method: CashDenomination = {

                            denominationValue: value.DenominationValue,
                            denominationName: value.DenominationName + "\t\n" + value.DenominationValue,
                            quantity: "0",
                            total: 0.00,

                        };

                        methods.push(method);
                    });
                    this.loadedData = methods;
                    //this.InitializeCashDenominationHolder();
                    return methods;
                }).catch((reason: any): any => {
                    this.showMessageBox(this.context, "ERROR", "Cash Hand Over Information Not Saved", reason);
                });

                
        }
        else {

            //this.UpdateDataList(denominationvalue);
            this.qty = 0;
            return Promise.resolve(this.loadedData);





        }
    }
    //public UpdateDataList(denominationvalue:number): void {
    //    this.netTotal = 0;
    //    CashDenominationHolder.cashTotal = 0;
    //    this.selectedpaymentmethod.denominationValue = denominationvalue;
    //    this.loadedData.forEach((value: CashDenomination) => {

    //        if (value.denominationValue == this.selectedpaymentmethod.denominationValue) {

    //            value.total = Number(this.qty * Number(this.selectedpaymentmethod.denominationValue));
    //            value.quantity = String(this.qty);

    //       }
    //        this.netTotal = this.netTotal + Number(value.total);
    //       // this.amountSum(this.netTotal);
    //    });
    //    CashDenominationHolder.cashTotal = this.netTotal;

    //}
    public UpdateDataListQty(denominationvalue: number): void {
        this.netTotal = 0;
        CashDenominationHolder.cashTotal = 0;

        const updatedData = this.loadedData.map((value: CashDenomination) => {
            if (value.denominationValue === denominationvalue) {
                value.quantity = String(this.qty);
                value.total = Number(value.quantity) * value.denominationValue;
            }

            // Accumulate the total for all items
            this.netTotal += Number(value.total);

            return value;
        });

        // Clear the existing data and push the updated data
        this.denominations.removeAll();
        this.denominations.push(...updatedData);

        // Update the cash total
        CashDenominationHolder.cashTotal = this.netTotal;
        this.amountSum(this.netTotal);
    }

    public UpdateDataListTotal(denominationvalue: string): void {
        this.netTotal = 0;
        CashDenominationHolder.cashTotal = 0;
        let deno: number = Number(denominationvalue);
        const updatedData = this.loadedData.map((value: CashDenomination) => {
            if (value.denominationValue === deno) {
                value.total = this.total;
                let quant: Number = Number(value.total) / value.denominationValue;
                value.quantity = quant.toString(); 
            }

            // Accumulate the total for all items
            this.netTotal += Number(value.total);

            return value;
        });

        // Clear the existing data and push the updated data
        this.denominations.removeAll();
        this.denominations.push(...updatedData);

        // Update the cash total
        CashDenominationHolder.cashTotal = this.netTotal;
    }



    public InitializeCashDenominationHolder() {

        if (CashDenominationHolder.denoData == undefined) {
            CashDenominationHolder.denoData = [];
        }
        this.loadedData.forEach((value: CashDenomination, index: number) => {
            console.log(value.denominationValue);
            let handOverLine: CustomEntities.Entities.CashHandOverLines = {
                LineNum: index + 1,
                Channel: 0,
                Denomination: Number(value.denominationValue),
                DenominationQty: Number(value.quantity),
                AmountTendered: Number(value.total),
                Store: "",
                DataAreaId: "",
                CashHandOverID: ""

            };
            CashDenominationHolder.denoData.push(handOverLine);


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