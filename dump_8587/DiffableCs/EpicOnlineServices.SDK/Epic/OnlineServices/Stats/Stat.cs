namespace Epic.OnlineServices.Stats;

public struct Stat
{
	[CompilerGenerated]
	private Utf8String <Name>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Nullable<DateTimeOffset> <StartTime>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private Nullable<DateTimeOffset> <EndTime>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private int <Value>k__BackingField; //Field offset: 0x38

	public Nullable<DateTimeOffset> EndTime
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 21
		[CompilerGenerated]
		 set { } //Length: 18
	}

	public Utf8String Name
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<DateTimeOffset> StartTime
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 21
		[CompilerGenerated]
		 set { } //Length: 18
	}

	public int Value
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[CompilerGenerated]
	[IsReadOnly]
	public Nullable<DateTimeOffset> get_EndTime() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_Name() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Nullable<DateTimeOffset> get_StartTime() { }

	[CompilerGenerated]
	[IsReadOnly]
	public int get_Value() { }

	[CompilerGenerated]
	public void set_EndTime(Nullable<DateTimeOffset> value) { }

	[CompilerGenerated]
	public void set_Name(Utf8String value) { }

	[CompilerGenerated]
	public void set_StartTime(Nullable<DateTimeOffset> value) { }

	[CompilerGenerated]
	public void set_Value(int value) { }

}

