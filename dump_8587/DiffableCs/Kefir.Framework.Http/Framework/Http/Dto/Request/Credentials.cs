namespace Framework.Http.Dto.Request;

[Nullable(0)]
[NullableContext(1)]
public class Credentials : IEquatable<Credentials>
{
	[CompilerGenerated]
	private readonly string <Jwt>k__BackingField; //Field offset: 0x10

	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	[JsonPropertyName("jwt")]
	[JsonRequired]
	public string Jwt
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Credentials(string Jwt) { }

	[CompilerGenerated]
	protected Credentials(Credentials original) { }

	[CompilerGenerated]
	public override Credentials <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out string Jwt) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(Credentials other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public string get_Jwt() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(Credentials left, Credentials right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(Credentials left, Credentials right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Jwt(string value) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

