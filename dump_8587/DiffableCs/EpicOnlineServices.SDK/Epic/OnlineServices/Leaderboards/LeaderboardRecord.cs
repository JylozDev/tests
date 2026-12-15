namespace Epic.OnlineServices.Leaderboards;

public struct LeaderboardRecord
{
	[CompilerGenerated]
	private ProductUserId <UserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private uint <Rank>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private int <Score>k__BackingField; //Field offset: 0xC
	[CompilerGenerated]
	private Utf8String <UserDisplayName>k__BackingField; //Field offset: 0x10

	public uint Rank
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int Score
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Utf8String UserDisplayName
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
	public uint get_Rank() { }

	[CompilerGenerated]
	[IsReadOnly]
	public int get_Score() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_UserDisplayName() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_UserId() { }

	[CompilerGenerated]
	public void set_Rank(uint value) { }

	[CompilerGenerated]
	public void set_Score(int value) { }

	[CompilerGenerated]
	public void set_UserDisplayName(Utf8String value) { }

	[CompilerGenerated]
	public void set_UserId(ProductUserId value) { }

}

