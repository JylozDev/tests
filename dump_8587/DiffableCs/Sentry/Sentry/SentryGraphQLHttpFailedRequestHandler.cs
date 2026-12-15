namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
internal class SentryGraphQLHttpFailedRequestHandler : SentryFailedRequestHandler
{
	internal const string MechanismType = "GraphqlInstrumentation"; //Field offset: 0x0
	private readonly IHub _hub; //Field offset: 0x20
	private readonly SentryOptions _options; //Field offset: 0x28
	private readonly SentryHttpFailedRequestHandler _httpFailedRequestHandler; //Field offset: 0x30

	internal SentryGraphQLHttpFailedRequestHandler(IHub hub, SentryOptions options) { }

	protected private virtual void DoEnsureSuccessfulResponse(HttpRequestMessage request, HttpResponseMessage response) { }

}

