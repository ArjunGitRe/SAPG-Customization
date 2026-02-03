import { ExtensionOperationRequestBase } from "PosApi/Create/Operations";
import CashHandOverOperationResponse from "./CashHandOverOperationResponse";

export default class CashHandOverOperationRequest<TResponse extends CashHandOverOperationResponse> extends ExtensionOperationRequestBase<TResponse> {
    constructor(correlationId: string) {
        super(4005, correlationId);
    }
}
