namespace Epic.OnlineServices.Leaderboards;

public struct CopyLeaderboardUserScoreByUserIdOptions
{
	[CompilerGenerated]
	private ProductUserId <UserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String <StatName>k__BackingField; //Field offset: 0x8

	public Utf8String StatName
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ProductUserId UserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_StatName() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_UserId() { }

	[CompilerGenerated]
	public void set_StatName(Utf8String value) { }

	[CompilerGenerated]
	public void set_UserId(ProductUserId value) { }

}

