namespace System.Reflection.Metadata;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
internal struct MethodSignature
{
	[CompilerGenerated]
	private readonly SignatureHeader <Header>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly TType <ReturnType>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly int <RequiredParameterCount>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly int <GenericParameterCount>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly ImmutableArray<TType> <ParameterTypes>k__BackingField; //Field offset: 0x0

	public int GenericParameterCount
	{
		[CompilerGenerated]
		 get { } //Length: 67
	}

	public SignatureHeader Header
	{
		[CompilerGenerated]
		 get { } //Length: 64
	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	public ImmutableArray<TType> ParameterTypes
	{
		[CompilerGenerated]
		 get { } //Length: 68
	}

	public int RequiredParameterCount
	{
		[CompilerGenerated]
		 get { } //Length: 67
	}

	public TType ReturnType
	{
		[CompilerGenerated]
		 get { } //Length: 209
	}

	public MethodSignature`1(SignatureHeader header, TType returnType, int requiredParameterCount, int genericParameterCount, ImmutableArray<TType> parameterTypes) { }

	[CompilerGenerated]
	public int get_GenericParameterCount() { }

	[CompilerGenerated]
	public SignatureHeader get_Header() { }

	[CompilerGenerated]
	public ImmutableArray<TType> get_ParameterTypes() { }

	[CompilerGenerated]
	public int get_RequiredParameterCount() { }

	[CompilerGenerated]
	public TType get_ReturnType() { }

}

