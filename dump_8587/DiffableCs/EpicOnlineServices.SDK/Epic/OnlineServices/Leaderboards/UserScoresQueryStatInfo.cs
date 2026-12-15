namespace Epic.OnlineServices.Leaderboards;

public struct UserScoresQueryStatInfo
{
	[CompilerGenerated]
	private Utf8String <StatName>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private LeaderboardAggregation <Aggregation>k__BackingField; //Field offset: 0x8

	public LeaderboardAggregation Aggregation
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Utf8String StatName
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[CompilerGenerated]
	[IsReadOnly]
	public LeaderboardAggregation get_Aggregation() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_StatName() { }

	[CompilerGenerated]
	public void set_Aggregation(LeaderboardAggregation value) { }

	[CompilerGenerated]
	public void set_StatName(Utf8String value) { }

}

