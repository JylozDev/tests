namespace DevToDev.Core.Internal.Backends.Responses.Config;

internal sealed class ErrorConfig : BaseConfig
{
	[CompilerGenerated]
	private readonly string <Json>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <Error>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <StatusCode>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly string <StatusCodeDescription>k__BackingField; //Field offset: 0x28

	public string Error
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string Json
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int StatusCode
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public string StatusCodeDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ErrorConfig(string json, string error, int statusCode, string statusCodeDescription) { }

	[CompilerGenerated]
	public string get_Error() { }

	[CompilerGenerated]
	public string get_Json() { }

	[CompilerGenerated]
	public int get_StatusCode() { }

	[CompilerGenerated]
	public string get_StatusCodeDescription() { }

}

