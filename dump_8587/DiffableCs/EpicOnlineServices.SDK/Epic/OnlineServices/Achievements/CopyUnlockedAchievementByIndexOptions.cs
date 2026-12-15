namespace Epic.OnlineServices.Achievements;

public struct CopyUnlockedAchievementByIndexOptions
{
	[CompilerGenerated]
	private ProductUserId <UserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private uint <AchievementIndex>k__BackingField; //Field offset: 0x8

	public uint AchievementIndex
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
	public uint get_AchievementIndex() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_UserId() { }

	[CompilerGenerated]
	public void set_AchievementIndex(uint value) { }

	[CompilerGenerated]
	public void set_UserId(ProductUserId value) { }

}

