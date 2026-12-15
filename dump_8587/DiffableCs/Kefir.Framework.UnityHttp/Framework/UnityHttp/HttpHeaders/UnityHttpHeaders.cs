namespace Framework.UnityHttp.HttpHeaders;

[Nullable(0)]
[NullableContext(1)]
public class UnityHttpHeaders : IHttpHeaders
{
	private readonly IReadOnlyDictionary<String, String> _headers; //Field offset: 0x10

	public UnityHttpHeaders(IReadOnlyDictionary<String, String> headers) { }

	public override bool TryGetValues(string name, out IEnumerable<String>& values) { }

}

