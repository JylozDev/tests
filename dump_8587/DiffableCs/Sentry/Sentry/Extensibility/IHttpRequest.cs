namespace Sentry.Extensibility;

[NullableContext(2)]
public interface IHttpRequest
{

	public Stream Body
	{
		 get { } //Length: 0
	}

	public Nullable<Int64> ContentLength
	{
		 get { } //Length: 0
	}

	public string ContentType
	{
		 get { } //Length: 0
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 0, 1, 1, 1})]
	public IEnumerable<KeyValuePair`2<String, IEnumerable`1<String>>> Form
	{
		 get { } //Length: 0
	}

	public Stream get_Body() { }

	public Nullable<Int64> get_ContentLength() { }

	public string get_ContentType() { }

	public IEnumerable<KeyValuePair`2<String, IEnumerable`1<String>>> get_Form() { }

}

