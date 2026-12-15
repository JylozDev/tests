namespace System.Reflection.Metadata.Ecma335;

[Nullable(0)]
[NullableContext(1)]
internal class NamespaceCache
{
	private class NamespaceDataBuilder
	{
		public readonly NamespaceDefinitionHandle Handle; //Field offset: 0x10
		public readonly StringHandle Name; //Field offset: 0x14
		public readonly string FullName; //Field offset: 0x18
		public NamespaceDefinitionHandle Parent; //Field offset: 0x20
		public Builder<NamespaceDefinitionHandle> Namespaces; //Field offset: 0x28
		public Builder<TypeDefinitionHandle> TypeDefinitions; //Field offset: 0x30
		public Builder<ExportedTypeHandle> ExportedTypes; //Field offset: 0x38
		private NamespaceData _frozen; //Field offset: 0x40

		public NamespaceDataBuilder(NamespaceDefinitionHandle handle, StringHandle name, string fullName) { }

		public NamespaceData Freeze() { }

		public void MergeInto(NamespaceDataBuilder other) { }

	}

	private readonly MetadataReader _metadataReader; //Field offset: 0x10
	private readonly object _namespaceTableAndListLock; //Field offset: 0x18
	private Dictionary<NamespaceDefinitionHandle, NamespaceData> _namespaceTable; //Field offset: 0x20
	private NamespaceData _rootNamespace; //Field offset: 0x28
	private uint _virtualNamespaceCounter; //Field offset: 0x30

	internal bool CacheIsRealized
	{
		internal get { } //Length: 27
	}

	internal NamespaceCache(MetadataReader reader) { }

	private void EnsureNamespaceTableIsPopulated() { }

	internal bool get_CacheIsRealized() { }

	internal string GetFullName(NamespaceDefinitionHandle handle) { }

	internal NamespaceData GetNamespaceData(NamespaceDefinitionHandle handle) { }

	internal NamespaceData GetRootNamespace() { }

	private StringHandle GetSimpleName(NamespaceDefinitionHandle fullNamespaceHandle, int segmentIndex = 2147483647) { }

	private void LinkChildDataToParentData(NamespaceDataBuilder child, NamespaceDataBuilder parent) { }

	private void LinkChildToParentNamespace(Dictionary<String, NamespaceDataBuilder> existingNamespaces, NamespaceDataBuilder realChild, ref List<NamespaceDataBuilder>& virtualNamespaces) { }

	private void MergeDuplicateNamespaces(Dictionary<NamespaceDefinitionHandle, NamespaceDataBuilder> table, out Dictionary<String, NamespaceDataBuilder>& stringTable) { }

	private void PopulateNamespaceTable() { }

	private void PopulateTableWithExportedTypes(Dictionary<NamespaceDefinitionHandle, NamespaceDataBuilder> table) { }

	private void PopulateTableWithTypeDefinitions(Dictionary<NamespaceDefinitionHandle, NamespaceDataBuilder> table) { }

	private void ResolveParentChildRelationships(Dictionary<String, NamespaceDataBuilder> namespaces, out List<NamespaceDataBuilder>& virtualNamespaces) { }

	private NamespaceDataBuilder SynthesizeNamespaceData(string fullName, NamespaceDefinitionHandle realChild) { }

}

