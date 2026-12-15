namespace Epic.OnlineServices.Auth;

public struct Credentials
{
	[CompilerGenerated]
	private Utf8String <Id>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Utf8String <Token>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private LoginCredentialType <Type>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private IntPtr <SystemAuthCredentialsOptions>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private ExternalCredentialType <ExternalType>k__BackingField; //Field offset: 0x20

	public ExternalCredentialType ExternalType
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Utf8String Id
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public IntPtr SystemAuthCredentialsOptions
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public Utf8String Token
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public LoginCredentialType Type
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[CompilerGenerated]
	[IsReadOnly]
	public ExternalCredentialType get_ExternalType() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_Id() { }

	[CompilerGenerated]
	[IsReadOnly]
	public IntPtr get_SystemAuthCredentialsOptions() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_Token() { }

	[CompilerGenerated]
	[IsReadOnly]
	public LoginCredentialType get_Type() { }

	[CompilerGenerated]
	public void set_ExternalType(ExternalCredentialType value) { }

	[CompilerGenerated]
	public void set_Id(Utf8String value) { }

	[CompilerGenerated]
	public void set_SystemAuthCredentialsOptions(IntPtr value) { }

	[CompilerGenerated]
	public void set_Token(Utf8String value) { }

	[CompilerGenerated]
	public void set_Type(LoginCredentialType value) { }

}

