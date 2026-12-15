namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct TypeReference
{
	private readonly MetadataReader _reader; //Field offset: 0x0
	private readonly uint _treatmentAndRowId; //Field offset: 0x8

	private TypeReferenceHandle Handle
	{
		private get { } //Length: 16
	}

	public StringHandle Name
	{
		 get { } //Length: 171
	}

	public StringHandle Namespace
	{
		 get { } //Length: 190
	}

	public EntityHandle ResolutionScope
	{
		 get { } //Length: 215
	}

	private int RowId
	{
		private get { } //Length: 9
	}

	internal TypeRefSignatureTreatment SignatureTreatment
	{
		internal get { } //Length: 101
	}

	private TypeRefTreatment Treatment
	{
		private get { } //Length: 5
	}

	[NullableContext(1)]
	internal TypeReference(MetadataReader reader, uint treatmentAndRowId) { }

	private TypeReferenceHandle get_Handle() { }

	public StringHandle get_Name() { }

	public StringHandle get_Namespace() { }

	public EntityHandle get_ResolutionScope() { }

	private int get_RowId() { }

	internal TypeRefSignatureTreatment get_SignatureTreatment() { }

	private TypeRefTreatment get_Treatment() { }

	private StringHandle GetProjectedName() { }

	private StringHandle GetProjectedNamespace() { }

	private EntityHandle GetProjectedResolutionScope() { }

	private TypeRefSignatureTreatment GetProjectedSignatureTreatment() { }

}

