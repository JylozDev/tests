namespace System.Reflection.Metadata;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
internal struct MemberReference
{
	private readonly MetadataReader _reader; //Field offset: 0x0
	private readonly uint _treatmentAndRowId; //Field offset: 0x8

	private MemberReferenceHandle Handle
	{
		private get { } //Length: 9
	}

	public StringHandle Name
	{
		 get { } //Length: 67
	}

	public EntityHandle Parent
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

	private MemberRefTreatment Treatment
	{
		private get { } //Length: 5
	}

	internal MemberReference(MetadataReader reader, uint treatmentAndRowId) { }

	public TType DecodeFieldSignature(ISignatureTypeProvider<TType, TGenericContext> provider, TGenericContext genericContext) { }

	public MethodSignature<TType> DecodeMethodSignature(ISignatureTypeProvider<TType, TGenericContext> provider, TGenericContext genericContext) { }

	private MemberReferenceHandle get_Handle() { }

	public StringHandle get_Name() { }

	public EntityHandle get_Parent() { }

	private int get_RowId() { }

	public BlobHandle get_Signature() { }

	private MemberRefTreatment get_Treatment() { }

	public CustomAttributeHandleCollection GetCustomAttributes() { }

	public MemberReferenceKind GetKind() { }

	private StringHandle GetProjectedName() { }

	private EntityHandle GetProjectedParent() { }

	private BlobHandle GetProjectedSignature() { }

}

