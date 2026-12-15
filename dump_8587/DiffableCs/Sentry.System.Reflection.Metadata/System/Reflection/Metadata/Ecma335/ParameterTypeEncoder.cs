namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
internal struct ParameterTypeEncoder
{
	[CompilerGenerated]
	private readonly BlobBuilder <Builder>k__BackingField; //Field offset: 0x0

	public BlobBuilder Builder
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public ParameterTypeEncoder(BlobBuilder builder) { }

	public CustomModifiersEncoder CustomModifiers() { }

	[CompilerGenerated]
	public BlobBuilder get_Builder() { }

	public SignatureTypeEncoder Type(bool isByRef = false) { }

	public void TypedReference() { }

}

