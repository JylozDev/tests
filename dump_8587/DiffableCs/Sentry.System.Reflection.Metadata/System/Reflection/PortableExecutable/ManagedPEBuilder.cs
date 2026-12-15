namespace System.Reflection.PortableExecutable;

[Nullable(0)]
[NullableContext(1)]
internal class ManagedPEBuilder : PEBuilder
{
	public const int ManagedResourcesDataAlignment = 8; //Field offset: 0x0
	public const int MappedFieldDataAlignment = 8; //Field offset: 0x0
	private const int DefaultStrongNameSignatureSize = 128; //Field offset: 0x0
	private const string TextSectionName = ".text"; //Field offset: 0x0
	private const string ResourceSectionName = ".rsrc"; //Field offset: 0x0
	private const string RelocationSectionName = ".reloc"; //Field offset: 0x0
	private readonly PEDirectoriesBuilder _peDirectoriesBuilder; //Field offset: 0x40
	private readonly MetadataRootBuilder _metadataRootBuilder; //Field offset: 0x48
	private readonly BlobBuilder _ilStream; //Field offset: 0x50
	private readonly BlobBuilder _mappedFieldDataOpt; //Field offset: 0x58
	private readonly BlobBuilder _managedResourcesOpt; //Field offset: 0x60
	private readonly ResourceSectionBuilder _nativeResourcesOpt; //Field offset: 0x68
	private readonly int _strongNameSignatureSize; //Field offset: 0x70
	private readonly MethodDefinitionHandle _entryPointOpt; //Field offset: 0x74
	private readonly DebugDirectoryBuilder _debugDirectoryBuilderOpt; //Field offset: 0x78
	private readonly CorFlags _corFlags; //Field offset: 0x80
	private int _lazyEntryPointAddress; //Field offset: 0x84
	private Blob _lazyStrongNameSignature; //Field offset: 0x88

	[NullableContext(2)]
	public ManagedPEBuilder(PEHeaderBuilder header, MetadataRootBuilder metadataRootBuilder, BlobBuilder ilStream, BlobBuilder mappedFieldData = null, BlobBuilder managedResources = null, ResourceSectionBuilder nativeResources = null, DebugDirectoryBuilder debugDirectoryBuilder = null, int strongNameSignatureSize = 128, MethodDefinitionHandle entryPoint = null, CorFlags flags = 1, Func<IEnumerable`1<Blob>, BlobContentId> deterministicIdProvider = null) { }

	private DebugDirectoryBuilder CreateDefaultDebugDirectoryBuilder() { }

	[NullableContext(0)]
	protected virtual ImmutableArray<Section> CreateSections() { }

	protected private virtual PEDirectoriesBuilder GetDirectories() { }

	private BlobBuilder SerializeRelocationSection(SectionLocation location) { }

	private BlobBuilder SerializeResourceSection(SectionLocation location) { }

	protected virtual BlobBuilder SerializeSection(string name, SectionLocation location) { }

	private BlobBuilder SerializeTextSection(SectionLocation location) { }

	public void Sign(BlobBuilder peImage, Func<IEnumerable`1<Blob>, Byte[]> signatureProvider) { }

	private static void WriteRelocationSection(BlobBuilder builder, Machine machine, int entryPointAddress) { }

}

