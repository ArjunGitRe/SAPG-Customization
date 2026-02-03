import * as Dialogs from "PosApi/Create/Dialogs";
import ko from "knockout"
//import * as Controls from "PosApi/Consume/Controls";
import { ClientEntities} from "PosApi/Entities";
import { Entities as CustomEntities} from "../../DataService/DataServiceEntities.g";
import {
    ShowListInputDialogClientRequest, ShowListInputDialogClientResponse,
    IListInputDialogItem, IListInputDialogOptions
} from "PosApi/Consume/Dialogs"
import { ObjectExtensions } from "PosApi/TypeExtensions";
import IOutboundInventoryBatch from "../../Models/InventoryOutbound/OutboundInventoryBatch"
import IItemWithBatchListDialogResult from "./IItemWithBatchListDialogResult"
import { StringExtensions } from "PosApi/TypeExtensions"
import { StoreOperations } from "../../DataService/DataServiceRequests.g"

type ItemBatchesValidated = (result: IItemWithBatchListDialogResult) => void;

export default class ItemWithBatchListDialog extends Dialogs.ExtensionTemplatedDialogBase {

    _resolve: ItemBatchesValidated;

    lines: ko.ObservableArray<IOutboundInventoryBatch>;

    constructor(lines: IOutboundInventoryBatch[]) {
        super();
        this.lines = ko.observableArray(lines);
    }

    onReady(element: HTMLElement): void {
        ko.applyBindings(this, element);
    }

    public open(): Promise<IItemWithBatchListDialogResult>{

        let promise: Promise<IItemWithBatchListDialogResult> = new Promise((resolve: ItemBatchesValidated, reject: (reason: any) => void): void => {
            this._resolve = resolve; 

            let dialogOptions: Dialogs.ITemplatedDialogOptions = {
                title: "",
                subTitle: "Inventory Outbound Batches",
                button1: {
                    id: "Create",
                    isPrimary: true,
                    label: "Create",
                    onClick: (): boolean => {
                        this.validateAndReturnLines();
                        return true;
                    }
                },
                button2: {
                    id: "CancelButton",
                    isPrimary: false,
                    label: "Cancel",
                    onClick: (): boolean => {
                        this.resolve({ validated: false, batchLines: null });
                        return true;
                    }
                },
                onCloseX: (): boolean => {
                    return true;
                }
            };
            this.openDialog(dialogOptions);
        });
        return promise; 
    }

    onCloseFunction(): boolean {
        return true;
    }

    resolve(result: IItemWithBatchListDialogResult) {
        if (ObjectExtensions.isFunction(this._resolve)) {
            this._resolve(result);
            this._resolve = null;
        } 
    }

    onItemCLick = (data: IOutboundInventoryBatch) => {
        let itemBatchesReq: StoreOperations.GetItemAvailableBatchesRequest<StoreOperations.GetItemAvailableBatchesResponse> =
            new StoreOperations.GetItemAvailableBatchesRequest<StoreOperations.GetItemAvailableBatchesResponse>(data.itemId);
        this.context.runtime.executeAsync(itemBatchesReq)
            .then((itemBatchesResp: ClientEntities.ICancelableDataResult<StoreOperations.GetItemAvailableBatchesResponse>) => {
                let lisntInputDialogOptionItems: IListInputDialogItem[] = [];
                itemBatchesResp.data.result.forEach((itemBatch: CustomEntities.Batch) => {
                    let inputBatchLine: IListInputDialogItem = { value: itemBatch, label: itemBatch.BatchId };
                    lisntInputDialogOptionItems.push(inputBatchLine);
                });
      
                let listInputDialogOptions: IListInputDialogOptions = {
                    title: "Batches for " + data.itemName,
                    items: lisntInputDialogOptionItems
                }
                let showBatchesReq: ShowListInputDialogClientRequest<ShowListInputDialogClientResponse> =
                    new ShowListInputDialogClientRequest<ShowListInputDialogClientResponse>(listInputDialogOptions);
                this.context.runtime.executeAsync(showBatchesReq)
                    .then((batchResponse: ClientEntities.ICancelableDataResult<ShowListInputDialogClientResponse>) => {
                        let lines: IOutboundInventoryBatch[] = [];
                        this.lines().forEach((line: IOutboundInventoryBatch) => {
                            if (line.productId == data.productId) {
                                line.itemBatch = batchResponse.data.result.value.value;
                            }
                            lines.push(line);
                        });
                        this.lines([]);
                        this.lines(lines);
                        //this.lines.valueHasMutated();
                    });
            })

    }

    validateAndReturnLines() {
        let validated: boolean = true;
        this.lines().forEach((line: IOutboundInventoryBatch) => {
            if (StringExtensions.isNullOrWhitespace(line.itemBatch) || StringExtensions.isEmpty(line.itemBatch)) {
                validated = false;
            }
        });
        if (validated) {
            return this.resolve({ validated: true, batchLines: this.lines() });
        }
        else {
            return this.resolve({ validated: false, batchLines: null });
        }
    }
}