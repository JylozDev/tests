namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
internal struct MethodSignatureEncoder
{
	[CompilerGenerated]
	private readonly BlobBuilder <Builder>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly bool <HasVarArgs>k__BackingField; //Field offset: 0x8

	public BlobBuilder Builder
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public bool HasVarArgs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MethodSignatureEncoder(BlobBuilder builder, bool hasVarArgs) { }

	[CompilerGenerated]
	public BlobBuilder get_Builder() { }

	[CompilerGenerated]
	public bool get_HasVarArgs() { }

	public void Parameters(int parameterCount, out ReturnTypeEncoder returnType, out ParametersEncoder parameters) { }

	public void Parameters(int parameterCount, Action<ReturnTypeEncoder> returnType, Action<ParametersEncoder> parameters) { }

}

