namespace System.Reflection.Metadata;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
internal struct AssemblyDefinition
{
	private readonly MetadataReader _reader; //Field offset: 0x0

	public StringHandle Culture
	{
		 get { } //Length: 35
	}

	public AssemblyFlags Flags
	{
		 get { } //Length: 35
	}

	public AssemblyHashAlgorithm HashAlgorithm
	{
		 get { } //Length: 35
	}

	public StringHandle Name
	{
		 get { } //Length: 35
	}

	public BlobHandle PublicKey
	{
		 get { } //Length: 35
	}

	public Version Version
	{
		 get { } //Length: 35
	}

	internal AssemblyDefinition(MetadataReader reader) { }

	public StringHandle get_Culture() { }

	public AssemblyFlags get_Flags() { }

	public AssemblyHashAlgorithm get_HashAlgorithm() { }

	public StringHandle get_Name() { }

	public BlobHandle get_PublicKey() { }

	public Version get_Version() { }

	public AssemblyName GetAssemblyName() { }

	public CustomAttributeHandleCollection GetCustomAttributes() { }

	public DeclarativeSecurityAttributeHandleCollection GetDeclarativeSecurityAttributes() { }

}

