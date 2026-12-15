namespace Epic.OnlineServices.Achievements;

public struct UnlockAchievementsOptions
{
	[CompilerGenerated]
	private ProductUserId <UserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String[] <AchievementIds>k__BackingField; //Field offset: 0x8

	public Utf8String[] AchievementIds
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
	public Utf8String[] get_AchievementIds() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_UserId() { }

	[CompilerGenerated]
	public void set_AchievementIds(Utf8String[] value) { }

	[CompilerGenerated]
	public void set_UserId(ProductUserId value) { }

}

