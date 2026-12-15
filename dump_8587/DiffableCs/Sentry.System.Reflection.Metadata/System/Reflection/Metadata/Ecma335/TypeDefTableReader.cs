namespace System.Reflection.Metadata.Ecma335;

internal struct TypeDefTableReader
{
	internal readonly int NumberOfRows; //Field offset: 0x0
	private readonly bool _IsFieldRefSizeSmall; //Field offset: 0x4
	private readonly bool _IsMethodRefSizeSmall; //Field offset: 0x5
	private readonly bool _IsTypeDefOrRefRefSizeSmall; //Field offset: 0x6
	private readonly bool _IsStringHeapRefSizeSmall; //Field offset: 0x7
	private readonly int _FlagsOffset; //Field offset: 0x8
	private readonly int _NameOffset; //Field offset: 0xC
	private readonly int _NamespaceOffset; //Field offset: 0x10
	private readonly int _ExtendsOffset; //Field offset: 0x14
	private readonly int _FieldListOffset; //Field offset: 0x18
	private readonly int _MethodListOffset; //Field offset: 0x1C
	internal readonly int RowSize; //Field offset: 0x20
	internal MemoryBlock Block; //Field offset: 0x28

	internal TypeDefTableReader(int numberOfRows, int fieldRefSize, int methodRefSize, int typeDefOrRefRefSize, int stringHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset) { }

	internal TypeDefinitionHandle FindTypeContainingField(int fieldDefOrPtrRowId, int numberOfFields) { }

	internal TypeDefinitionHandle FindTypeContainingMethod(int methodDefOrPtrRowId, int numberOfMethods) { }

	internal EntityHandle GetExtends(TypeDefinitionHandle handle) { }

	internal int GetFieldStart(int rowId) { }

	internal TypeAttributes GetFlags(TypeDefinitionHandle handle) { }

	internal int GetMethodStart(int rowId) { }

	internal StringHandle GetName(TypeDefinitionHandle handle) { }

	internal StringHandle GetNamespace(TypeDefinitionHandle handle) { }

	internal NamespaceDefinitionHandle GetNamespaceDefinition(TypeDefinitionHandle handle) { }

}

