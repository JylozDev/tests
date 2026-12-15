namespace Game.Global.Chat;

public struct ChatMessageContext
{
	internal enum ParseSafety : int
	{
		NoParse = 0,
		Parse = 1,
	}

	[CompilerGenerated]
	private readonly string <Color>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly PaletteColor <BackgroundColor>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly string <Message>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <Author>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <Time>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly ParseSafety <Safety>k__BackingField; //Field offset: 0x28

	public string Author
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public PaletteColor BackgroundColor
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string Color
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string Message
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ParseSafety Safety
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public string Time
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[IsReadOnly]
	public string get_Author() { }

	[CompilerGenerated]
	[IsReadOnly]
	public PaletteColor get_BackgroundColor() { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_Color() { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_Message() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ParseSafety get_Safety() { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_Time() { }

	[CompilerGenerated]
	public void set_Author(string value) { }

	[CompilerGenerated]
	public void set_BackgroundColor(PaletteColor value) { }

	[CompilerGenerated]
	public void set_Color(string value) { }

	[CompilerGenerated]
	public void set_Message(string value) { }

	[CompilerGenerated]
	public void set_Safety(ParseSafety value) { }

	[CompilerGenerated]
	public void set_Time(string value) { }

}

