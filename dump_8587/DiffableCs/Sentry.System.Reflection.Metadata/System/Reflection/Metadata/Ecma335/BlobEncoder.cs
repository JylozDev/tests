namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
internal struct BlobEncoder
{
	[CompilerGenerated]
	private readonly BlobBuilder <Builder>k__BackingField; //Field offset: 0x0

	public BlobBuilder Builder
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public BlobEncoder(BlobBuilder builder) { }

	public void CustomAttributeSignature(out FixedArgumentsEncoder fixedArguments, out CustomAttributeNamedArgumentsEncoder namedArguments) { }

	public void CustomAttributeSignature(Action<FixedArgumentsEncoder> fixedArguments, Action<CustomAttributeNamedArgumentsEncoder> namedArguments) { }

	public SignatureTypeEncoder FieldSignature() { }

	[CompilerGenerated]
	public BlobBuilder get_Builder() { }

	public LocalVariablesEncoder LocalVariableSignature(int variableCount) { }

	public MethodSignatureEncoder MethodSignature(SignatureCallingConvention convention = 0, int genericParameterCount = 0, bool isInstanceMethod = false) { }

	public GenericTypeArgumentsEncoder MethodSpecificationSignature(int genericArgumentCount) { }

	public NamedArgumentsEncoder PermissionSetArguments(int argumentCount) { }

	public PermissionSetEncoder PermissionSetBlob(int attributeCount) { }

	public MethodSignatureEncoder PropertySignature(bool isInstanceProperty = false) { }

	public SignatureTypeEncoder TypeSpecificationSignature() { }

}

