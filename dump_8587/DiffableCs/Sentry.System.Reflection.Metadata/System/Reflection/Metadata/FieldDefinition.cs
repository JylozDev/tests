namespace System.Reflection.Metadata;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
internal struct FieldDefinition
{
	private readonly MetadataReader _reader; //Field offset: 0x0
	private readonly uint _treatmentAndRowId; //Field offset: 0x8

	public FieldAttributes Attributes
	{
		 get { } //Length: 80
	}

	private FieldDefinitionHandle Handle
	{
		private get { } //Length: 9
	}

	public StringHandle Name
	{
		 get { } //Length: 49
	}

	private int RowId
	{
		private get { } //Length: 9
	}

	public BlobHandle Signature
	{
		 get { } //Length: 49
	}

	private FieldDefTreatment Treatment
	{
		private get { } //Length: 5
	}

	internal FieldDefinition(MetadataReader reader, uint treatmentAndRowId) { }

	public TType DecodeSignature(ISignatureTypeProvider<TType, TGenericContext> provider, TGenericContext genericContext) { }

	public FieldAttributes get_Attributes() { }

	private FieldDefinitionHandle get_Handle() { }

	public StringHandle get_Name() { }

	private int get_RowId() { }

	public BlobHandle get_Signature() { }

	private FieldDefTreatment get_Treatment() { }

	public CustomAttributeHandleCollection GetCustomAttributes() { }

	public TypeDefinitionHandle GetDeclaringType() { }

	public ConstantHandle GetDefaultValue() { }

	public BlobHandle GetMarshallingDescriptor() { }

	public int GetOffset() { }

	private FieldAttributes GetProjectedFlags() { }

	private StringHandle GetProjectedName() { }

	private BlobHandle GetProjectedSignature() { }

	public int GetRelativeVirtualAddress() { }

}

