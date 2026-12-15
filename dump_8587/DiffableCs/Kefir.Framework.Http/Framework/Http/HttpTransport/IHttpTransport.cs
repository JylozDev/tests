namespace Framework.Http.HttpTransport;

[NullableContext(1)]
public interface IHttpTransport
{

	public IAwaiter<IEither`2<String, HttpResponse>> Send(HttpMethod method, Uri uri) { }

	public IAwaiter<IEither`2<String, HttpResponse>> Send(HttpMethod method, Uri uri, ValueTuple<String, String>[] headers) { }

	public IAwaiter<IEither`2<String, HttpResponse>> Send(HttpMethod method, Uri uri, ValueTuple<String, String>[] headers, Byte[] content) { }

}

