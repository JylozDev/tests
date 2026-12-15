namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
internal struct CustomAttributeElementTypeEncoder
{
	[CompilerGenerated]
	private readonly BlobBuilder <Builder>k__BackingField; //Field offset: 0x0

	public BlobBuilder Builder
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public CustomAttributeElementTypeEncoder(BlobBuilder builder) { }

	public void Boolean() { }

	public void Byte() { }

	public void Char() { }

	public void Double() { }

	public void Enum(string enumTypeName) { }

	[CompilerGenerated]
	public BlobBuilder get_Builder() { }

	public void Int16() { }

	public void Int32() { }

	public void Int64() { }

	public void PrimitiveType(PrimitiveSerializationTypeCode type) { }

	public void SByte() { }

	public void Single() { }

	public void String() { }

	public void SystemType() { }

	public void UInt16() { }

	public void UInt32() { }

	public void UInt64() { }

	private void WriteTypeCode(SerializationTypeCode value) { }

}

