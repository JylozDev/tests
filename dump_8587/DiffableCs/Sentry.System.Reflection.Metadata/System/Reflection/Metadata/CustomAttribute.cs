namespace System.Reflection.Metadata;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
internal struct CustomAttribute
{
	private readonly MetadataReader _reader; //Field offset: 0x0
	private readonly uint _treatmentAndRowId; //Field offset: 0x8

	public EntityHandle Constructor
	{
		 get { } //Length: 45
	}

	private CustomAttributeHandle Handle
	{
		private get { } //Length: 9
	}

	public EntityHandle Parent
	{
		 get { } //Length: 45
	}

	private int RowId
	{
		private get { } //Length: 9
	}

	private MethodDefTreatment Treatment
	{
		private get { } //Length: 5
	}

	public BlobHandle Value
	{
		 get { } //Length: 105
	}

	internal CustomAttribute(MetadataReader reader, uint treatmentAndRowId) { }

	public CustomAttributeValue<TType> DecodeValue(ICustomAttributeTypeProvider<TType> provider) { }

	public EntityHandle get_Constructor() { }

	private CustomAttributeHandle get_Handle() { }

	public EntityHandle get_Parent() { }

	private int get_RowId() { }

	private MethodDefTreatment get_Treatment() { }

	public BlobHandle get_Value() { }

	private BlobHandle GetProjectedValue() { }

	private BlobHandle GetProjectedValue(CustomAttributeValueTreatment treatment) { }

	private static AttributeTargets ProjectAttributeTargetValue(uint rawValue) { }

}

