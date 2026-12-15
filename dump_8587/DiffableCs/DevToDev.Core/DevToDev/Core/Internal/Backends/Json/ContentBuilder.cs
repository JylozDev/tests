namespace DevToDev.Core.Internal.Backends.Json;

internal sealed class ContentBuilder : IContentBuilder
{
	private readonly ICompressor compressor; //Field offset: 0x10

	public ContentBuilder(ICompressor compressor) { }

	public override BaseRequestContent CreateABTestConfigRequestContent(Identifiers identifiers, Versions versions, BackendUserCard userCard) { }

	public override BaseRequestContent CreateABTestsInvolvedExperimentsRequestContent(Identifiers identifiers, ABTestsSuitableExperiment[] suitableExperiments) { }

	public override BaseRequestContent CreateReceiptValidationRequestContent(string receipt, string certificate, string deviceId) { }

	public override BaseRequestContent GetContent(Identifiers identifiers, Package package) { }

	public override BaseRequestContent GetContent(int attempt, Identifiers identifiers) { }

	public override BaseRequestContent GetContent(Identifiers identifiers, Versions versions) { }

	private List<RequestHeader> PutHeaders(Identifiers identifiers) { }

	private List<RequestHeader> PutHeadersForDeviceId(string deviceId) { }

}

