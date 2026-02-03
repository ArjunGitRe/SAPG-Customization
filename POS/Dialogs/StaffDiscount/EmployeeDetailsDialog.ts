import * as Dialogs from "PosApi/Create/Dialogs";
//import { ObjectExtensions } from "PosApi/TypeExtensions"
import { IExtensionContext } from "PosApi/Framework/ExtensionContext";
/*import * as MenuControls from "PosUISdk/Controls/Menu";*/
//import TextInputDialog from "../Controls/TextInputDialog";
import StaffDiscountInterface from "../../Models/StaffDiscount/StaffDiscountInterface";
import { Entities } from "../../DataService/DataServiceEntities.g";
import ko, { Observable } from "knockout";

//type StaffDiscountConfirmResult = (value: StaffDiscountInterface.StaffDiscountConfirmResult) => void;
//type SearchCustomerDialogReject = (reason: any) => void;

export default class EmployeeDetailsDialog extends Dialogs.ExtensionTemplatedDialogBase {
   // public messagePassedToDialog: Observable<string>;
    
   // public menuStatic: MenuControls.Menu;
    public employeeName: Observable<string>;
    public employeeId: Observable<string>
    public businessUnit: Observable<string>;
    public lastTransactionValue: Observable<string>
    public lastTransactionDate: Observable<string>
    public balance: Observable<string>;
    public showNoData: Observable<boolean>;
    public showData: Observable<boolean>;
    //public textTotalPOintsValue: Observable<string>
    //public textLastTransactionValue: Observable<string>;
    //public textcurrentTier: Observable<string>;
    //public textPointsValue: Observable<string>;
    public dialogResult: Observable<string>;
  
   // public context: any;

    private _resolve: any;

    constructor(_context: IExtensionContext, staffData: Entities.StaffDiscount) {
        super();
        this.employeeName = ko.observable("");
        this.employeeId = ko.observable("");
        this.businessUnit = ko.observable("");
        //this.department = ko.observable("");
        this.balance = ko.observable("");
        this.lastTransactionDate = ko.observable("");
        this.lastTransactionValue = ko.observable("");
        this.showNoData = ko.observable(true);
        this.showData = ko.observable(true);
        //this.dialogResult = ko.observable("");

        //this.context = _context;

        this.employeeName(staffData.EmployeeName);
        this.employeeId(staffData.EmployeeId);
        this.businessUnit(staffData.BusinessUnit);
        //this.department(staffData.Department);
        this.balance(staffData.DiscountBalance.toString());
        this.lastTransactionDate(staffData.LastPurchaseDate.toDateString());
        this.lastTransactionValue(staffData.LastPurchaseAmount.toString());
        if (staffData.Status == "00") {
            this.showNoData(false);
            this.showData(true);
        }
        else
        {
            this.showNoData(true);
            this.showData(false);
        }
        this.dialogResult = ko.observable("");

   }

    public onReady(element: HTMLElement): void {
        ko.applyBindings(this, element);
       
    }

    public async open(): Promise<StaffDiscountInterface> {
        // set selected open and close hour
        let promise: Promise<StaffDiscountInterface> = new Promise((resolve) => {
            this._resolve = resolve;
            let option: Dialogs.ITemplatedDialogOptions = {
                title: "Employee Discount Details",
                button1: {
                    id: "btnOK",
                    label: "Apply",
                    isPrimary: true,
                    onClick: this.btnApplyClickHandler.bind(this)
                },
                button2: {
                    id: "btnCancel",
                    label: "Cancel",
                    onClick: this.btnCancelClickHandler.bind(this)
                }
            };
            this.openDialog(option);
        });
       
        return promise;
    }
        

    private btnApplyClickHandler(): boolean {
        this._resolve({
            confirmed: true,
            error: ""
        });
        return true;
    }

    private btnCancelClickHandler(): boolean {
        this._resolve({
            confirmed: false,
            error: ""
        });
        return true;
        //return t;
    }


   // private resolvePromise(result: any): void {
   //        this._resolve = null;
   // }
}