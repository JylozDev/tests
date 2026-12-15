namespace Framework.Http.Dto.Response;

[Nullable(0)]
[NullableContext(1)]
public class ForwardTokenResponse : IEquatable<ForwardTokenResponse>
{
	[CompilerGenerated]
	private readonly string <Token>k__BackingField; //Field offset: 0x10

	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	[JsonPropertyName("token")]
	[JsonRequired]
	public string Token
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ForwardTokenResponse(string Token) { }

	[CompilerGenerated]
	protected ForwardTokenResponse(ForwardTokenResponse original) { }

	[CompilerGenerated]
	public override ForwardTokenResponse <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out string Token) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(ForwardTokenResponse other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public string get_Token() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(ForwardTokenResponse left, ForwardTokenResponse right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(ForwardTokenResponse left, ForwardTokenResponse right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Token(string value) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

