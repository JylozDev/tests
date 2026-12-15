namespace System.Reflection.Metadata.Ecma335;

internal static class TypeOrMethodDefTag
{
	internal const int NumberOfBits = 1; //Field offset: 0x0
	internal const int LargeRowSize = 32768; //Field offset: 0x0
	internal const uint TypeDef = 0; //Field offset: 0x0
	internal const uint MethodDef = 1; //Field offset: 0x0
	internal const uint TagMask = 1; //Field offset: 0x0
	internal const uint TagToTokenTypeByteVector = 1538; //Field offset: 0x0
	internal const TableMask TablesReferenced = 68; //Field offset: 0x0

	internal static uint ConvertMethodDefToTag(MethodDefinitionHandle methodDef) { }

	internal static EntityHandle ConvertToHandle(uint typeOrMethodDef) { }

	internal static uint ConvertTypeDefRowIdToTag(TypeDefinitionHandle typeDef) { }

}

