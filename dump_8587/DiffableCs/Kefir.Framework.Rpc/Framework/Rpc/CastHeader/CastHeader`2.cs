namespace Framework.Rpc.CastHeader;

[Nullable(0)]
[NullableContext(1)]
public class CastHeader : IEquatable<CastHeader`2<TDestination, TInput>>
{
	[CompilerGenerated]
	private readonly byte <Index>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly ISerializer<TInput> <Serializer>k__BackingField; //Field offset: 0x0

	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 57
	}

	public byte Index
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ISerializer<TInput> Serializer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public CastHeader`2(byte Index, ISerializer<TInput> Serializer) { }

	[CompilerGenerated]
	protected CastHeader`2(CastHeader<TDestination, TInput> original) { }

	[CompilerGenerated]
	public override CastHeader<TDestination, TInput> <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out byte Index, out ISerializer<TInput>& Serializer) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public override bool Equals(CastHeader<TDestination, TInput> other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public byte get_Index() { }

	[CompilerGenerated]
	public ISerializer<TInput> get_Serializer() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	public static bool op_Equality(CastHeader<TDestination, TInput> left, CastHeader<TDestination, TInput> right) { }

	[CompilerGenerated]
	public static bool op_Inequality(CastHeader<TDestination, TInput> left, CastHeader<TDestination, TInput> right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Index(byte value) { }

	[CompilerGenerated]
	public void set_Serializer(ISerializer<TInput> value) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

