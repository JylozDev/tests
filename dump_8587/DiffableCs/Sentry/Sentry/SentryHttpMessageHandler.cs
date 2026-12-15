namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
public class SentryHttpMessageHandler : SentryMessageHandler
{
	internal const string HttpClientOrigin = "auto.http.client"; //Field offset: 0x0
	internal const string HttpStartTimestampKey = "http.start_timestamp"; //Field offset: 0x0
	internal const string HttpEndTimestampKey = "http.end_timestamp"; //Field offset: 0x0
	internal const string RequestStartKey = "request_start"; //Field offset: 0x0
	private readonly IHub _hub; //Field offset: 0x38
	[Nullable(2)]
	private readonly SentryOptions _options; //Field offset: 0x40
	[Nullable(2)]
	private readonly ISentryFailedRequestHandler _failedRequestHandler; //Field offset: 0x48

	public SentryHttpMessageHandler() { }

	public SentryHttpMessageHandler(HttpMessageHandler innerHandler) { }

	public SentryHttpMessageHandler(IHub hub) { }

	public SentryHttpMessageHandler(HttpMessageHandler innerHandler, IHub hub) { }

	[NullableContext(2)]
	internal SentryHttpMessageHandler(IHub hub, SentryOptions options, HttpMessageHandler innerHandler = null, ISentryFailedRequestHandler failedRequestHandler = null) { }

	protected private virtual void HandleResponse(HttpResponseMessage response, ISpan span, string method, string url) { }

	protected private virtual ISpan ProcessRequest(HttpRequestMessage request, string method, string url) { }

}

