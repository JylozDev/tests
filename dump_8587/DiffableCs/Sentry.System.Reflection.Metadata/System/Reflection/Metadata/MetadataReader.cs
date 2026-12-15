namespace System.Reflection.Metadata;

[Nullable(0)]
[NullableContext(1)]
internal sealed class MetadataReader
{
	[IsReadOnly]
	private struct ProjectionInfo
	{
		public readonly string WinRTNamespace; //Field offset: 0x0
		public readonly VirtualIndex ClrNamespace; //Field offset: 0x8
		public readonly VirtualIndex ClrName; //Field offset: 0xC
		public readonly VirtualIndex AssemblyRef; //Field offset: 0x10
		public readonly TypeDefTreatment Treatment; //Field offset: 0x14
		public readonly TypeRefSignatureTreatment SignatureTreatment; //Field offset: 0x15
		public readonly bool IsIDisposable; //Field offset: 0x16

		public ProjectionInfo(string winRtNamespace, VirtualIndex clrNamespace, VirtualIndex clrName, VirtualIndex clrAssembly, TypeDefTreatment treatment = 5, TypeRefSignatureTreatment signatureTreatment = 0, bool isIDisposable = false) { }

	}

	internal static readonly Byte[] WinRTPrefix; //Field offset: 0x0
	internal const string ClrPrefix = "<CLR>"; //Field offset: 0x0
	private const int LargeIndexSize = 4; //Field offset: 0x0
	private const int SmallIndexSize = 2; //Field offset: 0x0
	private static String[] s_projectedTypeNames; //Field offset: 0x8
	private static ProjectionInfo[] s_projectionInfos; //Field offset: 0x10
	internal readonly NamespaceCache NamespaceCache; //Field offset: 0x10
	internal readonly MemoryBlock Block; //Field offset: 0x18
	internal readonly int WinMDMscorlibRef; //Field offset: 0x28
	private readonly object _memoryOwnerObj; //Field offset: 0x30
	private readonly MetadataReaderOptions _options; //Field offset: 0x38
	private Dictionary<TypeDefinitionHandle, ImmutableArray`1<TypeDefinitionHandle>> _lazyNestedTypesMap; //Field offset: 0x40
	private readonly string _versionString; //Field offset: 0x48
	private readonly MetadataKind _metadataKind; //Field offset: 0x50
	private readonly MetadataStreamKind _metadataStreamKind; //Field offset: 0x54
	private readonly DebugMetadataHeader _debugMetadataHeader; //Field offset: 0x58
	internal StringHeap StringHeap; //Field offset: 0x60
	internal BlobHeap BlobHeap; //Field offset: 0x78
	internal GuidHeap GuidHeap; //Field offset: 0x90
	internal UserStringHeap UserStringHeap; //Field offset: 0xA0
	internal bool IsMinimalDelta; //Field offset: 0xB0
	private readonly TableMask _sortedTables; //Field offset: 0xB8
	internal Int32[] TableRowCounts; //Field offset: 0xC0
	internal ModuleTableReader ModuleTable; //Field offset: 0xC8
	internal TypeRefTableReader TypeRefTable; //Field offset: 0xF8
	internal TypeDefTableReader TypeDefTable; //Field offset: 0x120
	internal FieldPtrTableReader FieldPtrTable; //Field offset: 0x158
	internal FieldTableReader FieldTable; //Field offset: 0x178
	internal MethodPtrTableReader MethodPtrTable; //Field offset: 0x1A0
	internal MethodTableReader MethodDefTable; //Field offset: 0x1C0
	internal ParamPtrTableReader ParamPtrTable; //Field offset: 0x1F8
	internal ParamTableReader ParamTable; //Field offset: 0x218
	internal InterfaceImplTableReader InterfaceImplTable; //Field offset: 0x240
	internal MemberRefTableReader MemberRefTable; //Field offset: 0x268
	internal ConstantTableReader ConstantTable; //Field offset: 0x290
	internal CustomAttributeTableReader CustomAttributeTable; //Field offset: 0x2B8
	internal FieldMarshalTableReader FieldMarshalTable; //Field offset: 0x2E8
	internal DeclSecurityTableReader DeclSecurityTable; //Field offset: 0x310
	internal ClassLayoutTableReader ClassLayoutTable; //Field offset: 0x338
	internal FieldLayoutTableReader FieldLayoutTable; //Field offset: 0x360
	internal StandAloneSigTableReader StandAloneSigTable; //Field offset: 0x388
	internal EventMapTableReader EventMapTable; //Field offset: 0x3A8
	internal EventPtrTableReader EventPtrTable; //Field offset: 0x3D0
	internal EventTableReader EventTable; //Field offset: 0x3F0
	internal PropertyMapTableReader PropertyMapTable; //Field offset: 0x418
	internal PropertyPtrTableReader PropertyPtrTable; //Field offset: 0x440
	internal PropertyTableReader PropertyTable; //Field offset: 0x460
	internal MethodSemanticsTableReader MethodSemanticsTable; //Field offset: 0x488
	internal MethodImplTableReader MethodImplTable; //Field offset: 0x4B0
	internal ModuleRefTableReader ModuleRefTable; //Field offset: 0x4D8
	internal TypeSpecTableReader TypeSpecTable; //Field offset: 0x4F8
	internal ImplMapTableReader ImplMapTable; //Field offset: 0x518
	internal FieldRVATableReader FieldRvaTable; //Field offset: 0x548
	internal EnCLogTableReader EncLogTable; //Field offset: 0x570
	internal EnCMapTableReader EncMapTable; //Field offset: 0x590
	internal AssemblyTableReader AssemblyTable; //Field offset: 0x5B0
	internal AssemblyProcessorTableReader AssemblyProcessorTable; //Field offset: 0x5F0
	internal AssemblyOSTableReader AssemblyOSTable; //Field offset: 0x610
	internal AssemblyRefTableReader AssemblyRefTable; //Field offset: 0x638
	internal AssemblyRefProcessorTableReader AssemblyRefProcessorTable; //Field offset: 0x680
	internal AssemblyRefOSTableReader AssemblyRefOSTable; //Field offset: 0x6A8
	internal FileTableReader FileTable; //Field offset: 0x6D8
	internal ExportedTypeTableReader ExportedTypeTable; //Field offset: 0x700
	internal ManifestResourceTableReader ManifestResourceTable; //Field offset: 0x730
	internal NestedClassTableReader NestedClassTable; //Field offset: 0x760
	internal GenericParamTableReader GenericParamTable; //Field offset: 0x788
	internal MethodSpecTableReader MethodSpecTable; //Field offset: 0x7B8
	internal GenericParamConstraintTableReader GenericParamConstraintTable; //Field offset: 0x7E0
	internal DocumentTableReader DocumentTable; //Field offset: 0x808
	internal MethodDebugInformationTableReader MethodDebugInformationTable; //Field offset: 0x830
	internal LocalScopeTableReader LocalScopeTable; //Field offset: 0x850
	internal LocalVariableTableReader LocalVariableTable; //Field offset: 0x880
	internal LocalConstantTableReader LocalConstantTable; //Field offset: 0x8A8
	internal ImportScopeTableReader ImportScopeTable; //Field offset: 0x8C8
	internal StateMachineMethodTableReader StateMachineMethodTable; //Field offset: 0x8E8
	internal CustomDebugInformationTableReader CustomDebugInformationTable; //Field offset: 0x908
	[CompilerGenerated]
	private readonly MetadataStringDecoder <UTF8Decoder>k__BackingField; //Field offset: 0x930

	public AssemblyFileHandleCollection AssemblyFiles
	{
		 get { } //Length: 7
	}

	public AssemblyReferenceHandleCollection AssemblyReferences
	{
		 get { } //Length: 32
	}

	public CustomAttributeHandleCollection CustomAttributes
	{
		 get { } //Length: 72
	}

	public CustomDebugInformationHandleCollection CustomDebugInformation
	{
		 get { } //Length: 32
	}

	[Nullable(2)]
	public DebugMetadataHeader DebugMetadataHeader
	{
		[NullableContext(2)]
		 get { } //Length: 5
	}

	public DeclarativeSecurityAttributeHandleCollection DeclarativeSecurityAttributes
	{
		 get { } //Length: 72
	}

	public DocumentHandleCollection Documents
	{
		 get { } //Length: 32
	}

	public EventDefinitionHandleCollection EventDefinitions
	{
		 get { } //Length: 72
	}

	public ExportedTypeHandleCollection ExportedTypes
	{
		 get { } //Length: 7
	}

	public FieldDefinitionHandleCollection FieldDefinitions
	{
		 get { } //Length: 72
	}

	public ImportScopeCollection ImportScopes
	{
		 get { } //Length: 32
	}

	public bool IsAssembly
	{
		 get { } //Length: 11
	}

	public LocalConstantHandleCollection LocalConstants
	{
		 get { } //Length: 35
	}

	public LocalScopeHandleCollection LocalScopes
	{
		 get { } //Length: 35
	}

	public LocalVariableHandleCollection LocalVariables
	{
		 get { } //Length: 35
	}

	public ManifestResourceHandleCollection ManifestResources
	{
		 get { } //Length: 7
	}

	public MemberReferenceHandleCollection MemberReferences
	{
		 get { } //Length: 7
	}

	public MetadataKind MetadataKind
	{
		 get { } //Length: 4
	}

	public int MetadataLength
	{
		 get { } //Length: 4
	}

	[Nullable(0)]
	public Byte* MetadataPointer
	{
		[NullableContext(0)]
		 get { } //Length: 5
	}

	public string MetadataVersion
	{
		 get { } //Length: 5
	}

	public MethodDebugInformationHandleCollection MethodDebugInformation
	{
		 get { } //Length: 32
	}

	public MethodDefinitionHandleCollection MethodDefinitions
	{
		 get { } //Length: 72
	}

	public MetadataReaderOptions Options
	{
		 get { } //Length: 4
	}

	public PropertyDefinitionHandleCollection PropertyDefinitions
	{
		 get { } //Length: 72
	}

	public MetadataStringComparer StringComparer
	{
		 get { } //Length: 32
	}

	public TypeDefinitionHandleCollection TypeDefinitions
	{
		 get { } //Length: 7
	}

	public TypeReferenceHandleCollection TypeReferences
	{
		 get { } //Length: 7
	}

	internal bool UseEventPtrTable
	{
		internal get { } //Length: 11
	}

	internal bool UseFieldPtrTable
	{
		internal get { } //Length: 11
	}

	internal bool UseMethodPtrTable
	{
		internal get { } //Length: 11
	}

	internal bool UseParamPtrTable
	{
		internal get { } //Length: 11
	}

	internal bool UsePropertyPtrTable
	{
		internal get { } //Length: 11
	}

	public MetadataStringDecoder UTF8Decoder
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private static MetadataReader() { }

	[NullableContext(0)]
	public MetadataReader(Byte* metadata, int length) { }

	[NullableContext(0)]
	public MetadataReader(Byte* metadata, int length, MetadataReaderOptions options) { }

	[NullableContext(0)]
	public MetadataReader(Byte* metadata, int length, MetadataReaderOptions options, MetadataStringDecoder utf8Decoder) { }

	[NullableContext(2)]
	internal MetadataReader(Byte* metadata, int length, MetadataReaderOptions options, MetadataStringDecoder utf8Decoder, object memoryOwner) { }

	[Conditional("DEBUG")]
	private static void AssertSorted(String[] keys) { }

	internal CustomAttributeValueTreatment CalculateCustomAttributeValueTreatment(CustomAttributeHandle handle) { }

	private uint CalculateFieldDefTreatmentAndRowId(FieldDefinitionHandle handle) { }

	private uint CalculateMemberRefTreatmentAndRowId(MemberReferenceHandle handle) { }

	private uint CalculateMethodDefTreatmentAndRowId(MethodDefinitionHandle methodDef) { }

	internal uint CalculateTypeDefTreatmentAndRowId(TypeDefinitionHandle handle) { }

	internal uint CalculateTypeRefTreatmentAndRowId(TypeReferenceHandle handle) { }

	private static Int32[] CombineRowCounts(Int32[] local, Int32[] external, TableIndex firstLocalTableIndex) { }

	private int ComputeCodedTokenSize(int largeRowSize, Int32[] rowCounts, TableMask tablesReferenced) { }

	private int FindMscorlibAssemblyRefNoProjection() { }

	public AssemblyFileHandleCollection get_AssemblyFiles() { }

	public AssemblyReferenceHandleCollection get_AssemblyReferences() { }

	public CustomAttributeHandleCollection get_CustomAttributes() { }

	public CustomDebugInformationHandleCollection get_CustomDebugInformation() { }

	[NullableContext(2)]
	public DebugMetadataHeader get_DebugMetadataHeader() { }

	public DeclarativeSecurityAttributeHandleCollection get_DeclarativeSecurityAttributes() { }

	public DocumentHandleCollection get_Documents() { }

	public EventDefinitionHandleCollection get_EventDefinitions() { }

	public ExportedTypeHandleCollection get_ExportedTypes() { }

	public FieldDefinitionHandleCollection get_FieldDefinitions() { }

	public ImportScopeCollection get_ImportScopes() { }

	public bool get_IsAssembly() { }

	public LocalConstantHandleCollection get_LocalConstants() { }

	public LocalScopeHandleCollection get_LocalScopes() { }

	public LocalVariableHandleCollection get_LocalVariables() { }

	public ManifestResourceHandleCollection get_ManifestResources() { }

	public MemberReferenceHandleCollection get_MemberReferences() { }

	public MetadataKind get_MetadataKind() { }

	public int get_MetadataLength() { }

	[NullableContext(0)]
	public Byte* get_MetadataPointer() { }

	public string get_MetadataVersion() { }

	public MethodDebugInformationHandleCollection get_MethodDebugInformation() { }

	public MethodDefinitionHandleCollection get_MethodDefinitions() { }

	public MetadataReaderOptions get_Options() { }

	public PropertyDefinitionHandleCollection get_PropertyDefinitions() { }

	public MetadataStringComparer get_StringComparer() { }

	public TypeDefinitionHandleCollection get_TypeDefinitions() { }

	public TypeReferenceHandleCollection get_TypeReferences() { }

	internal bool get_UseEventPtrTable() { }

	internal bool get_UseFieldPtrTable() { }

	internal bool get_UseMethodPtrTable() { }

	internal bool get_UseParamPtrTable() { }

	internal bool get_UsePropertyPtrTable() { }

	[CompilerGenerated]
	public MetadataStringDecoder get_UTF8Decoder() { }

	public AssemblyDefinition GetAssemblyDefinition() { }

	public AssemblyFile GetAssemblyFile(AssemblyFileHandle handle) { }

	internal AssemblyName GetAssemblyName(StringHandle nameHandle, Version version, StringHandle cultureHandle, BlobHandle publicKeyOrTokenHandle, AssemblyHashAlgorithm assemblyHashAlgorithm, AssemblyFlags flags) { }

	private AssemblyNameFlags GetAssemblyNameFlags(AssemblyFlags flags) { }

	public AssemblyReference GetAssemblyReference(AssemblyReferenceHandle handle) { }

	private bool GetAttributeTypeNameRaw(CustomAttributeHandle caHandle, out StringHandle namespaceName, out StringHandle typeName) { }

	private EntityHandle GetAttributeTypeRaw(CustomAttributeHandle handle) { }

	public Byte[] GetBlobBytes(BlobHandle handle) { }

	[NullableContext(0)]
	public ImmutableArray<Byte> GetBlobContent(BlobHandle handle) { }

	public BlobReader GetBlobReader(StringHandle handle) { }

	public BlobReader GetBlobReader(BlobHandle handle) { }

	public Constant GetConstant(ConstantHandle handle) { }

	private AssemblyContentType GetContentTypeFromAssemblyFlags(AssemblyFlags flags) { }

	public CustomAttribute GetCustomAttribute(CustomAttributeHandle handle) { }

	public CustomAttributeHandleCollection GetCustomAttributes(EntityHandle handle) { }

	private uint GetCustomAttributeTreatmentAndRowId(CustomAttributeHandle handle) { }

	public CustomDebugInformationHandleCollection GetCustomDebugInformation(EntityHandle handle) { }

	public CustomDebugInformation GetCustomDebugInformation(CustomDebugInformationHandle handle) { }

	public DeclarativeSecurityAttribute GetDeclarativeSecurityAttribute(DeclarativeSecurityAttributeHandle handle) { }

	internal TypeDefinitionHandle GetDeclaringType(MethodDefinitionHandle methodDef) { }

	internal TypeDefinitionHandle GetDeclaringType(FieldDefinitionHandle fieldDef) { }

	public Document GetDocument(DocumentHandle handle) { }

	public EventDefinition GetEventDefinition(EventDefinitionHandle handle) { }

	internal void GetEventRange(TypeDefinitionHandle typeDef, out int firstEventRowId, out int lastEventRowId) { }

	public ExportedType GetExportedType(ExportedTypeHandle handle) { }

	public FieldDefinition GetFieldDefinition(FieldDefinitionHandle handle) { }

	private uint GetFieldDefTreatmentAndRowId(FieldDefinitionHandle handle) { }

	internal void GetFieldRange(TypeDefinitionHandle typeDef, out int firstFieldRowId, out int lastFieldRowId) { }

	public GenericParameter GetGenericParameter(GenericParameterHandle handle) { }

	public GenericParameterConstraint GetGenericParameterConstraint(GenericParameterConstraintHandle handle) { }

	public Guid GetGuid(GuidHandle handle) { }

	public ImportScope GetImportScope(ImportScopeHandle handle) { }

	public InterfaceImplementation GetInterfaceImplementation(InterfaceImplementationHandle handle) { }

	public LocalConstant GetLocalConstant(LocalConstantHandle handle) { }

	internal void GetLocalConstantRange(LocalScopeHandle scope, out int firstConstantRowId, out int lastConstantRowId) { }

	public LocalScope GetLocalScope(LocalScopeHandle handle) { }

	public LocalScopeHandleCollection GetLocalScopes(MethodDebugInformationHandle handle) { }

	public LocalScopeHandleCollection GetLocalScopes(MethodDefinitionHandle handle) { }

	public LocalVariable GetLocalVariable(LocalVariableHandle handle) { }

	internal void GetLocalVariableRange(LocalScopeHandle scope, out int firstVariableRowId, out int lastVariableRowId) { }

	public ManifestResource GetManifestResource(ManifestResourceHandle handle) { }

	public MemberReference GetMemberReference(MemberReferenceHandle handle) { }

	private uint GetMemberRefTreatmentAndRowId(MemberReferenceHandle handle) { }

	private MetadataKind GetMetadataKind(string versionString) { }

	public MethodDebugInformation GetMethodDebugInformation(MethodDebugInformationHandle handle) { }

	public MethodDebugInformation GetMethodDebugInformation(MethodDefinitionHandle handle) { }

	public MethodDefinition GetMethodDefinition(MethodDefinitionHandle handle) { }

	private uint GetMethodDefTreatmentAndRowId(MethodDefinitionHandle handle) { }

	public MethodImplementation GetMethodImplementation(MethodImplementationHandle handle) { }

	internal void GetMethodRange(TypeDefinitionHandle typeDef, out int firstMethodRowId, out int lastMethodRowId) { }

	public MethodSpecification GetMethodSpecification(MethodSpecificationHandle handle) { }

	private MethodDefTreatment GetMethodTreatmentFromCustomAttributes(MethodDefinitionHandle methodDef) { }

	public ModuleDefinition GetModuleDefinition() { }

	public ModuleReference GetModuleReference(ModuleReferenceHandle handle) { }

	public NamespaceDefinition GetNamespaceDefinition(NamespaceDefinitionHandle handle) { }

	public NamespaceDefinition GetNamespaceDefinitionRoot() { }

	[NullableContext(0)]
	internal ImmutableArray<TypeDefinitionHandle> GetNestedTypes(TypeDefinitionHandle typeDef) { }

	public Parameter GetParameter(ParameterHandle handle) { }

	internal void GetParameterRange(MethodDefinitionHandle methodDef, out int firstParamRowId, out int lastParamRowId) { }

	internal static AssemblyReferenceHandle GetProjectedAssemblyRef(int projectionIndex) { }

	internal static StringHandle GetProjectedName(int projectionIndex) { }

	internal static StringHandle GetProjectedNamespace(int projectionIndex) { }

	internal static TypeRefSignatureTreatment GetProjectedSignatureTreatment(int projectionIndex) { }

	internal static String[] GetProjectedTypeNames() { }

	private int GetProjectionIndexForTypeReference(TypeReferenceHandle typeRef, out bool isIDisposable) { }

	public PropertyDefinition GetPropertyDefinition(PropertyDefinitionHandle handle) { }

	internal void GetPropertyRange(TypeDefinitionHandle typeDef, out int firstPropertyRowId, out int lastPropertyRowId) { }

	private int GetReferenceSize(Int32[] rowCounts, TableIndex index) { }

	private TypeRefTreatment GetSpecialTypeRefTreatment(TypeReferenceHandle handle) { }

	public StandaloneSignature GetStandaloneSignature(StandaloneSignatureHandle handle) { }

	public string GetString(StringHandle handle) { }

	public string GetString(NamespaceDefinitionHandle handle) { }

	public string GetString(DocumentNameBlobHandle handle) { }

	public TypeDefinition GetTypeDefinition(TypeDefinitionHandle handle) { }

	private uint GetTypeDefTreatmentAndRowId(TypeDefinitionHandle handle) { }

	public TypeReference GetTypeReference(TypeReferenceHandle handle) { }

	private uint GetTypeRefTreatmentAndRowId(TypeReferenceHandle handle) { }

	public TypeSpecification GetTypeSpecification(TypeSpecificationHandle handle) { }

	public string GetUserString(UserStringHandle handle) { }

	private TypeDefTreatment GetWellKnownTypeDefinitionTreatment(TypeDefinitionHandle typeDef) { }

	private bool HasAttribute(EntityHandle token, string asciiNamespaceName, string asciiTypeName) { }

	private bool ImplementsRedirectedInterface(MemberReferenceHandle memberRef, out bool isIDisposable) { }

	private void InitializeNestedTypesMap() { }

	private static void InitializeProjectedTypes() { }

	private void InitializeStreamReaders(in MemoryBlock metadataRoot, StreamHeader[] streamHeaders, out MetadataStreamKind metadataStreamKind, out MemoryBlock metadataTableStream, out MemoryBlock standalonePdbStream) { }

	private void InitializeTableReaders(MemoryBlock metadataTablesMemoryBlock, HeapSizes heapSizes, Int32[] rowCounts, Int32[] externalRowCountsOpt) { }

	private bool IsClrImplementationType(TypeDefinitionHandle typeDef) { }

	private bool IsDeclaredSorted(TableMask index) { }

	private bool IsSystemAttribute(TypeReferenceHandle handle) { }

	private bool IsWindowsAttributeUsageAttribute(EntityHandle targetType, CustomAttributeHandle attributeHandle) { }

	private bool NeedsWinRTPrefix(TypeAttributes flags, EntityHandle extends) { }

	private void ReadMetadataHeader(ref BlobReader memReader, out string versionString) { }

	private void ReadMetadataTableHeader(ref BlobReader reader, out HeapSizes heapSizes, out Int32[] metadataTableRowCounts, out TableMask sortedTables) { }

	private static Int32[] ReadMetadataTableRowCounts(ref BlobReader memReader, ulong presentTableMask) { }

	internal static void ReadStandalonePortablePdbStream(MemoryBlock pdbStreamBlock, int pdbStreamOffset, out DebugMetadataHeader debugMetadataHeader, out Int32[] externalTableRowCounts) { }

	private StreamHeader[] ReadStreamHeaders(ref BlobReader memReader) { }

	private static uint TreatmentAndRowId(byte treatment, int rowId) { }

}

