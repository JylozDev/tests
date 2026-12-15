namespace ClientCore.SteamOps.Responses;

public class DetailErrorResponse : IEquatable<DetailErrorResponse>
{
	[CompilerGenerated]
	private readonly string <Message>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <Slug>k__BackingField; //Field offset: 0x18

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	[JsonPropertyName("message")]
	public string Message
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[JsonPropertyName("slug")]
	public string Slug
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public DetailErrorResponse(string Message, string Slug) { }

	[CompilerGenerated]
	protected DetailErrorResponse(DetailErrorResponse original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override DetailErrorResponse <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out string Message, out string Slug) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(DetailErrorResponse other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public string get_Message() { }

	[CompilerGenerated]
	public string get_Slug() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(DetailErrorResponse left, DetailErrorResponse right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(DetailErrorResponse left, DetailErrorResponse right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Message(string value) { }

	[CompilerGenerated]
	public void set_Slug(string value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

