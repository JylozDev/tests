namespace Epic.OnlineServices.Achievements;

public struct QueryDefinitionsOptions
{
	[CompilerGenerated]
	private ProductUserId <LocalUserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private EpicAccountId <EpicUserId_DEPRECATED>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private Utf8String[] <HiddenAchievementIds_DEPRECATED>k__BackingField; //Field offset: 0x10

	public EpicAccountId EpicUserId_DEPRECATED
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Utf8String[] HiddenAchievementIds_DEPRECATED
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ProductUserId LocalUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[CompilerGenerated]
	[IsReadOnly]
	public EpicAccountId get_EpicUserId_DEPRECATED() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String[] get_HiddenAchievementIds_DEPRECATED() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ProductUserId get_LocalUserId() { }

	[CompilerGenerated]
	public void set_EpicUserId_DEPRECATED(EpicAccountId value) { }

	[CompilerGenerated]
	public void set_HiddenAchievementIds_DEPRECATED(Utf8String[] value) { }

	[CompilerGenerated]
	public void set_LocalUserId(ProductUserId value) { }

}

