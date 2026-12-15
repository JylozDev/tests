namespace Epic.OnlineServices.Leaderboards;

public struct LeaderboardUserScore
{
	[CompilerGenerated]
	private ProductUserId <UserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private int <Score>k__BackingField; //Field offset: 0x8

	public int Score
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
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
	public int get_Score() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_UserId() { }

	[CompilerGenerated]
	public void set_Score(int value) { }

	[CompilerGenerated]
	public void set_UserId(ProductUserId value) { }

}

