import { StockCountDetailsExtensionCommandBase, IStockCountDetailsToExtensionCommandMessageTypeMap, IStockCountDetailsExtensionCommandState } from "PosApi/Extend/Views/StockCountDetailsView";
import { IExtensionCommandContext } from "PosApi/Extend/Views/AppBarCommands";


export default class AddBatchCommand extends StockCountDetailsExtensionCommandBase {
    constructor(context: IExtensionCommandContext<IStockCountDetailsToExtensionCommandMessageTypeMap>) {
        super(context);
        this.id = "addStockCountBatchCommand";
        this.label = "Add Batch";
        this.extraClass = "iconLightningBolt";
      
    }

    protected init(state: IStockCountDetailsExtensionCommandState): void {
        this.isVisible = true;
    }

    protected execute(): void {
       
    }

}