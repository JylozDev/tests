namespace System.Reflection.Metadata;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
internal struct AssemblyReference
{
	private static readonly Version s_version_4_0_0_0; //Field offset: 0x0
	private readonly MetadataReader _reader; //Field offset: 0x0
	private readonly uint _treatmentAndRowId; //Field offset: 0x8

	public StringHandle Culture
	{
		 get { } //Length: 162
	}

	public AssemblyFlags Flags
	{
		 get { } //Length: 190
	}

	public BlobHandle HashValue
	{
		 get { } //Length: 162
	}

	private bool IsVirtual
	{
		private get { } //Length: 11
	}

	public StringHandle Name
	{
		 get { } //Length: 169
	}

	public BlobHandle PublicKeyOrToken
	{
		 get { } //Length: 169
	}

	private int RowId
	{
		private get { } //Length: 9
	}

	public Version Version
	{
		 get { } //Length: 274
	}

	private static AssemblyReference() { }

	internal AssemblyReference(MetadataReader reader, uint treatmentAndRowId) { }

	public StringHandle get_Culture() { }

	public AssemblyFlags get_Flags() { }

	public BlobHandle get_HashValue() { }

	private bool get_IsVirtual() { }

	public StringHandle get_Name() { }

	public BlobHandle get_PublicKeyOrToken() { }

	private int get_RowId() { }

	public Version get_Version() { }

	public AssemblyName GetAssemblyName() { }

	public CustomAttributeHandleCollection GetCustomAttributes() { }

	private StringHandle GetVirtualCulture() { }

	private CustomAttributeHandleCollection GetVirtualCustomAttributes() { }

	private AssemblyFlags GetVirtualFlags() { }

	private BlobHandle GetVirtualHashValue() { }

	private StringHandle GetVirtualName() { }

	private VirtualIndex GetVirtualNameIndex(VirtualIndex index) { }

	private BlobHandle GetVirtualPublicKeyOrToken() { }

	private Version GetVirtualVersion() { }

}

