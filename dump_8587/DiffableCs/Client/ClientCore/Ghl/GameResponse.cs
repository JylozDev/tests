namespace ClientCore.Ghl;

public class GameResponse : IEquatable<GameResponse>
{
	[CompilerGenerated]
	private readonly string <Uid>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <Token>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <Host>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly ushort <Port>k__BackingField; //Field offset: 0x28

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	[JsonPropertyName("host")]
	[JsonRequired]
	public string Host
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[JsonPropertyName("port")]
	[JsonRequired]
	public ushort Port
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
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

	[JsonPropertyName("uid")]
	[JsonRequired]
	public string Uid
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public GameResponse(string Uid, string Token, string Host, ushort Port) { }

	[CompilerGenerated]
	protected GameResponse(GameResponse original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override GameResponse <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out string Uid, out string Token, out string Host, out ushort Port) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(GameResponse other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public string get_Host() { }

	[CompilerGenerated]
	public ushort get_Port() { }

	[CompilerGenerated]
	public string get_Token() { }

	[CompilerGenerated]
	public string get_Uid() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(GameResponse left, GameResponse right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(GameResponse left, GameResponse right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Host(string value) { }

	[CompilerGenerated]
	public void set_Port(ushort value) { }

	[CompilerGenerated]
	public void set_Token(string value) { }

	[CompilerGenerated]
	public void set_Uid(string value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

