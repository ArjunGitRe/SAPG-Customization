import { ExtensionOperationRequestBase } from "PosApi/Create/Operations";
import SalesReportOperationResponse from "./SalesReportOperationResponse";

export default class SalesReportOperationRequest<TResponse extends SalesReportOperationResponse> extends ExtensionOperationRequestBase<TResponse> {
    constructor(correlationId: string) {
        super(4008, correlationId);
    }
}