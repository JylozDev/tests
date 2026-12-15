namespace DevToDev.Core.Internal.Backends.Responses;

internal abstract class BaseResponse
{
	[CompilerGenerated]
	private int <StatusCode>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <StatusCodeDescription>k__BackingField; //Field offset: 0x18

	public int StatusCode
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public string StatusCodeDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	protected BaseResponse() { }

	[CompilerGenerated]
	public int get_StatusCode() { }

	[CompilerGenerated]
	public string get_StatusCodeDescription() { }

	[CompilerGenerated]
	public void set_StatusCode(int value) { }

	[CompilerGenerated]
	public void set_StatusCodeDescription(string value) { }

}

