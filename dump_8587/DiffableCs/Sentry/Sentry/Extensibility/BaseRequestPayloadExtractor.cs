namespace Sentry.Extensibility;

[Nullable(0)]
[NullableContext(1)]
public abstract class BaseRequestPayloadExtractor : IRequestPayloadExtractor
{

	protected BaseRequestPayloadExtractor() { }

	protected abstract object DoExtractPayLoad(IHttpRequest request) { }

	public override object ExtractPayload(IHttpRequest request) { }

	protected abstract bool IsSupported(IHttpRequest request) { }

}

