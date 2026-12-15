namespace System.Reflection.Metadata;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
internal struct MethodDefinition
{
	private readonly MetadataReader _reader; //Field offset: 0x0
	private readonly uint _treatmentAndRowId; //Field offset: 0x8

	public MethodAttributes Attributes
	{
		 get { } //Length: 81
	}

	private MethodDefinitionHandle Handle
	{
		private get { } //Length: 16
	}

	public MethodImplAttributes ImplAttributes
	{
		 get { } //Length: 81
	}

	public StringHandle Name
	{
		 get { } //Length: 90
	}

	public int RelativeVirtualAddress
	{
		 get { } //Length: 77
	}

	private int RowId
	{
		private get { } //Length: 9
	}

	public BlobHandle Signature
	{
		 get { } //Length: 60
	}

	private MethodDefTreatment Treatment
	{
		private get { } //Length: 5
	}

	internal MethodDefinition(MetadataReader reader, uint treatmentAndRowId) { }

	public MethodSignature<TType> DecodeSignature(ISignatureTypeProvider<TType, TGenericContext> provider, TGenericContext genericContext) { }

	public MethodAttributes get_Attributes() { }

	private MethodDefinitionHandle get_Handle() { }

	public MethodImplAttributes get_ImplAttributes() { }

	public StringHandle get_Name() { }

	public int get_RelativeVirtualAddress() { }

	private int get_RowId() { }

	public BlobHandle get_Signature() { }

	private MethodDefTreatment get_Treatment() { }

	public CustomAttributeHandleCollection GetCustomAttributes() { }

	public DeclarativeSecurityAttributeHandleCollection GetDeclarativeSecurityAttributes() { }

	public TypeDefinitionHandle GetDeclaringType() { }

	public GenericParameterHandleCollection GetGenericParameters() { }

	public MethodImport GetImport() { }

	public ParameterHandleCollection GetParameters() { }

	private MethodAttributes GetProjectedFlags() { }

	private MethodImplAttributes GetProjectedImplFlags() { }

	private StringHandle GetProjectedName() { }

	private int GetProjectedRelativeVirtualAddress() { }

	private BlobHandle GetProjectedSignature() { }

}

