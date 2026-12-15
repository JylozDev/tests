namespace System;

[AttributeUsage(6140, Inherited = False)]
internal sealed class ObsoleteAttribute : Attribute
{
	[CompilerGenerated]
	private readonly string <Message>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <IsError>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <DiagnosticId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <UrlFormat>k__BackingField; //Field offset: 0x28

	public string DiagnosticId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool IsError
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string Message
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string UrlFormat
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ObsoleteAttribute() { }

	public ObsoleteAttribute(string message) { }

	public ObsoleteAttribute(string message, bool error) { }

	[CompilerGenerated]
	public string get_DiagnosticId() { }

	[CompilerGenerated]
	public bool get_IsError() { }

	[CompilerGenerated]
	public string get_Message() { }

	[CompilerGenerated]
	public string get_UrlFormat() { }

	[CompilerGenerated]
	public void set_DiagnosticId(string value) { }

	[CompilerGenerated]
	public void set_UrlFormat(string value) { }

}

