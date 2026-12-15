namespace Framework.Http.Dto.Response;

[Nullable(0)]
[NullableContext(1)]
public class LinkResponse : IEquatable<LinkResponse>
{
	[CompilerGenerated]
	private readonly string <KefirId>k__BackingField; //Field offset: 0x10

	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	[JsonPropertyName("kefir_id")]
	[JsonRequired]
	public string KefirId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public LinkResponse(string KefirId) { }

	[CompilerGenerated]
	protected LinkResponse(LinkResponse original) { }

	[CompilerGenerated]
	public override LinkResponse <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out string KefirId) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(LinkResponse other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public string get_KefirId() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(LinkResponse left, LinkResponse right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(LinkResponse left, LinkResponse right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_KefirId(string value) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

