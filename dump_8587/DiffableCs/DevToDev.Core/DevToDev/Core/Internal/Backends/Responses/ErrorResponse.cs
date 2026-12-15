namespace DevToDev.Core.Internal.Backends.Responses;

internal class ErrorResponse : BaseResponse
{
	[CompilerGenerated]
	private ErrorJson <Data>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <StringContent>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private Exception <ParsingException>k__BackingField; //Field offset: 0x30

	public ErrorJson Data
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Exception ParsingException
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string StringContent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ErrorResponse() { }

	[CompilerGenerated]
	public ErrorJson get_Data() { }

	[CompilerGenerated]
	public Exception get_ParsingException() { }

	[CompilerGenerated]
	public string get_StringContent() { }

	[CompilerGenerated]
	public void set_Data(ErrorJson value) { }

	[CompilerGenerated]
	public void set_ParsingException(Exception value) { }

	[CompilerGenerated]
	public void set_StringContent(string value) { }

}

