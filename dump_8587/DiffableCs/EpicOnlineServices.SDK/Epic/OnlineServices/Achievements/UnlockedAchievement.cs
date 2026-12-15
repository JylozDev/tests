namespace Epic.OnlineServices.Achievements;

public struct UnlockedAchievement
{
	[CompilerGenerated]
	private Utf8String <AchievementId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Nullable<DateTimeOffset> <UnlockTime>k__BackingField; //Field offset: 0x8

	public Utf8String AchievementId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<DateTimeOffset> UnlockTime
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 21
		[CompilerGenerated]
		 set { } //Length: 18
	}

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_AchievementId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Nullable<DateTimeOffset> get_UnlockTime() { }

	[CompilerGenerated]
	public void set_AchievementId(Utf8String value) { }

	[CompilerGenerated]
	public void set_UnlockTime(Nullable<DateTimeOffset> value) { }

}

