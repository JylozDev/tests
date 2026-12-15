namespace Framework.Http.Extensions;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class HttpTransportExtensions
{
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1})]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Key", "Value"})]
	private static readonly ValueTuple<String, String>[] _jsonHeaders; //Field offset: 0x0

	private static HttpTransportExtensions() { }

	private static Uri AppendQuery(UriBuilder builder, ValueTuple<String, String>[] query) { }

	private static Uri CreateUri(string url, string path, ValueTuple<String, String>[] query) { }

	private static Uri CreateUri(string url, ValueTuple<String, String>[] query) { }

	[Extension]
	public static IAwaiter<IEither`2<String, HttpResponse>> Send(IHttpTransport transport, HttpMethod method, string url, ValueTuple<String, String>[] query) { }

	[Extension]
	public static IAwaiter<IEither`2<String, HttpResponse>> Send(IHttpTransport transport, HttpMethod method, string url, string path, ValueTuple<String, String>[] query) { }

	[Extension]
	public static IAwaiter<IEither`2<String, HttpResponse>> Send(IHttpTransport transport, HttpMethod method, string url, string path, ValueTuple<String, String>[] query, TBody body, JsonTypeInfo<TBody> bodyTypeInfo) { }

}

