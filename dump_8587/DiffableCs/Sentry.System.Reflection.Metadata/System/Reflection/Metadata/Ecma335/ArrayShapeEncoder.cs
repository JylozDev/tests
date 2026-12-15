namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
internal struct ArrayShapeEncoder
{
	[CompilerGenerated]
	private readonly BlobBuilder <Builder>k__BackingField; //Field offset: 0x0

	public BlobBuilder Builder
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public ArrayShapeEncoder(BlobBuilder builder) { }

	[CompilerGenerated]
	public BlobBuilder get_Builder() { }

	[NullableContext(0)]
	public void Shape(int rank, ImmutableArray<Int32> sizes, ImmutableArray<Int32> lowerBounds) { }

}

