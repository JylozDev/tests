namespace Epic.OnlineServices.Auth;

public struct PinGrantInfo
{
	[CompilerGenerated]
	private Utf8String <UserCode>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String <VerificationURI>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private int <ExpiresIn>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Utf8String <VerificationURIComplete>k__BackingField; //Field offset: 0x18

	public int ExpiresIn
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Utf8String UserCode
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Utf8String VerificationURI
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Utf8String VerificationURIComplete
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[IsReadOnly]
	public int get_ExpiresIn() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_UserCode() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_VerificationURI() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_VerificationURIComplete() { }

	[CompilerGenerated]
	public void set_ExpiresIn(int value) { }

	[CompilerGenerated]
	public void set_UserCode(Utf8String value) { }

	[CompilerGenerated]
	public void set_VerificationURI(Utf8String value) { }

	[CompilerGenerated]
	public void set_VerificationURIComplete(Utf8String value) { }

}

