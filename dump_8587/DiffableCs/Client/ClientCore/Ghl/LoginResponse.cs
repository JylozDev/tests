namespace ClientCore.Ghl;

public class LoginResponse : IEquatable<LoginResponse>
{
	[CompilerGenerated]
	private readonly string <AuthToken>k__BackingField; //Field offset: 0x10

	[JsonPropertyName("auth_token")]
	[JsonRequired]
	public string AuthToken
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public LoginResponse(string AuthToken) { }

	[CompilerGenerated]
	protected LoginResponse(LoginResponse original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override LoginResponse <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out string AuthToken) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(LoginResponse other) { }

	[CompilerGenerated]
	public string get_AuthToken() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(LoginResponse left, LoginResponse right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(LoginResponse left, LoginResponse right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_AuthToken(string value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

