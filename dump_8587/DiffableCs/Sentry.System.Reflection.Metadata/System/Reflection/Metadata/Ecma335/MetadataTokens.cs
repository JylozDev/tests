namespace System.Reflection.Metadata.Ecma335;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class MetadataTokens
{
	public static readonly int TableCount; //Field offset: 0x0
	public static readonly int HeapCount; //Field offset: 0x4

	private static MetadataTokens() { }

	public static AssemblyFileHandle AssemblyFileHandle(int rowNumber) { }

	public static AssemblyReferenceHandle AssemblyReferenceHandle(int rowNumber) { }

	public static BlobHandle BlobHandle(int offset) { }

	public static ConstantHandle ConstantHandle(int rowNumber) { }

	public static CustomAttributeHandle CustomAttributeHandle(int rowNumber) { }

	public static CustomDebugInformationHandle CustomDebugInformationHandle(int rowNumber) { }

	public static DeclarativeSecurityAttributeHandle DeclarativeSecurityAttributeHandle(int rowNumber) { }

	public static DocumentHandle DocumentHandle(int rowNumber) { }

	public static DocumentNameBlobHandle DocumentNameBlobHandle(int offset) { }

	public static EntityHandle EntityHandle(int token) { }

	public static EntityHandle EntityHandle(TableIndex tableIndex, int rowNumber) { }

	public static EventDefinitionHandle EventDefinitionHandle(int rowNumber) { }

	public static ExportedTypeHandle ExportedTypeHandle(int rowNumber) { }

	public static FieldDefinitionHandle FieldDefinitionHandle(int rowNumber) { }

	public static GenericParameterConstraintHandle GenericParameterConstraintHandle(int rowNumber) { }

	public static GenericParameterHandle GenericParameterHandle(int rowNumber) { }

	public static int GetHeapOffset(BlobHandle handle) { }

	public static int GetHeapOffset(GuidHandle handle) { }

	public static int GetHeapOffset(UserStringHandle handle) { }

	public static int GetHeapOffset(StringHandle handle) { }

	[Extension]
	public static int GetHeapOffset(MetadataReader reader, Handle handle) { }

	public static int GetHeapOffset(Handle handle) { }

	[Extension]
	public static int GetRowNumber(MetadataReader reader, EntityHandle handle) { }

	public static int GetRowNumber(EntityHandle handle) { }

	public static int GetToken(EntityHandle handle) { }

	[Extension]
	public static int GetToken(MetadataReader reader, EntityHandle handle) { }

	[Extension]
	public static int GetToken(MetadataReader reader, Handle handle) { }

	public static int GetToken(Handle handle) { }

	public static GuidHandle GuidHandle(int offset) { }

	public static Handle Handle(int token) { }

	public static EntityHandle Handle(TableIndex tableIndex, int rowNumber) { }

	public static ImportScopeHandle ImportScopeHandle(int rowNumber) { }

	public static InterfaceImplementationHandle InterfaceImplementationHandle(int rowNumber) { }

	public static LocalConstantHandle LocalConstantHandle(int rowNumber) { }

	public static LocalScopeHandle LocalScopeHandle(int rowNumber) { }

	public static LocalVariableHandle LocalVariableHandle(int rowNumber) { }

	public static ManifestResourceHandle ManifestResourceHandle(int rowNumber) { }

	private static int MapVirtualHandleRowId(MetadataReader reader, Handle handle) { }

	public static MemberReferenceHandle MemberReferenceHandle(int rowNumber) { }

	public static MethodDebugInformationHandle MethodDebugInformationHandle(int rowNumber) { }

	public static MethodDefinitionHandle MethodDefinitionHandle(int rowNumber) { }

	public static MethodImplementationHandle MethodImplementationHandle(int rowNumber) { }

	public static MethodSpecificationHandle MethodSpecificationHandle(int rowNumber) { }

	public static ModuleReferenceHandle ModuleReferenceHandle(int rowNumber) { }

	public static ParameterHandle ParameterHandle(int rowNumber) { }

	public static PropertyDefinitionHandle PropertyDefinitionHandle(int rowNumber) { }

	public static StandaloneSignatureHandle StandaloneSignatureHandle(int rowNumber) { }

	public static StringHandle StringHandle(int offset) { }

	private static int ToRowId(int rowNumber) { }

	public static bool TryGetHeapIndex(HandleKind type, out HeapIndex index) { }

	public static bool TryGetTableIndex(HandleKind type, out TableIndex index) { }

	public static TypeDefinitionHandle TypeDefinitionHandle(int rowNumber) { }

	public static TypeReferenceHandle TypeReferenceHandle(int rowNumber) { }

	public static TypeSpecificationHandle TypeSpecificationHandle(int rowNumber) { }

	public static UserStringHandle UserStringHandle(int offset) { }

}

