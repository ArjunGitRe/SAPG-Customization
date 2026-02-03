import { ExtensionOperationRequestBase } from "PosApi/Create/Operations";
import ValidateLoyaltyDiscountOtpOperationResponse from "./ValidateLoyaltyDiscountOtpOperationResponse";


export default class ValidateLoyaltyDiscountOtpOperationRequest<TResponse extends ValidateLoyaltyDiscountOtpOperationResponse>
    extends ExtensionOperationRequestBase<TResponse> {
    constructor(correlationId: string) {
        super(4003, correlationId);
    }
}