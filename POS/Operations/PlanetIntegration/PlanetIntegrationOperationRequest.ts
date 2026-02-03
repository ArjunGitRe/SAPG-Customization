import { ExtensionOperationRequestBase } from "PosApi/Create/Operations";
import PlanetIntegrationOperationResponse from "./PlanetIntegrationOperationResponse";

export default class PlanetIntegrationOperationRequest<TResponse extends PlanetIntegrationOperationResponse> extends ExtensionOperationRequestBase<TResponse> {
    constructor(correlationId: string) {
        super(4002, correlationId);
    }
}