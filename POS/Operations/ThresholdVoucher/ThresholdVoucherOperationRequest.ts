import { ExtensionOperationRequestBase } from "PosApi/Create/Operations"
import ThresholdVoucherOperationResponse from "./ThresholdVoucherOperationResponse"

export default class ThresholdVoucherOperationRequest<TResponse extends ThresholdVoucherOperationResponse> extends ExtensionOperationRequestBase<TResponse>
{
    constructor(correlationId: string) {
        super(4009, correlationId);
    }
}