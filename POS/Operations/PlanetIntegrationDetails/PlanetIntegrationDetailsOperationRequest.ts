import { ExtensionOperationRequestBase } from "PosApi/Create/Operations";
import PlanetIntegrationDetailsOperationResponse from "./PlanetIntegrationDetailsOperationResponse";

export default class PlanetIntegrationDetailsOperationRequest<TResponse extends PlanetIntegrationDetailsOperationResponse> extends ExtensionOperationRequestBase<TResponse> {
    constructor(correlationId: string) {
        super(4007, correlationId);
    }
}