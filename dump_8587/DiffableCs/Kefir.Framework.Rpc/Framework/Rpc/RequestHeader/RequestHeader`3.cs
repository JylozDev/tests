namespace Framework.Rpc.RequestHeader;

[Nullable(0)]
[NullableContext(1)]
public class RequestHeader : IEquatable<RequestHeader`3<TDestination, TInput, TOutput>>
{
	[CompilerGenerated]
	private readonly byte <Index>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly ISerializer<TInput> <Input>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly ISerializer<TOutput> <Output>k__BackingField; //Field offset: 0x0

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

	public ISerializer<TInput> Input
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ISerializer<TOutput> Output
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public RequestHeader`3(byte Index, ISerializer<TInput> Input, ISerializer<TOutput> Output) { }

	[CompilerGenerated]
	protected RequestHeader`3(RequestHeader<TDestination, TInput, TOutput> original) { }

	[CompilerGenerated]
	public override RequestHeader<TDestination, TInput, TOutput> <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out byte Index, out ISerializer<TInput>& Input, out ISerializer<TOutput>& Output) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public override bool Equals(RequestHeader<TDestination, TInput, TOutput> other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public byte get_Index() { }

	[CompilerGenerated]
	public ISerializer<TInput> get_Input() { }

	[CompilerGenerated]
	public ISerializer<TOutput> get_Output() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	public static bool op_Equality(RequestHeader<TDestination, TInput, TOutput> left, RequestHeader<TDestination, TInput, TOutput> right) { }

	[CompilerGenerated]
	public static bool op_Inequality(RequestHeader<TDestination, TInput, TOutput> left, RequestHeader<TDestination, TInput, TOutput> right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Index(byte value) { }

	[CompilerGenerated]
	public void set_Input(ISerializer<TInput> value) { }

	[CompilerGenerated]
	public void set_Output(ISerializer<TOutput> value) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

