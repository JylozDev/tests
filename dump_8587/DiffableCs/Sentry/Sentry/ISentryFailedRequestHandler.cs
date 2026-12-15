namespace Sentry;

[NullableContext(1)]
internal interface ISentryFailedRequestHandler
{

	public void HandleResponse(HttpResponseMessage response) { }

}

