import {
    ShowListInputDialogClientRequest, ShowListInputDialogClientResponse, IListInputDialogOptions,
    IListInputDialogItem, ShowListInputDialogError, IListInputDialogResult
} from "PosApi/Consume/Dialogs";
import { IExtensionContext } from "PosApi/Framework/ExtensionContext";
import { ClientEntities } from "PosApi/Entities";
import { Entities as CustomEntitites } from "../../DataService/DataServiceEntities.g"

export default class BatchSelectionDialog {
    public async show(context: IExtensionContext, itemId: string, itemBatches: Array<CustomEntitites.Batch>): Promise<string> {
        let promise: Promise<string> = new Promise<string>((resolve: (batchId: string) => void, reject: (reason?: any) => void) => {

        let listItems: ListData[] = [];
        itemBatches.forEach((value, index) => {
            listItems.push(new ListData(value.BatchId, value));
        });

        listItems = listItems.sort((a, b) => ( a.value.ExpDate > b.value.ExpDate ? -1 : 1 ));

        /* Convert your list data into an array of IListInputDialogItem */
        let convertedListItems: IListInputDialogItem[] = listItems.map((listItem: ListData): IListInputDialogItem => {
            var Difference_In_Time = listItem.value.ExpDate.getTime() - new Date().getTime();
            var Difference_In_Days = Difference_In_Time / (1000 * 3600 * 24);
            let expireText: string = Difference_In_Days > 0 ? "Expires in " + Difference_In_Days.toFixed(0) + " days" : "Expired before " + (Difference_In_Days * -1).toFixed(0) + " days";
            let convertedListItem: IListInputDialogItem = {
                label: listItem.label + "\n, " + expireText , // string to be displayed for the given item
                value: listItem // list data item that the string label represents
            };
            return convertedListItem;
        });

        let listInputDialogOptions: IListInputDialogOptions = {
            title: "Select batch number for item " + itemId, // string that denotes the optional title on the list dialog
            subTitle: "", // string that denotes the optional subtitle under the title
            items: convertedListItems,
            onBeforeClose: this.onBeforeClose.bind(this)
        };

        //if (convertedListItems.length == 0) {
        //    resolve("");
        //}

        let dialogRequest: ShowListInputDialogClientRequest<ShowListInputDialogClientResponse> =
            new ShowListInputDialogClientRequest<ShowListInputDialogClientResponse>(listInputDialogOptions);

        return context.runtime.executeAsync(dialogRequest)
            .then((result: ClientEntities.ICancelableDataResult<ShowListInputDialogClientResponse>) => {
                if (!result.canceled) {
                    /* The response returns the selected IListInputDialogItem */
                    let selectedItem: IListInputDialogItem = result.data.result.value;
                    let selectedListData: ListData = selectedItem.value;
                    var today = new Date();
                    var d = String(today.getDate()).length == 1 ? "0" + today.getDate() : String(today.getDate());
                    var m = String(today.getMonth() + 1).length == 1 ? "0" + String(today.getMonth() + 1) : String(today.getMonth() + 1); //January is 0!
                    var y = today.getFullYear();
                    let todayInt: number = parseInt(y + m + d);
                    var d1 = String(selectedItem.value.value.ExpDate.getDate()).length == 1 ? "0" + selectedItem.value.value.ExpDate.getDate() : String(selectedItem.value.value.ExpDate.getDate());
                    var m1 = String(selectedItem.value.value.ExpDate.getMonth() + 1).length == 1 ? "0" + String(selectedItem.value.value.ExpDate.getMonth() + 1) : String(selectedItem.value.value.ExpDate.getMonth() + 1); //January is 0!
                    var y1 = selectedItem.value.value.ExpDate.getFullYear();
                    let expiryInt: number = parseInt(y1 + m1 + d1);
                               
                    if (expiryInt <= todayInt) {
                        reject("expired");
                    }
                    context.logger.logInformational("Selected ListData label: " + selectedListData.label);
                    context.logger.logInformational("Selected ListData value: " + selectedListData.value);
                    resolve(selectedItem.label);
                } else {
                    context.logger.logInformational("ListInputDialog is canceled.");
                    resolve(null);
                }
            })
            .catch((reason: any) => {
                context.logger.logError(JSON.stringify(reason));
                reject(reason);
            });
        });

        return promise;
    }

    /**
     * Decides what to do with the dialog based on the list item pressed
     * @param {ClientEntities.ICancelableDataResult<IListInputDialogResult>} result Selected result of dialog
     * @returns {Promise<void>} The returned promise
     */
    private onBeforeClose(result: ClientEntities.ICancelableDataResult<IListInputDialogResult>): Promise<void> {
        if (!result.canceled) {
            return Promise.resolve();
        } else {
            let error: ShowListInputDialogError = new ShowListInputDialogError("Please select batch to continue.");
            return Promise.reject(error);
        }
    }
}

class ListData {
    label: string;
    value: CustomEntitites.Batch;

    constructor(label: string, value: CustomEntitites.Batch) {
        this.label = label;
        this.value = value;
    }
}