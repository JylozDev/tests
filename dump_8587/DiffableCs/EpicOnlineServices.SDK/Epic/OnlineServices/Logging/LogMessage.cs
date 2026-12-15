namespace Epic.OnlineServices.Logging;

public struct LogMessage
{
	[CompilerGenerated]
	private Utf8String <Category>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String <Message>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private LogLevel <Level>k__BackingField; //Field offset: 0x10

	public Utf8String Category
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public LogLevel Level
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Utf8String Message
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_Category() { }

	[CompilerGenerated]
	[IsReadOnly]
	public LogLevel get_Level() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_Message() { }

	[CompilerGenerated]
	public void set_Category(Utf8String value) { }

	[CompilerGenerated]
	public void set_Level(LogLevel value) { }

	[CompilerGenerated]
	public void set_Message(Utf8String value) { }

}

