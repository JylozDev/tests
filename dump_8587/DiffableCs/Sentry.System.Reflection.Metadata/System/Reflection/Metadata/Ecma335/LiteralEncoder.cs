namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
internal struct LiteralEncoder
{
	[CompilerGenerated]
	private readonly BlobBuilder <Builder>k__BackingField; //Field offset: 0x0

	public BlobBuilder Builder
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public LiteralEncoder(BlobBuilder builder) { }

	[CompilerGenerated]
	public BlobBuilder get_Builder() { }

	public ScalarEncoder Scalar() { }

	public void TaggedScalar(out CustomAttributeElementTypeEncoder type, out ScalarEncoder scalar) { }

	public void TaggedScalar(Action<CustomAttributeElementTypeEncoder> type, Action<ScalarEncoder> scalar) { }

	public void TaggedVector(out CustomAttributeArrayTypeEncoder arrayType, out VectorEncoder vector) { }

	public void TaggedVector(Action<CustomAttributeArrayTypeEncoder> arrayType, Action<VectorEncoder> vector) { }

	public VectorEncoder Vector() { }

}

