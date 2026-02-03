import IOutboundInventoryBatch from "../../Models/InventoryOutbound/OutboundInventoryBatch";

export default interface IItemWithBatchListDialogResult {
    validated: boolean;
    batchLines: IOutboundInventoryBatch[]
}