namespace Epic.OnlineServices.Sanctions;

public struct PlayerSanction
{
	[CompilerGenerated]
	private long <TimePlaced>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String <Action>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private long <TimeExpires>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Utf8String <ReferenceId>k__BackingField; //Field offset: 0x18

	public Utf8String Action
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Utf8String ReferenceId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public long TimeExpires
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public long TimePlaced
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_Action() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_ReferenceId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public long get_TimeExpires() { }

	[CompilerGenerated]
	[IsReadOnly]
	public long get_TimePlaced() { }

	[CompilerGenerated]
	public void set_Action(Utf8String value) { }

	[CompilerGenerated]
	public void set_ReferenceId(Utf8String value) { }

	[CompilerGenerated]
	public void set_TimeExpires(long value) { }

	[CompilerGenerated]
	public void set_TimePlaced(long value) { }

}

