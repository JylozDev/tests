namespace Epic.OnlineServices.Leaderboards;

public struct Definition
{
	[CompilerGenerated]
	private Utf8String <LeaderboardId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String <StatName>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private LeaderboardAggregation <Aggregation>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Nullable<DateTimeOffset> <StartTime>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Nullable<DateTimeOffset> <EndTime>k__BackingField; //Field offset: 0x30

	public LeaderboardAggregation Aggregation
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Nullable<DateTimeOffset> EndTime
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 21
		[CompilerGenerated]
		 set { } //Length: 18
	}

	public Utf8String LeaderboardId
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

	public Utf8String StatName
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[IsReadOnly]
	public LeaderboardAggregation get_Aggregation() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Nullable<DateTimeOffset> get_EndTime() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_LeaderboardId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Nullable<DateTimeOffset> get_StartTime() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_StatName() { }

	[CompilerGenerated]
	public void set_Aggregation(LeaderboardAggregation value) { }

	[CompilerGenerated]
	public void set_EndTime(Nullable<DateTimeOffset> value) { }

	[CompilerGenerated]
	public void set_LeaderboardId(Utf8String value) { }

	[CompilerGenerated]
	public void set_StartTime(Nullable<DateTimeOffset> value) { }

	[CompilerGenerated]
	public void set_StatName(Utf8String value) { }

}

