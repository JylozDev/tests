namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct CustomAttributeValue
{
	[CompilerGenerated]
	private readonly ImmutableArray<CustomAttributeTypedArgument`1<TType>> <FixedArguments>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly ImmutableArray<CustomAttributeNamedArgument`1<TType>> <NamedArguments>k__BackingField; //Field offset: 0x0

	[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
	public ImmutableArray<CustomAttributeTypedArgument`1<TType>> FixedArguments
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
	public ImmutableArray<CustomAttributeNamedArgument`1<TType>> NamedArguments
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CustomAttributeValue`1(ImmutableArray<CustomAttributeTypedArgument`1<TType>> fixedArguments, ImmutableArray<CustomAttributeNamedArgument`1<TType>> namedArguments) { }

	[CompilerGenerated]
	public ImmutableArray<CustomAttributeTypedArgument`1<TType>> get_FixedArguments() { }

	[CompilerGenerated]
	public ImmutableArray<CustomAttributeNamedArgument`1<TType>> get_NamedArguments() { }

}

