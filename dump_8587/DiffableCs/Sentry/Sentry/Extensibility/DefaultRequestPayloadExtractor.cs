namespace Sentry.Extensibility;

[Nullable(0)]
[NullableContext(1)]
public class DefaultRequestPayloadExtractor : BaseRequestPayloadExtractor
{

	public DefaultRequestPayloadExtractor() { }

	protected virtual object DoExtractPayLoad(IHttpRequest request) { }

	protected virtual bool IsSupported(IHttpRequest request) { }

}

