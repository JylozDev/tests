namespace Epic.OnlineServices.Connect;

public struct Credentials
{
	[CompilerGenerated]
	private Utf8String <Token>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private ExternalCredentialType <Type>k__BackingField; //Field offset: 0x8

	public Utf8String Token
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ExternalCredentialType Type
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_Token() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ExternalCredentialType get_Type() { }

	[CompilerGenerated]
	public void set_Token(Utf8String value) { }

	[CompilerGenerated]
	public void set_Type(ExternalCredentialType value) { }

}

