namespace DevToDev.Core.Internal.Networks;

public sealed class Response
{
	[CompilerGenerated]
	private readonly ResponseStatusCode <StatusCode>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <StatusCodeValue>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly string <StatusCodeDescription>k__BackingField; //Field offset: 0x18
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

	public ResponseStatusCode StatusCode
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public string StatusCodeDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int StatusCodeValue
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public Response(int statusCode, string statusCodeDescription, string contentAsString, Byte[] contentAsBytes) { }

	[CompilerGenerated]
	public Byte[] get_ContentAsBytes() { }

	[CompilerGenerated]
	public string get_ContentAsString() { }

	[CompilerGenerated]
	public ResponseStatusCode get_StatusCode() { }

	[CompilerGenerated]
	public string get_StatusCodeDescription() { }

	[CompilerGenerated]
	public int get_StatusCodeValue() { }

}

