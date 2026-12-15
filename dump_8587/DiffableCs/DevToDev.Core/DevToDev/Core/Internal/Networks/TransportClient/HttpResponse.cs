namespace DevToDev.Core.Internal.Networks.TransportClient;

internal class HttpResponse
{
	[CompilerGenerated]
	private readonly int <StatusCode>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <ReasonPhrase>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <ContentAsString>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Byte[] <ContentAsBytes>k__BackingField; //Field offset: 0x28

	public Byte[] ContentAsBytes
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string ContentAsString
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string ReasonPhrase
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int StatusCode
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public HttpResponse(int statusCode, string reasonPhrase, string contentAsString, Byte[] contentAsBytes) { }

	[CompilerGenerated]
	public Byte[] get_ContentAsBytes() { }

	[CompilerGenerated]
	public string get_ContentAsString() { }

	[CompilerGenerated]
	public string get_ReasonPhrase() { }

	[CompilerGenerated]
	public int get_StatusCode() { }

}

