namespace Epic.OnlineServices.Connect;

public struct UserLoginInfo
{
	[CompilerGenerated]
	private Utf8String <DisplayName>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String <NsaIdToken>k__BackingField; //Field offset: 0x8

	public Utf8String DisplayName
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Utf8String NsaIdToken
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_DisplayName() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_NsaIdToken() { }

	[CompilerGenerated]
	public void set_DisplayName(Utf8String value) { }

	[CompilerGenerated]
	public void set_NsaIdToken(Utf8String value) { }

}

