namespace Framework.Http.HttpHeaders;

[NullableContext(1)]
public interface IHttpHeaders
{

	public bool TryGetValues(string name, out IEnumerable<String>& values) { }

}

