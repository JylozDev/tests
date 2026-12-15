namespace Sentry;

internal static class SpanStatusConverter
{

	[NullableContext(1)]
	public static SpanStatus FromException(Exception exception) { }

	public static SpanStatus FromGrpcStatusCode(int code) { }

	public static SpanStatus FromHttpStatusCode(int code) { }

	public static SpanStatus FromHttpStatusCode(HttpStatusCode code) { }

}

