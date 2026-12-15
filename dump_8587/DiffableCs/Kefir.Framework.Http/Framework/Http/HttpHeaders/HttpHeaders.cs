namespace Framework.Http.HttpHeaders;

[Nullable(0)]
[NullableContext(1)]
public class HttpHeaders : IHttpHeaders
{
	private readonly HttpResponseHeaders _headers; //Field offset: 0x10
	private readonly HttpContentHeaders _contentHeaders; //Field offset: 0x18

	public HttpHeaders(HttpResponseHeaders headers, HttpContentHeaders contentHeaders) { }

	public override bool TryGetValues(string name, out IEnumerable<String>& values) { }

}

