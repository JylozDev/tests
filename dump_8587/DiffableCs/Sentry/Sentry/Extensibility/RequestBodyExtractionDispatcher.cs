namespace Sentry.Extensibility;

[Nullable(0)]
[NullableContext(1)]
public class RequestBodyExtractionDispatcher : IRequestPayloadExtractor
{
	private readonly SentryOptions _options; //Field offset: 0x10
	private readonly Func<RequestSize> _sizeSwitch; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IEnumerable<IRequestPayloadExtractor> <Extractors>k__BackingField; //Field offset: 0x20

	internal IEnumerable<IRequestPayloadExtractor> Extractors
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	public RequestBodyExtractionDispatcher(IEnumerable<IRequestPayloadExtractor> extractors, SentryOptions options, Func<RequestSize> sizeSwitch) { }

	public override object ExtractPayload(IHttpRequest request) { }

	[CompilerGenerated]
	internal IEnumerable<IRequestPayloadExtractor> get_Extractors() { }

}

