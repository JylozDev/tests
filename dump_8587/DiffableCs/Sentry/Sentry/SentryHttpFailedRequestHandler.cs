namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
internal class SentryHttpFailedRequestHandler : SentryFailedRequestHandler
{
	public const string MechanismType = "SentryHttpFailedRequestHandler"; //Field offset: 0x0

	internal SentryHttpFailedRequestHandler(IHub hub, SentryOptions options) { }

	protected private virtual void DoEnsureSuccessfulResponse(HttpRequestMessage request, HttpResponseMessage response) { }

}

