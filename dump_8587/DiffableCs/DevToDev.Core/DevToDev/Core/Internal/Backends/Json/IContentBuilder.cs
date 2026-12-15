namespace DevToDev.Core.Internal.Backends.Json;

internal interface IContentBuilder
{

	public BaseRequestContent CreateABTestConfigRequestContent(Identifiers identifiers, Versions versions, BackendUserCard userCard) { }

	public BaseRequestContent CreateABTestsInvolvedExperimentsRequestContent(Identifiers identifiers, ABTestsSuitableExperiment[] suitableExperiments) { }

	public BaseRequestContent CreateReceiptValidationRequestContent(string receipt, string certificate, string deviceId) { }

	public BaseRequestContent GetContent(int attempt, Identifiers identifiers) { }

	public BaseRequestContent GetContent(Identifiers identifiers, Versions versions) { }

	public BaseRequestContent GetContent(Identifiers identifiers, Package package) { }

}

