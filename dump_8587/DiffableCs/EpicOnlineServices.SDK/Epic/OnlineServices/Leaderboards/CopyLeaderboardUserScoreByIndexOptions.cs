namespace Epic.OnlineServices.Leaderboards;

public struct CopyLeaderboardUserScoreByIndexOptions
{
	[CompilerGenerated]
	private uint <LeaderboardUserScoreIndex>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String <StatName>k__BackingField; //Field offset: 0x8

	public uint LeaderboardUserScoreIndex
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 3
		[CompilerGenerated]
		 set { } //Length: 3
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
	public uint get_LeaderboardUserScoreIndex() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_StatName() { }

	[CompilerGenerated]
	public void set_LeaderboardUserScoreIndex(uint value) { }

	[CompilerGenerated]
	public void set_StatName(Utf8String value) { }

}

