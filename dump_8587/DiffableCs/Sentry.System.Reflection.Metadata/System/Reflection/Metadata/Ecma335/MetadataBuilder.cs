namespace System.Reflection.Metadata.Ecma335;

[Nullable(0)]
[NullableContext(1)]
internal sealed class MetadataBuilder
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<ConstantRow> <>9__175_0; //Field offset: 0x8
		public static Comparison<CustomAttributeRow> <>9__176_0; //Field offset: 0x10
		public static Comparison<FieldMarshalRow> <>9__177_0; //Field offset: 0x18
		public static Comparison<DeclSecurityRow> <>9__178_0; //Field offset: 0x20
		public static Comparison<MethodSemanticsRow> <>9__186_0; //Field offset: 0x28
		public static Comparison<CustomDebugInformationRow> <>9__208_0; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal int <SerializeConstantTable>b__175_0(ConstantRow x, ConstantRow y) { }

		internal int <SerializeCustomAttributeTable>b__176_0(CustomAttributeRow x, CustomAttributeRow y) { }

		internal int <SerializeCustomDebugInformationTable>b__208_0(CustomDebugInformationRow x, CustomDebugInformationRow y) { }

		internal int <SerializeDeclSecurityTable>b__178_0(DeclSecurityRow x, DeclSecurityRow y) { }

		internal int <SerializeFieldMarshalTable>b__177_0(FieldMarshalRow x, FieldMarshalRow y) { }

		internal int <SerializeMethodSemanticsTable>b__186_0(MethodSemanticsRow x, MethodSemanticsRow y) { }

	}

	private struct AssemblyRefTableRow
	{
		public Version Version; //Field offset: 0x0
		public BlobHandle PublicKeyToken; //Field offset: 0x8
		public StringHandle Name; //Field offset: 0xC
		public StringHandle Culture; //Field offset: 0x10
		public uint Flags; //Field offset: 0x14
		public BlobHandle HashValue; //Field offset: 0x18

	}

	private struct AssemblyRow
	{
		public uint HashAlgorithm; //Field offset: 0x0
		public Version Version; //Field offset: 0x8
		public ushort Flags; //Field offset: 0x10
		public BlobHandle AssemblyKey; //Field offset: 0x14
		public StringHandle AssemblyName; //Field offset: 0x18
		public StringHandle AssemblyCulture; //Field offset: 0x1C

	}

	private struct ClassLayoutRow
	{
		public ushort PackingSize; //Field offset: 0x0
		public uint ClassSize; //Field offset: 0x4
		public int Parent; //Field offset: 0x8

	}

	private struct ConstantRow
	{
		public byte Type; //Field offset: 0x0
		public int Parent; //Field offset: 0x4
		public BlobHandle Value; //Field offset: 0x8

	}

	private struct CustomAttributeRow
	{
		public int Parent; //Field offset: 0x0
		public int Type; //Field offset: 0x4
		public BlobHandle Value; //Field offset: 0x8

	}

	private struct CustomDebugInformationRow
	{
		public int Parent; //Field offset: 0x0
		public GuidHandle Kind; //Field offset: 0x4
		public BlobHandle Value; //Field offset: 0x8

	}

	private struct DeclSecurityRow
	{
		public ushort Action; //Field offset: 0x0
		public int Parent; //Field offset: 0x4
		public BlobHandle PermissionSet; //Field offset: 0x8

	}

	private struct DocumentRow
	{
		public BlobHandle Name; //Field offset: 0x0
		public GuidHandle HashAlgorithm; //Field offset: 0x4
		public BlobHandle Hash; //Field offset: 0x8
		public GuidHandle Language; //Field offset: 0xC

	}

	private struct EncLogRow
	{
		public int Token; //Field offset: 0x0
		public byte FuncCode; //Field offset: 0x4

	}

	private struct EncMapRow
	{
		public int Token; //Field offset: 0x0

	}

	private struct EventMapRow
	{
		public int Parent; //Field offset: 0x0
		public int EventList; //Field offset: 0x4

	}

	private struct EventRow
	{
		public ushort EventFlags; //Field offset: 0x0
		public StringHandle Name; //Field offset: 0x4
		public int EventType; //Field offset: 0x8

	}

	private struct ExportedTypeRow
	{
		public uint Flags; //Field offset: 0x0
		public int TypeDefId; //Field offset: 0x4
		public StringHandle TypeName; //Field offset: 0x8
		public StringHandle TypeNamespace; //Field offset: 0xC
		public int Implementation; //Field offset: 0x10

	}

	private struct FieldDefRow
	{
		public ushort Flags; //Field offset: 0x0
		public StringHandle Name; //Field offset: 0x4
		public BlobHandle Signature; //Field offset: 0x8

	}

	private struct FieldLayoutRow
	{
		public int Offset; //Field offset: 0x0
		public int Field; //Field offset: 0x4

	}

	private struct FieldMarshalRow
	{
		public int Parent; //Field offset: 0x0
		public BlobHandle NativeType; //Field offset: 0x4

	}

	private struct FieldRvaRow
	{
		public int Offset; //Field offset: 0x0
		public int Field; //Field offset: 0x4

	}

	private struct FileTableRow
	{
		public uint Flags; //Field offset: 0x0
		public StringHandle FileName; //Field offset: 0x4
		public BlobHandle HashValue; //Field offset: 0x8

	}

	private struct GenericParamConstraintRow
	{
		public int Owner; //Field offset: 0x0
		public int Constraint; //Field offset: 0x4

	}

	private struct GenericParamRow
	{
		public ushort Number; //Field offset: 0x0
		public ushort Flags; //Field offset: 0x2
		public int Owner; //Field offset: 0x4
		public StringHandle Name; //Field offset: 0x8

	}

	private sealed class HeapBlobBuilder : BlobBuilder
	{
		private int _capacityExpansion; //Field offset: 0x30

		public HeapBlobBuilder(int capacity) { }

		protected virtual BlobBuilder AllocateChunk(int minimalSize) { }

		internal void SetCapacity(int capacity) { }

	}

	private struct ImplMapRow
	{
		public ushort MappingFlags; //Field offset: 0x0
		public int MemberForwarded; //Field offset: 0x4
		public StringHandle ImportName; //Field offset: 0x8
		public int ImportScope; //Field offset: 0xC

	}

	private struct ImportScopeRow
	{
		public int Parent; //Field offset: 0x0
		public BlobHandle Imports; //Field offset: 0x4

	}

	private struct InterfaceImplRow
	{
		public int Class; //Field offset: 0x0
		public int Interface; //Field offset: 0x4

	}

	private struct LocalConstantRow
	{
		public StringHandle Name; //Field offset: 0x0
		public BlobHandle Signature; //Field offset: 0x4

	}

	private struct LocalScopeRow
	{
		public int Method; //Field offset: 0x0
		public int ImportScope; //Field offset: 0x4
		public int VariableList; //Field offset: 0x8
		public int ConstantList; //Field offset: 0xC
		public int StartOffset; //Field offset: 0x10
		public int Length; //Field offset: 0x14

	}

	private struct LocalVariableRow
	{
		public ushort Attributes; //Field offset: 0x0
		public ushort Index; //Field offset: 0x2
		public StringHandle Name; //Field offset: 0x4

	}

	private struct ManifestResourceRow
	{
		public uint Offset; //Field offset: 0x0
		public uint Flags; //Field offset: 0x4
		public StringHandle Name; //Field offset: 0x8
		public int Implementation; //Field offset: 0xC

	}

	private struct MemberRefRow
	{
		public int Class; //Field offset: 0x0
		public StringHandle Name; //Field offset: 0x4
		public BlobHandle Signature; //Field offset: 0x8

	}

	private struct MethodDebugInformationRow
	{
		public int Document; //Field offset: 0x0
		public BlobHandle SequencePoints; //Field offset: 0x4

	}

	private struct MethodImplRow
	{
		public int Class; //Field offset: 0x0
		public int MethodBody; //Field offset: 0x4
		public int MethodDecl; //Field offset: 0x8

	}

	private struct MethodRow
	{
		public int BodyOffset; //Field offset: 0x0
		public ushort ImplFlags; //Field offset: 0x4
		public ushort Flags; //Field offset: 0x6
		public StringHandle Name; //Field offset: 0x8
		public BlobHandle Signature; //Field offset: 0xC
		public int ParamList; //Field offset: 0x10

	}

	private struct MethodSemanticsRow
	{
		public ushort Semantic; //Field offset: 0x0
		public int Method; //Field offset: 0x4
		public int Association; //Field offset: 0x8

	}

	private struct MethodSpecRow
	{
		public int Method; //Field offset: 0x0
		public BlobHandle Instantiation; //Field offset: 0x4

	}

	private struct ModuleRefRow
	{
		public StringHandle Name; //Field offset: 0x0

	}

	private struct ModuleRow
	{
		public ushort Generation; //Field offset: 0x0
		public StringHandle Name; //Field offset: 0x4
		public GuidHandle ModuleVersionId; //Field offset: 0x8
		public GuidHandle EncId; //Field offset: 0xC
		public GuidHandle EncBaseId; //Field offset: 0x10

	}

	private struct NestedClassRow
	{
		public int NestedClass; //Field offset: 0x0
		public int EnclosingClass; //Field offset: 0x4

	}

	private struct ParamRow
	{
		public ushort Flags; //Field offset: 0x0
		public ushort Sequence; //Field offset: 0x2
		public StringHandle Name; //Field offset: 0x4

	}

	private struct PropertyMapRow
	{
		public int Parent; //Field offset: 0x0
		public int PropertyList; //Field offset: 0x4

	}

	private struct PropertyRow
	{
		public ushort PropFlags; //Field offset: 0x0
		public StringHandle Name; //Field offset: 0x4
		public BlobHandle Type; //Field offset: 0x8

	}

	private struct StandaloneSigRow
	{
		public BlobHandle Signature; //Field offset: 0x0

	}

	private struct StateMachineMethodRow
	{
		public int MoveNextMethod; //Field offset: 0x0
		public int KickoffMethod; //Field offset: 0x4

	}

	private sealed class SuffixSort : IComparer<KeyValuePair`2<String, StringHandle>>
	{
		internal static SuffixSort Instance; //Field offset: 0x0

		private static SuffixSort() { }

		public SuffixSort() { }

		public override int Compare(KeyValuePair<String, StringHandle> xPair, KeyValuePair<String, StringHandle> yPair) { }

	}

	private struct TypeDefRow
	{
		public uint Flags; //Field offset: 0x0
		public StringHandle Name; //Field offset: 0x4
		public StringHandle Namespace; //Field offset: 0x8
		public int Extends; //Field offset: 0xC
		public int FieldList; //Field offset: 0x10
		public int MethodList; //Field offset: 0x14

	}

	private struct TypeRefRow
	{
		public int ResolutionScope; //Field offset: 0x0
		public StringHandle Name; //Field offset: 0x4
		public StringHandle Namespace; //Field offset: 0x8

	}

	private struct TypeSpecRow
	{
		public BlobHandle Signature; //Field offset: 0x0

	}

	private const byte MetadataFormatMajorVersion = 2; //Field offset: 0x0
	private const int UserStringHeapSizeLimit = 16777216; //Field offset: 0x0
	private const byte MetadataFormatMinorVersion = 0; //Field offset: 0x0
	private Nullable<ModuleRow> _moduleRow; //Field offset: 0x10
	private Nullable<AssemblyRow> _assemblyRow; //Field offset: 0x28
	private readonly List<ClassLayoutRow> _classLayoutTable; //Field offset: 0x50
	private readonly List<ConstantRow> _constantTable; //Field offset: 0x58
	private int _constantTableLastParent; //Field offset: 0x60
	private bool _constantTableNeedsSorting; //Field offset: 0x64
	private readonly List<CustomAttributeRow> _customAttributeTable; //Field offset: 0x68
	private int _customAttributeTableLastParent; //Field offset: 0x70
	private bool _customAttributeTableNeedsSorting; //Field offset: 0x74
	private readonly List<DeclSecurityRow> _declSecurityTable; //Field offset: 0x78
	private int _declSecurityTableLastParent; //Field offset: 0x80
	private bool _declSecurityTableNeedsSorting; //Field offset: 0x84
	private readonly List<EncLogRow> _encLogTable; //Field offset: 0x88
	private readonly List<EncMapRow> _encMapTable; //Field offset: 0x90
	private readonly List<EventRow> _eventTable; //Field offset: 0x98
	private readonly List<EventMapRow> _eventMapTable; //Field offset: 0xA0
	private readonly List<ExportedTypeRow> _exportedTypeTable; //Field offset: 0xA8
	private readonly List<FieldLayoutRow> _fieldLayoutTable; //Field offset: 0xB0
	private readonly List<FieldMarshalRow> _fieldMarshalTable; //Field offset: 0xB8
	private int _fieldMarshalTableLastParent; //Field offset: 0xC0
	private bool _fieldMarshalTableNeedsSorting; //Field offset: 0xC4
	private readonly List<FieldRvaRow> _fieldRvaTable; //Field offset: 0xC8
	private readonly List<FieldDefRow> _fieldTable; //Field offset: 0xD0
	private readonly List<FileTableRow> _fileTable; //Field offset: 0xD8
	private readonly List<GenericParamConstraintRow> _genericParamConstraintTable; //Field offset: 0xE0
	private readonly List<GenericParamRow> _genericParamTable; //Field offset: 0xE8
	private readonly List<ImplMapRow> _implMapTable; //Field offset: 0xF0
	private readonly List<InterfaceImplRow> _interfaceImplTable; //Field offset: 0xF8
	private readonly List<ManifestResourceRow> _manifestResourceTable; //Field offset: 0x100
	private readonly List<MemberRefRow> _memberRefTable; //Field offset: 0x108
	private readonly List<MethodImplRow> _methodImplTable; //Field offset: 0x110
	private readonly List<MethodSemanticsRow> _methodSemanticsTable; //Field offset: 0x118
	private int _methodSemanticsTableLastAssociation; //Field offset: 0x120
	private bool _methodSemanticsTableNeedsSorting; //Field offset: 0x124
	private readonly List<MethodSpecRow> _methodSpecTable; //Field offset: 0x128
	private readonly List<MethodRow> _methodDefTable; //Field offset: 0x130
	private readonly List<ModuleRefRow> _moduleRefTable; //Field offset: 0x138
	private readonly List<NestedClassRow> _nestedClassTable; //Field offset: 0x140
	private readonly List<ParamRow> _paramTable; //Field offset: 0x148
	private readonly List<PropertyMapRow> _propertyMapTable; //Field offset: 0x150
	private readonly List<PropertyRow> _propertyTable; //Field offset: 0x158
	private readonly List<TypeDefRow> _typeDefTable; //Field offset: 0x160
	private readonly List<TypeRefRow> _typeRefTable; //Field offset: 0x168
	private readonly List<TypeSpecRow> _typeSpecTable; //Field offset: 0x170
	private readonly List<AssemblyRefTableRow> _assemblyRefTable; //Field offset: 0x178
	private readonly List<StandaloneSigRow> _standAloneSigTable; //Field offset: 0x180
	private readonly List<DocumentRow> _documentTable; //Field offset: 0x188
	private readonly List<MethodDebugInformationRow> _methodDebugInformationTable; //Field offset: 0x190
	private readonly List<LocalScopeRow> _localScopeTable; //Field offset: 0x198
	private readonly List<LocalVariableRow> _localVariableTable; //Field offset: 0x1A0
	private readonly List<LocalConstantRow> _localConstantTable; //Field offset: 0x1A8
	private readonly List<ImportScopeRow> _importScopeTable; //Field offset: 0x1B0
	private readonly List<StateMachineMethodRow> _stateMachineMethodTable; //Field offset: 0x1B8
	private readonly List<CustomDebugInformationRow> _customDebugInformationTable; //Field offset: 0x1C0
	private readonly Dictionary<String, UserStringHandle> _userStrings; //Field offset: 0x1C8
	private readonly HeapBlobBuilder _userStringBuilder; //Field offset: 0x1D0
	private readonly int _userStringHeapStartOffset; //Field offset: 0x1D8
	private readonly Dictionary<String, StringHandle> _strings; //Field offset: 0x1E0
	private readonly int _stringHeapStartOffset; //Field offset: 0x1E8
	private int _stringHeapCapacity; //Field offset: 0x1EC
	private readonly Dictionary<ImmutableArray`1<Byte>, BlobHandle> _blobs; //Field offset: 0x1F0
	private readonly int _blobHeapStartOffset; //Field offset: 0x1F8
	private int _blobHeapSize; //Field offset: 0x1FC
	private readonly Dictionary<Guid, GuidHandle> _guids; //Field offset: 0x200
	private readonly HeapBlobBuilder _guidBuilder; //Field offset: 0x208

	public MetadataBuilder(int userStringHeapStartOffset = 0, int stringHeapStartOffset = 0, int blobHeapStartOffset = 0, int guidHeapStartOffset = 0) { }

	public AssemblyDefinitionHandle AddAssembly(StringHandle name, Version version, StringHandle culture, BlobHandle publicKey, AssemblyFlags flags, AssemblyHashAlgorithm hashAlgorithm) { }

	public AssemblyFileHandle AddAssemblyFile(StringHandle name, BlobHandle hashValue, bool containsMetadata) { }

	public AssemblyReferenceHandle AddAssemblyReference(StringHandle name, Version version, StringHandle culture, BlobHandle publicKeyOrToken, AssemblyFlags flags, BlobHandle hashValue) { }

	[NullableContext(2)]
	public ConstantHandle AddConstant(EntityHandle parent, object value) { }

	public CustomAttributeHandle AddCustomAttribute(EntityHandle parent, EntityHandle constructor, BlobHandle value) { }

	public CustomDebugInformationHandle AddCustomDebugInformation(EntityHandle parent, GuidHandle kind, BlobHandle value) { }

	public DeclarativeSecurityAttributeHandle AddDeclarativeSecurityAttribute(EntityHandle parent, DeclarativeSecurityAction action, BlobHandle permissionSet) { }

	public DocumentHandle AddDocument(BlobHandle name, GuidHandle hashAlgorithm, BlobHandle hash, GuidHandle language) { }

	public void AddEncLogEntry(EntityHandle entity, EditAndContinueOperation code) { }

	public void AddEncMapEntry(EntityHandle entity) { }

	public EventDefinitionHandle AddEvent(EventAttributes attributes, StringHandle name, EntityHandle type) { }

	public void AddEventMap(TypeDefinitionHandle declaringType, EventDefinitionHandle eventList) { }

	public ExportedTypeHandle AddExportedType(TypeAttributes attributes, StringHandle namespace, StringHandle name, EntityHandle implementation, int typeDefinitionId) { }

	public FieldDefinitionHandle AddFieldDefinition(FieldAttributes attributes, StringHandle name, BlobHandle signature) { }

	public void AddFieldLayout(FieldDefinitionHandle field, int offset) { }

	public void AddFieldRelativeVirtualAddress(FieldDefinitionHandle field, int offset) { }

	public GenericParameterHandle AddGenericParameter(EntityHandle parent, GenericParameterAttributes attributes, StringHandle name, int index) { }

	public GenericParameterConstraintHandle AddGenericParameterConstraint(GenericParameterHandle genericParameter, EntityHandle constraint) { }

	public ImportScopeHandle AddImportScope(ImportScopeHandle parentScope, BlobHandle imports) { }

	public InterfaceImplementationHandle AddInterfaceImplementation(TypeDefinitionHandle type, EntityHandle implementedInterface) { }

	public LocalConstantHandle AddLocalConstant(StringHandle name, BlobHandle signature) { }

	public LocalScopeHandle AddLocalScope(MethodDefinitionHandle method, ImportScopeHandle importScope, LocalVariableHandle variableList, LocalConstantHandle constantList, int startOffset, int length) { }

	public LocalVariableHandle AddLocalVariable(LocalVariableAttributes attributes, int index, StringHandle name) { }

	public ManifestResourceHandle AddManifestResource(ManifestResourceAttributes attributes, StringHandle name, EntityHandle implementation, uint offset) { }

	public void AddMarshallingDescriptor(EntityHandle parent, BlobHandle descriptor) { }

	public MemberReferenceHandle AddMemberReference(EntityHandle parent, StringHandle name, BlobHandle signature) { }

	public MethodDebugInformationHandle AddMethodDebugInformation(DocumentHandle document, BlobHandle sequencePoints) { }

	public MethodDefinitionHandle AddMethodDefinition(MethodAttributes attributes, MethodImplAttributes implAttributes, StringHandle name, BlobHandle signature, int bodyOffset, ParameterHandle parameterList) { }

	public MethodImplementationHandle AddMethodImplementation(TypeDefinitionHandle type, EntityHandle methodBody, EntityHandle methodDeclaration) { }

	public void AddMethodImport(MethodDefinitionHandle method, MethodImportAttributes attributes, StringHandle name, ModuleReferenceHandle module) { }

	public void AddMethodSemantics(EntityHandle association, MethodSemanticsAttributes semantics, MethodDefinitionHandle methodDefinition) { }

	public MethodSpecificationHandle AddMethodSpecification(EntityHandle method, BlobHandle instantiation) { }

	public ModuleDefinitionHandle AddModule(int generation, StringHandle moduleName, GuidHandle mvid, GuidHandle encId, GuidHandle encBaseId) { }

	public ModuleReferenceHandle AddModuleReference(StringHandle moduleName) { }

	public void AddNestedType(TypeDefinitionHandle type, TypeDefinitionHandle enclosingType) { }

	public ParameterHandle AddParameter(ParameterAttributes attributes, StringHandle name, int sequenceNumber) { }

	public PropertyDefinitionHandle AddProperty(PropertyAttributes attributes, StringHandle name, BlobHandle signature) { }

	public void AddPropertyMap(TypeDefinitionHandle declaringType, PropertyDefinitionHandle propertyList) { }

	public StandaloneSignatureHandle AddStandaloneSignature(BlobHandle signature) { }

	public void AddStateMachineMethod(MethodDefinitionHandle moveNextMethod, MethodDefinitionHandle kickoffMethod) { }

	public TypeDefinitionHandle AddTypeDefinition(TypeAttributes attributes, StringHandle namespace, StringHandle name, EntityHandle baseType, FieldDefinitionHandle fieldList, MethodDefinitionHandle methodList) { }

	public void AddTypeLayout(TypeDefinitionHandle type, ushort packingSize, uint size) { }

	public TypeReferenceHandle AddTypeReference(EntityHandle resolutionScope, StringHandle namespace, StringHandle name) { }

	public TypeSpecificationHandle AddTypeSpecification(BlobHandle signature) { }

	private static char ChooseSeparator(string str) { }

	private GuidHandle GetNewGuidHandle() { }

	private UserStringHandle GetNewUserStringHandle() { }

	public BlobHandle GetOrAddBlob(Byte[] value) { }

	[NullableContext(0)]
	public BlobHandle GetOrAddBlob(ImmutableArray<Byte> value) { }

	public BlobHandle GetOrAddBlob(BlobBuilder value) { }

	public BlobHandle GetOrAddBlobUTF16(string value) { }

	public BlobHandle GetOrAddBlobUTF8(string value, bool allowUnpairedSurrogates = true) { }

	[NullableContext(2)]
	public BlobHandle GetOrAddConstantBlob(object value) { }

	public BlobHandle GetOrAddDocumentName(string value) { }

	public GuidHandle GetOrAddGuid(Guid guid) { }

	public StringHandle GetOrAddString(string value) { }

	public UserStringHandle GetOrAddUserString(string value) { }

	public int GetRowCount(TableIndex table) { }

	[NullableContext(0)]
	public ImmutableArray<Int32> GetRowCounts() { }

	[NullableContext(0)]
	internal SerializedMetadata GetSerializedMetadata(ImmutableArray<Int32> externalRowCounts, int metadataVersionByteCount, bool isStandaloneDebugMetadata) { }

	[NullableContext(0)]
	public ReservedBlob<GuidHandle> ReserveGuid() { }

	[NullableContext(0)]
	public ReservedBlob<UserStringHandle> ReserveUserString(int length) { }

	private void SerializeAssemblyRefTable(BlobBuilder writer, ImmutableArray<Int32> stringMap, MetadataSizes metadataSizes) { }

	private void SerializeAssemblyTable(BlobBuilder writer, ImmutableArray<Int32> stringMap, MetadataSizes metadataSizes) { }

	private void SerializeClassLayoutTable(BlobBuilder writer, MetadataSizes metadataSizes) { }

	private void SerializeConstantTable(BlobBuilder writer, MetadataSizes metadataSizes) { }

	private void SerializeCustomAttributeTable(BlobBuilder writer, MetadataSizes metadataSizes) { }

	private void SerializeCustomDebugInformationTable(BlobBuilder writer, MetadataSizes metadataSizes) { }

	private void SerializeDeclSecurityTable(BlobBuilder writer, MetadataSizes metadataSizes) { }

	private void SerializeDocumentTable(BlobBuilder writer, MetadataSizes metadataSizes) { }

	private void SerializeEncLogTable(BlobBuilder writer) { }

	private void SerializeEncMapTable(BlobBuilder writer) { }

	private void SerializeEventMapTable(BlobBuilder writer, MetadataSizes metadataSizes) { }

	private void SerializeEventTable(BlobBuilder writer, ImmutableArray<Int32> stringMap, MetadataSizes metadataSizes) { }

	private void SerializeExportedTypeTable(BlobBuilder writer, ImmutableArray<Int32> stringMap, MetadataSizes metadataSizes) { }

	private void SerializeFieldLayoutTable(BlobBuilder writer, MetadataSizes metadataSizes) { }

	private void SerializeFieldMarshalTable(BlobBuilder writer, MetadataSizes metadataSizes) { }

	private void SerializeFieldRvaTable(BlobBuilder writer, MetadataSizes metadataSizes, int mappedFieldDataStreamRva) { }

	private void SerializeFieldTable(BlobBuilder writer, ImmutableArray<Int32> stringMap, MetadataSizes metadataSizes) { }

	private void SerializeFileTable(BlobBuilder writer, ImmutableArray<Int32> stringMap, MetadataSizes metadataSizes) { }

	private void SerializeGenericParamConstraintTable(BlobBuilder writer, MetadataSizes metadataSizes) { }

	private void SerializeGenericParamTable(BlobBuilder writer, ImmutableArray<Int32> stringMap, MetadataSizes metadataSizes) { }

	[NullableContext(0)]
	internal int SerializeHandle(ImmutableArray<Int32> map, StringHandle handle) { }

	internal int SerializeHandle(GuidHandle handle) { }

	internal int SerializeHandle(UserStringHandle handle) { }

	internal int SerializeHandle(BlobHandle handle) { }

	private void SerializeImplMapTable(BlobBuilder writer, ImmutableArray<Int32> stringMap, MetadataSizes metadataSizes) { }

	private void SerializeImportScopeTable(BlobBuilder writer, MetadataSizes metadataSizes) { }

	private void SerializeInterfaceImplTable(BlobBuilder writer, MetadataSizes metadataSizes) { }

	private void SerializeLocalConstantTable(BlobBuilder writer, ImmutableArray<Int32> stringMap, MetadataSizes metadataSizes) { }

	private void SerializeLocalScopeTable(BlobBuilder writer, MetadataSizes metadataSizes) { }

	private void SerializeLocalVariableTable(BlobBuilder writer, ImmutableArray<Int32> stringMap, MetadataSizes metadataSizes) { }

	private void SerializeManifestResourceTable(BlobBuilder writer, ImmutableArray<Int32> stringMap, MetadataSizes metadataSizes) { }

	private void SerializeMemberRefTable(BlobBuilder writer, ImmutableArray<Int32> stringMap, MetadataSizes metadataSizes) { }

	internal static void SerializeMetadataHeader(BlobBuilder builder, string metadataVersion, MetadataSizes sizes) { }

	internal void SerializeMetadataTables(BlobBuilder writer, MetadataSizes metadataSizes, ImmutableArray<Int32> stringMap, int methodBodyStreamRva, int mappedFieldDataStreamRva) { }

	private void SerializeMethodDebugInformationTable(BlobBuilder writer, MetadataSizes metadataSizes) { }

	private void SerializeMethodDefTable(BlobBuilder writer, ImmutableArray<Int32> stringMap, MetadataSizes metadataSizes, int methodBodyStreamRva) { }

	private void SerializeMethodImplTable(BlobBuilder writer, MetadataSizes metadataSizes) { }

	private void SerializeMethodSemanticsTable(BlobBuilder writer, MetadataSizes metadataSizes) { }

	private void SerializeMethodSpecTable(BlobBuilder writer, MetadataSizes metadataSizes) { }

	private void SerializeModuleRefTable(BlobBuilder writer, ImmutableArray<Int32> stringMap, MetadataSizes metadataSizes) { }

	internal void SerializeModuleTable(BlobBuilder writer, ImmutableArray<Int32> stringMap, MetadataSizes metadataSizes) { }

	private void SerializeNestedClassTable(BlobBuilder writer, MetadataSizes metadataSizes) { }

	private void SerializeParamTable(BlobBuilder writer, ImmutableArray<Int32> stringMap, MetadataSizes metadataSizes) { }

	private void SerializePropertyMapTable(BlobBuilder writer, MetadataSizes metadataSizes) { }

	private void SerializePropertyTable(BlobBuilder writer, ImmutableArray<Int32> stringMap, MetadataSizes metadataSizes) { }

	private void SerializeStandAloneSigTable(BlobBuilder writer, MetadataSizes metadataSizes) { }

	private void SerializeStateMachineMethodTable(BlobBuilder writer, MetadataSizes metadataSizes) { }

	private static void SerializeStreamHeader(ref int offsetFromStartOfMetadata, int alignedStreamSize, string streamName, BlobBuilder builder) { }

	private static ImmutableArray<Int32> SerializeStringHeap(BlobBuilder heapBuilder, Dictionary<String, StringHandle> strings, int stringHeapStartOffset) { }

	private void SerializeTablesHeader(BlobBuilder writer, MetadataSizes metadataSizes) { }

	private void SerializeTypeDefTable(BlobBuilder writer, ImmutableArray<Int32> stringMap, MetadataSizes metadataSizes) { }

	private void SerializeTypeRefTable(BlobBuilder writer, ImmutableArray<Int32> stringMap, MetadataSizes metadataSizes) { }

	private void SerializeTypeSpecTable(BlobBuilder writer, MetadataSizes metadataSizes) { }

	public void SetCapacity(TableIndex table, int rowCount) { }

	public void SetCapacity(HeapIndex heap, int byteCount) { }

	private static void SetTableCapacity(List<T> table, int rowCount) { }

	private void ValidateClassLayoutTable() { }

	private void ValidateFieldLayoutTable() { }

	private void ValidateFieldRvaTable() { }

	private void ValidateGenericParamConstaintTable() { }

	private void ValidateGenericParamTable() { }

	private void ValidateImplMapTable() { }

	private void ValidateInterfaceImplTable() { }

	private void ValidateLocalScopeTable() { }

	private void ValidateMethodImplTable() { }

	private void ValidateNestedClassTable() { }

	internal void ValidateOrder() { }

	private void ValidateStateMachineMethodTable() { }

	private static void WriteAligned(BlobBuilder source, BlobBuilder target) { }

	private void WriteAlignedBlobHeap(BlobBuilder builder) { }

	internal void WriteHeapsTo(BlobBuilder builder, BlobBuilder stringHeap) { }

}

