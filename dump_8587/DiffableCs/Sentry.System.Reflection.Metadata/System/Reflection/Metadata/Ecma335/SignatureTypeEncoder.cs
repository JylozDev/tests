namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
internal struct SignatureTypeEncoder
{
	[CompilerGenerated]
	private readonly BlobBuilder <Builder>k__BackingField; //Field offset: 0x0

	public BlobBuilder Builder
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public SignatureTypeEncoder(BlobBuilder builder) { }

	public void Array(Action<SignatureTypeEncoder> elementType, Action<ArrayShapeEncoder> arrayShape) { }

	public void Array(out SignatureTypeEncoder elementType, out ArrayShapeEncoder arrayShape) { }

	public void Boolean() { }

	public void Byte() { }

	public void Char() { }

	private void ClassOrValue(bool isValueType) { }

	public CustomModifiersEncoder CustomModifiers() { }

	public void Double() { }

	public MethodSignatureEncoder FunctionPointer(SignatureCallingConvention convention = 0, FunctionPointerAttributes attributes = 0, int genericParameterCount = 0) { }

	public GenericTypeArgumentsEncoder GenericInstantiation(EntityHandle genericType, int genericArgumentCount, bool isValueType) { }

	public void GenericMethodTypeParameter(int parameterIndex) { }

	public void GenericTypeParameter(int parameterIndex) { }

	[CompilerGenerated]
	public BlobBuilder get_Builder() { }

	public void Int16() { }

	public void Int32() { }

	public void Int64() { }

	public void IntPtr() { }

	public void Object() { }

	public SignatureTypeEncoder Pointer() { }

	public void PrimitiveType(PrimitiveTypeCode type) { }

	public void SByte() { }

	public void Single() { }

	public void String() { }

	public SignatureTypeEncoder SZArray() { }

	public void Type(EntityHandle type, bool isValueType) { }

	public void UInt16() { }

	public void UInt32() { }

	public void UInt64() { }

	public void UIntPtr() { }

	public void VoidPointer() { }

	private void WriteTypeCode(SignatureTypeCode value) { }

}

