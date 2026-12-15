namespace Epic.OnlineServices.Leaderboards;

public struct QueryLeaderboardDefinitionsOptions
{
	[CompilerGenerated]
	private Nullable<DateTimeOffset> <StartTime>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Nullable<DateTimeOffset> <EndTime>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private ProductUserId <LocalUserId>k__BackingField; //Field offset: 0x30

	public Nullable<DateTimeOffset> EndTime
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 21
		[CompilerGenerated]
		 set { } //Length: 18
	}

	public ProductUserId LocalUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Nullable<DateTimeOffset> StartTime
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 20
		[CompilerGenerated]
		 set { } //Length: 17
	}

	[CompilerGenerated]
	[IsReadOnly]
	public Nullable<DateTimeOffset> get_EndTime() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_LocalUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Nullable<DateTimeOffset> get_StartTime() { }

	[CompilerGenerated]
	public void set_EndTime(Nullable<DateTimeOffset> value) { }

	[CompilerGenerated]
	public void set_LocalUserId(ProductUserId value) { }

	[CompilerGenerated]
	public void set_StartTime(Nullable<DateTimeOffset> value) { }

}

