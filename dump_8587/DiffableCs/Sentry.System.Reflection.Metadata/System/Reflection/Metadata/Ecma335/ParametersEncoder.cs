namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
internal struct ParametersEncoder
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

	public ParametersEncoder(BlobBuilder builder, bool hasVarArgs = false) { }

	public ParameterTypeEncoder AddParameter() { }

	[CompilerGenerated]
	public BlobBuilder get_Builder() { }

	[CompilerGenerated]
	public bool get_HasVarArgs() { }

	public ParametersEncoder StartVarArgs() { }

}

