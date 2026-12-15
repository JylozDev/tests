namespace Sentry.Extensibility;

[NullableContext(1)]
public interface IRequestPayloadExtractor
{

	public object ExtractPayload(IHttpRequest request) { }

}

