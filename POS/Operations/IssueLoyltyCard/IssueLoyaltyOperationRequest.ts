import { ExtensionOperationRequestBase } from "PosApi/Create/Operations";
import IssueLoyaltyOperationResponse from "./IssueLoyaltyOperationResponse";


export default class IssueLoyaltyOperationRequest<TResponse extends IssueLoyaltyOperationResponse>
    extends ExtensionOperationRequestBase<TResponse> {
    constructor(correlationId: string) {
        super(4004, correlationId);
    }
}