namespace Framework.Http.Dto.Response;

[Nullable(0)]
[NullableContext(1)]
public class GuestResponse : IEquatable<GuestResponse>
{
	[CompilerGenerated]
	private readonly string <AuthToken>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <NewUser>k__BackingField; //Field offset: 0x18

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
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	[JsonPropertyName("new_user")]
	[JsonRequired]
	public bool NewUser
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public GuestResponse(string AuthToken, bool NewUser) { }

	[CompilerGenerated]
	protected GuestResponse(GuestResponse original) { }

	[CompilerGenerated]
	public override GuestResponse <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out string AuthToken, out bool NewUser) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(GuestResponse other) { }

	[CompilerGenerated]
	public string get_AuthToken() { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public bool get_NewUser() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(GuestResponse left, GuestResponse right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(GuestResponse left, GuestResponse right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_AuthToken(string value) { }

	[CompilerGenerated]
	public void set_NewUser(bool value) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

