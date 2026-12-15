namespace Framework.Http.Dto.Response;

[Nullable(0)]
[NullableContext(1)]
public class LegacyResponse : IEquatable<LegacyResponse>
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
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	public LegacyResponse(string AuthToken) { }

	[CompilerGenerated]
	protected LegacyResponse(LegacyResponse original) { }

	[CompilerGenerated]
	public override LegacyResponse <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out string AuthToken) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(LegacyResponse other) { }

	[CompilerGenerated]
	public string get_AuthToken() { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(LegacyResponse left, LegacyResponse right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(LegacyResponse left, LegacyResponse right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_AuthToken(string value) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

