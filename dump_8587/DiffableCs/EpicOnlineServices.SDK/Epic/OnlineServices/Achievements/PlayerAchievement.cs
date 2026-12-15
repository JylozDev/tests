namespace Epic.OnlineServices.Achievements;

public struct PlayerAchievement
{
	[CompilerGenerated]
	private Utf8String <AchievementId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private double <Progress>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private Nullable<DateTimeOffset> <UnlockTime>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private PlayerStatInfo[] <StatInfo>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private Utf8String <DisplayName>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private Utf8String <Description>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private Utf8String <IconURL>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private Utf8String <FlavorText>k__BackingField; //Field offset: 0x48

	public Utf8String AchievementId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Utf8String Description
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Utf8String DisplayName
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Utf8String FlavorText
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Utf8String IconURL
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public double Progress
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public PlayerStatInfo[] StatInfo
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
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
	public Utf8String get_Description() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_DisplayName() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_FlavorText() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_IconURL() { }

	[CompilerGenerated]
	[IsReadOnly]
	public double get_Progress() { }

	[CompilerGenerated]
	[IsReadOnly]
	public PlayerStatInfo[] get_StatInfo() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Nullable<DateTimeOffset> get_UnlockTime() { }

	[CompilerGenerated]
	public void set_AchievementId(Utf8String value) { }

	[CompilerGenerated]
	public void set_Description(Utf8String value) { }

	[CompilerGenerated]
	public void set_DisplayName(Utf8String value) { }

	[CompilerGenerated]
	public void set_FlavorText(Utf8String value) { }

	[CompilerGenerated]
	public void set_IconURL(Utf8String value) { }

	[CompilerGenerated]
	public void set_Progress(double value) { }

	[CompilerGenerated]
	public void set_StatInfo(PlayerStatInfo[] value) { }

	[CompilerGenerated]
	public void set_UnlockTime(Nullable<DateTimeOffset> value) { }

}

