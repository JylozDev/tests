namespace Game.Global.StreamerMode;

[IsReadOnly]
public struct StreamerSoftwareError
{
	internal enum ErrorType : int
	{
		Fatal = 0,
		Rejected = 1,
	}

	[CompilerGenerated]
	private readonly ErrorType <Type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly string <Message>k__BackingField; //Field offset: 0x8

	public string Message
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ErrorType Type
	{
		[CompilerGenerated]
		 get { } //Length: 3
	}

	public StreamerSoftwareError(ErrorType type, string message) { }

	[CompilerGenerated]
	public string get_Message() { }

	[CompilerGenerated]
	public ErrorType get_Type() { }

}

