namespace Epic.OnlineServices.UserInfo;

public struct CopyBestDisplayNameWithPlatformOptions
{
	[CompilerGenerated]
	private EpicAccountId <LocalUserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private EpicAccountId <TargetUserId>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private uint <TargetPlatformType>k__BackingField; //Field offset: 0x10

	public EpicAccountId LocalUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public uint TargetPlatformType
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public EpicAccountId TargetUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[IsReadOnly]
	public EpicAccountId get_LocalUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_TargetPlatformType() { }

	[CompilerGenerated]
	[IsReadOnly]
	public EpicAccountId get_TargetUserId() { }

	[CompilerGenerated]
	public void set_LocalUserId(EpicAccountId value) { }

	[CompilerGenerated]
	public void set_TargetPlatformType(uint value) { }

	[CompilerGenerated]
	public void set_TargetUserId(EpicAccountId value) { }

}

