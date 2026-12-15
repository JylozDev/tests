namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
public class SentryGraphQLHttpMessageHandler : SentryMessageHandler
{
	internal const string GraphQlOrigin = "auto.graphql"; //Field offset: 0x0
	private readonly IHub _hub; //Field offset: 0x38
	[Nullable(2)]
	private readonly SentryOptions _options; //Field offset: 0x40
	[Nullable(2)]
	private readonly ISentryFailedRequestHandler _failedRequestHandler; //Field offset: 0x48

	[NullableContext(2)]
	public SentryGraphQLHttpMessageHandler(HttpMessageHandler innerHandler = null, IHub hub = null) { }

	[NullableContext(2)]
	internal SentryGraphQLHttpMessageHandler(IHub hub, SentryOptions options, HttpMessageHandler innerHandler = null, ISentryFailedRequestHandler failedRequestHandler = null) { }

	private void AddIfExists(Dictionary<String, String> breadcrumbData, string key, string value) { }

	[NullableContext(2)]
	private string GetSpanDescriptionOrDefault(GraphQLRequestContent graphqlInfo, HttpStatusCode statusCode) { }

	protected private virtual void HandleResponse(HttpResponseMessage response, ISpan span, string method, string url) { }

	protected private virtual ISpan ProcessRequest(HttpRequestMessage request, string method, string url) { }

}

