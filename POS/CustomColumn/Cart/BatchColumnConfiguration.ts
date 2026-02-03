import {
    ICustomLinesGridColumnContext,
    CustomLinesGridColumnBase
} from "PosApi/Extend/Views/CartView";

import { CustomGridColumnAlignment } from "PosApi/Extend/Views/CustomGridColumns";
import { ProxyEntities } from "PosApi/Entities";

export default class LinesBatchGridColumn  extends CustomLinesGridColumnBase {
   
    constructor(context: ICustomLinesGridColumnContext) {
        super(context);
    }

    public title(): string {
        return "Batch";
    }

    public alignment(): CustomGridColumnAlignment {
        return CustomGridColumnAlignment.Right;
    }

    public computeValue(cartLine: ProxyEntities.CartLine): string {
        let batchExt: ProxyEntities.CommerceProperty[] = cartLine.ExtensionProperties.filter((value: ProxyEntities.CommerceProperty) => {
            if (value.Key == "TSCINVENTBATCHID") {
                return true;
            }
            return false;
        });

        if (batchExt.length == 0) {
            return "";
        }

        return batchExt[0].Value.StringValue;
    }

}