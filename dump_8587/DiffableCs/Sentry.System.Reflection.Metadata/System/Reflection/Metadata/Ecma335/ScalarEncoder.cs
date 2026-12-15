namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
internal struct ScalarEncoder
{
	[CompilerGenerated]
	private readonly BlobBuilder <Builder>k__BackingField; //Field offset: 0x0

	public BlobBuilder Builder
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public ScalarEncoder(BlobBuilder builder) { }

	[NullableContext(2)]
	public void Constant(object value) { }

	[CompilerGenerated]
	public BlobBuilder get_Builder() { }

	public void NullArray() { }

	private void String(string value) { }

	[NullableContext(2)]
	public void SystemType(string serializedTypeName) { }

}

