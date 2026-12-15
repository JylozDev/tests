namespace System.Reflection.Metadata.Ecma335;

internal static class TypeDefOrRefTag
{
	internal const int NumberOfBits = 2; //Field offset: 0x0
	internal const int LargeRowSize = 16384; //Field offset: 0x0
	internal const uint TypeDef = 0; //Field offset: 0x0
	internal const uint TypeRef = 1; //Field offset: 0x0
	internal const uint TypeSpec = 2; //Field offset: 0x0
	internal const uint TagMask = 3; //Field offset: 0x0
	internal const uint TagToTokenTypeByteVector = 1769730; //Field offset: 0x0
	internal const TableMask TablesReferenced = 134217734; //Field offset: 0x0

	internal static EntityHandle ConvertToHandle(uint typeDefOrRefTag) { }

}

