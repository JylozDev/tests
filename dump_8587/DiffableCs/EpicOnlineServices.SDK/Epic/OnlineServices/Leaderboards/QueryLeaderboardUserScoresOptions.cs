namespace Epic.OnlineServices.Leaderboards;

public struct QueryLeaderboardUserScoresOptions
{
	[CompilerGenerated]
	private ProductUserId[] <UserIds>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private UserScoresQueryStatInfo[] <StatInfo>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private Nullable<DateTimeOffset> <StartTime>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Nullable<DateTimeOffset> <EndTime>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private ProductUserId <LocalUserId>k__BackingField; //Field offset: 0x40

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
		 get { } //Length: 21
		[CompilerGenerated]
		 set { } //Length: 18
	}

	public UserScoresQueryStatInfo[] StatInfo
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ProductUserId[] UserIds
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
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
	[IsReadOnly]
	public UserScoresQueryStatInfo[] get_StatInfo() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId[] get_UserIds() { }

	[CompilerGenerated]
	public void set_EndTime(Nullable<DateTimeOffset> value) { }

	[CompilerGenerated]
	public void set_LocalUserId(ProductUserId value) { }

	[CompilerGenerated]
	public void set_StartTime(Nullable<DateTimeOffset> value) { }

	[CompilerGenerated]
	public void set_StatInfo(UserScoresQueryStatInfo[] value) { }

	[CompilerGenerated]
	public void set_UserIds(ProductUserId[] value) { }

}

