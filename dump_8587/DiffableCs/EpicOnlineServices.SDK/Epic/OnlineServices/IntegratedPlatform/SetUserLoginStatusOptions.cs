namespace Epic.OnlineServices.IntegratedPlatform;

public struct SetUserLoginStatusOptions
{
	[CompilerGenerated]
	private Utf8String <PlatformType>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String <LocalPlatformUserId>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private LoginStatus <CurrentLoginStatus>k__BackingField; //Field offset: 0x10

	public LoginStatus CurrentLoginStatus
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Utf8String LocalPlatformUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Utf8String PlatformType
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[CompilerGenerated]
	[IsReadOnly]
	public LoginStatus get_CurrentLoginStatus() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_LocalPlatformUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_PlatformType() { }

	[CompilerGenerated]
	public void set_CurrentLoginStatus(LoginStatus value) { }

	[CompilerGenerated]
	public void set_LocalPlatformUserId(Utf8String value) { }

	[CompilerGenerated]
	public void set_PlatformType(Utf8String value) { }

}

