namespace DevToDev.Core.Internal.Networks.TransportClient;

internal sealed class HttpRequest : IDisposable
{
	[CompilerGenerated]
	private Uri <RequestUri>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private HttpMethod <Method>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Dictionary<String, String> <Headers>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private Byte[] <Content>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <ContentType>k__BackingField; //Field offset: 0x30
	private bool disposed; //Field offset: 0x38

	public Byte[] Content
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string ContentType
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Dictionary<String, String> Headers
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public HttpMethod Method
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Uri RequestUri
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	internal HttpRequest(HttpMethod method, Uri uri) { }

	public override void Dispose() { }

	private void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	[CompilerGenerated]
	public Byte[] get_Content() { }

	[CompilerGenerated]
	public string get_ContentType() { }

	[CompilerGenerated]
	public Dictionary<String, String> get_Headers() { }

	[CompilerGenerated]
	public HttpMethod get_Method() { }

	[CompilerGenerated]
	public Uri get_RequestUri() { }

	[CompilerGenerated]
	public void set_Content(Byte[] value) { }

	[CompilerGenerated]
	public void set_ContentType(string value) { }

	[CompilerGenerated]
	public void set_Headers(Dictionary<String, String> value) { }

	[CompilerGenerated]
	public void set_Method(HttpMethod value) { }

	[CompilerGenerated]
	public void set_RequestUri(Uri value) { }

}

