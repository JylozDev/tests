namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
internal struct CustomModifiersEncoder
{
	[CompilerGenerated]
	private readonly BlobBuilder <Builder>k__BackingField; //Field offset: 0x0

	public BlobBuilder Builder
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public CustomModifiersEncoder(BlobBuilder builder) { }

	public CustomModifiersEncoder AddModifier(EntityHandle type, bool isOptional) { }

	[CompilerGenerated]
	public BlobBuilder get_Builder() { }

}

