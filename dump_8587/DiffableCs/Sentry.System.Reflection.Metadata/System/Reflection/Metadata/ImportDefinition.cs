namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct ImportDefinition
{
	[CompilerGenerated]
	private readonly ImportDefinitionKind <Kind>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly BlobHandle <Alias>k__BackingField; //Field offset: 0x4
	[CompilerGenerated]
	private readonly AssemblyReferenceHandle <TargetAssembly>k__BackingField; //Field offset: 0x8
	private readonly Handle _typeOrNamespace; //Field offset: 0xC

	public BlobHandle Alias
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public ImportDefinitionKind Kind
	{
		[CompilerGenerated]
		 get { } //Length: 3
	}

	public AssemblyReferenceHandle TargetAssembly
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public BlobHandle TargetNamespace
	{
		 get { } //Length: 11
	}

	public EntityHandle TargetType
	{
		 get { } //Length: 77
	}

	internal ImportDefinition(ImportDefinitionKind kind, BlobHandle alias = null, AssemblyReferenceHandle assembly = null, Handle typeOrNamespace = null) { }

	[CompilerGenerated]
	public BlobHandle get_Alias() { }

	[CompilerGenerated]
	public ImportDefinitionKind get_Kind() { }

	[CompilerGenerated]
	public AssemblyReferenceHandle get_TargetAssembly() { }

	public BlobHandle get_TargetNamespace() { }

	public EntityHandle get_TargetType() { }

}

